# Từ nút bấm đến bản ghi MySQL

[← Mục lục](README.md) · [Từng endpoint](api.md) · [Bảng và khóa](database.md) · [Trận đấu](chien-dau.md)

## Đăng ký và đăng nhập

[LoadingScreen](../Assets/Scripts/UI/LoadingScreen.cs) gửi dữ liệu tới [auth.js](../monster-wars-api/src/routes/auth.js). Tên đăng nhập gồm 3–30 ký tự chữ cái ASCII, số hoặc gạch dưới. Mật khẩu đăng ký dài 8–72 ký tự. Login chấp nhận username hoặc email qua trường login.

- Khi đăng ký, [createPlayer](../monster-wars-api/src/services/player.js) tạo User, PlayerProfile, thú ban đầu, quyền vào map đầu và đồ khởi đầu. Ba mã hợp lệ là Dragon, Wolf, CarnivorousPlant.
- [issueTokens](../monster-wars-api/src/services/auth.js) cấp JWT và refresh token. Database lưu hash của refresh token. Sau khi làm mới, phía Unity phải lưu cặp mới.
- Các router bảo vệ đọc header `Authorization: Bearer <accessToken>`. userId được lấy từ phiên. Khi xử lý lỗi, không ghi token thật vào ảnh hoặc log chia sẻ.

## Ba loại ID dễ nhầm

| Giá trị | Đại diện | Nơi dùng |
| --- | --- | --- |
| Pet.id và Pet.code | Loài chung, ví dụ Wolf | Danh mục, bộ ảnh, chỉ số gốc |
| UserPet.id | Một thú mà tài khoản đang sở hữu | selectedUserPetId, nâng cấp, tiến hóa, mở trận |
| Skill.id và Skill.code | Kỹ năng chung và mã hành vi | URL nâng kỹ năng dùng id, animation và hiệu ứng tra theo mã hoặc slot |

**Ví dụ.** Hai người cùng sở hữu Sói có thể dùng cùng Skill.id. Khi một người nâng Nanh lửa, UserPetSkill của cá thể đó tăng. Thay Skill.damage trong danh mục sẽ ảnh hưởng các cá thể dùng chung kỹ năng khi lấy lại dữ liệu.

## SHOP · mua hai quả

Đọc [Shop.cs](../Assets/Scripts/Data/Shop.cs) song song với [shop.js](../monster-wars-api/src/routes/shop.js). GET /api/shop trả profile, offers và version. Unity dựng lưới, chọn số lượng và chặn nút vượt số dư. Sau xác nhận, POST /api/shop/buy nhận một đơn như sau.

```json
{
  "code": "health_fruit",
  "currency": "gold",
  "quantity": 2,
  "unitPrice": 30,
  "version": "0"
}
```

Giá trị "0" minh họa tài khoản chưa có giao dịch shop. Luôn lấy version thực từ lần đọc gần nhất. Giá unitPrice là giá một món. Server đối chiếu với bảng prices rồi tính tổng, không nhận tổng tiền do client tự đặt.

1. Khóa hàng User của tài khoản trong transaction. So sánh version với ID giao dịch shop cuối cùng trong CurrencyLedger.
2. Tìm Item đang hoạt động. Giới hạn một bản với trang bị, các món khác dùng maxStack. Chỉ cộng UserItem nếu còn đủ chỗ.
3. [changeCurrency](../monster-wars-api/src/services/currency.js) trừ tiền nếu đủ và ghi sổ. Nếu trừ thất bại, thay đổi số lượng ở bước trước cũng bị rollback.
4. Trả catalog mới. ApplyWallet cập nhật ví, ShopPage hiển thị biên nhận, client làm mới /api/inventory.

| Thời điểm | Coin | Gem | Quả | Tinh thể |
| --- | ---: | ---: | ---: | ---: |
| Ví dụ ban đầu | 100 | 2 | 2 | 3 |
| Mua 2 quả bằng coin | 40 | 2 | 4 | 3 |
| Mua 1 tinh thể bằng gem | 40 | 0 | 4 | 4 |

Nếu mất phản hồi, đọc lại shop và túi trước khi quyết định mua tiếp. STALE_ORDER cho biết phiên bản giỏ cũ. PRICE_CHANGED yêu cầu đọc giá mới. FULL có thể do đầy túi hoặc đã sở hữu trang bị.

## Ví, túi và trang bị

**Coin** là PlayerProfile.gold. **Gem** là PlayerProfile.gems. **Đá cường hóa** và **đá tiến hóa** là hai Item lưu số lượng trong UserItem. Khi kiểm tra ví, xem GET /api/me/ledger. Thay đổi số lượng đá nằm trong túi, không có dòng trừ gem tương ứng.

| Thao tác | Nơi xử lý | Kết quả cần quan sát |
| --- | --- | --- |
| Mở túi | ApiSceneController.LoadItems → GET /api/inventory | category rỗng tải tất cả. Có thể lọc consumable, equipment, material, evolution_stone |
| Dùng tinh thể ngoài trận | POST /api/inventory/use | Trừ số lượng và tăng EXP của userPetId theo effectValue |
| Dùng đồ trong trận | BattleBag.Consume → POST /api/zones/consume | Xác định room hoặc sessionId, trừ đồ và trả left, restored |
| Đeo trang bị | PUT /api/inventory/equipment | Bỏ món cũ cùng slot rồi cập nhật equipped. Chỉ số lấy lại khi tải thú hoặc mở trận |
| Đổi thú | PUT /api/pets/selected | PlayerProfile.selectedUserPetId quyết định thú vào trận tiếp theo |

[gear.js](../monster-wars-api/src/services/gear.js) cộng một hiệu ứng mỗi ô. Bùa hộ mệnh +15 HP và bùa băng +35 HP dùng chung ô Bùa. Ngọc cổ thụ +30 MP, giày cát +1 tốc độ. [fighter.js](../monster-wars-api/src/services/fighter.js) cộng bonus sau khi nhân hệ số cơ bản. Ví dụ Rồng cấp 1 bậc 1 có 120 HP, đeo bùa hộ mệnh đạt 135 HP.

## Nâng kỹ năng, tiến hóa và cấp độ

- Bấm icon kỹ năng để đổi lựa chọn ở PlayerScene. RenderPetList đọc nextUpgradeCost từ [pets.js](../monster-wars-api/src/routes/pets.js). URL `POST /api/pets/:id/skills/:skillId/upgrade` dùng UserPet.id. API kiểm tra sở hữu, bậc mở và cấp tối đa trước khi cập nhật.
- Kỹ năng cấp L cần **100 × L coin và L đá cường hóa**. Từ cấp 2 lên 3 cần 200 coin và 2 đá. Thiếu một trong hai, giao dịch không hoàn tất. Giới hạn là cấp 10.
- Tiến hóa dùng hàng PetEvolution của bậc kế tiếp, gồm requiredLevel, goldCost, stoneItemId và stoneQty. Xem [seed.js](../monster-wars-api/prisma/seed.js) để tra chi phí mặc định. Bậc 2 cần cấp 10, 1.000 coin và 3 đá tiến hóa. Bậc 3 cần cấp 25, 5.000 coin và 10 đá. [progression.js](../monster-wars-api/prisma/progression.js) đặt tên từng bậc theo loài. Đối chiếu bản ghi DB đang chạy nếu giá trên UI khác file.
- [leveling.js](../monster-wars-api/src/utils/leveling.js) tính mức EXP lên cấp kế tiếp là 100 + 50 × (L − 1), giới hạn cấp 100. Cấp tài khoản do /api/me tính từ totalExp. Cấp và tiến hóa ở menu lấy từ thú đang chọn qua /api/pets. Dùng tinh thể cho thú không đồng nghĩa tổng EXP tài khoản cũng tăng.

## Nhiệm vụ, thành tựu và xếp hạng

[trackQuest](../monster-wars-api/src/services/quests.js) lọc objective và refId rồi tìm UserQuest theo userId, questId và periodKey. Một số mục tiêu cộng dồn, còn reach_level nhận giá trị tuyệt đối. Kiểm tra trạng thái hoàn thành trước khi gọi claim. Kỳ ngày và tuần phụ thuộc [period.js](../monster-wars-api/src/utils/period.js).

[Thành tựu](../monster-wars-api/src/services/achievements.js) theo dõi chỉ số tích lũy. Đạt ngưỡng và nhận thưởng là hai bước riêng. Sổ quái dựa trên UserMonsterKill. Trận PvE chốt thành công cập nhật số quái đã hạ. Phần thưởng hang được ghi qua deposit trong zones.js.

[Bảng hạng](../monster-wars-api/src/routes/maps.js) lấy tối đa 20 người. Điểm chung sắp theo rankPoints rồi totalWins, sau đó userId. Bảng từng map dùng thời gian thắng thấp nhất của từng người. Người chơi có thể có điểm PvP dù totalMatches PvE bằng 0.
