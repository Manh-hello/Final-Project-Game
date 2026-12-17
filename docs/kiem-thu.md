# Bài thực hành và cách kiểm tra thay đổi

[← Mục lục](README.md) · [Môi trường](cau-hinh.md) · [Quy tắc game](nghiep-vu.md)

Các bước dưới đây là kịch bản để tự chạy sau khi sửa code. Dùng tài khoản thử, đặc biệt với thao tác tiêu tiền, nhận thưởng và thay đổi cấp. Lệnh kiểm tra tài liệu ở cuối chỉ đọc file.

## Bài 1 · Tìm nguồn của một con số

**Mục tiêu** là giải thích được vì sao Rồng trên menu có cấp khác hồ sơ.

1. Mở [ApiSceneController](../Assets/Scripts/Data/ApiSceneController.cs), tìm LoadPets và ApplySelectedPet. Xem selectedPetId trước và sau phản hồi.
2. Ở [MainMenu](scenes/MainMenu.md), tìm LevelText và CharLevel. Trong Play Mode đối chiếu nội dung với level và evolutionStage của UserPet.
3. Mở [me.js](../monster-wars-api/src/routes/me.js) và tìm vòng lặp dùng totalExp. Đây là nguồn cấp tài khoản.
4. Dùng tinh thể EXP trong InventoryScene với thú đang chọn. Nếu đủ ngưỡng, cấp thú và ảnh trên menu cần được làm mới. Không dùng giá trị LevelText của ProfileScene để kiểm tra cấp thú.

## Bài 2 · Chỉnh giá và kiểm tra giao dịch

1. Mở bảng prices trong [shop.js](../monster-wars-api/src/routes/shop.js). Khi cân bằng, sửa đơn giá máy chủ. Không cần viết giá cố định trong Shop.cs.
2. Mở lại SHOP và chọn 2 món. So số hiển thị ở nút với giá đơn vị nhân 2. Kiểm tra cả gold và gems. Bấm Quay lại, số dư phải giữ nguyên.
3. Mua một lần. Kiểm tra ví, số lượng mới trong túi, và dòng ledger có reason=shop. Mua bằng gem không giảm gold.
4. Với số dư thấp hơn tổng tiền, nút thanh toán tương ứng phải bị khóa. Chọn món trang bị đã có, giao diện phải hiện trạng thái sở hữu.
5. Nếu giao dịch báo lỗi, lần theo Buy → Request → validate → changeCurrency. Phân biệt lỗi kiểm tra giá, giao dịch cũ, thiếu tiền và vượt sức chứa.

## Bài 3 · Thêm trang bị hoặc kỹ năng

| Việc | Những chỗ phải đồng bộ |
| --- | --- |
| Thêm trang bị | Tạo Item bằng quy trình dữ liệu của dự án. Khai báo mã và ô trong [gear.js](../monster-wars-api/src/services/gear.js). Cập nhật Icon trong [BattleCatalog.cs](../Assets/Scripts/Gameplay/BattleCatalog.cs), ảnh và nơi nhận vật phẩm |
| Cho bán ở SHOP | Thêm giá gold và gems. Lưới đang bố trí 4 cột, 2 hàng cho 8 món. Thêm phân trang hoặc cuộn trước khi đưa món thứ 9 lên UI |
| Sửa một kỹ năng | Đối chiếu Skill.code, PetSkill.slotIndex, bộ kit, Cast, Release và strike trên server. Kiểm tra trạng thái PvE và PvP riêng |
| Thêm ô chiêu thứ 5 | Rà soát độ dài 4 trong BattleSession, BattleHud, SkillManager, dữ liệu kit, schema cast và mảng cooldown của zones.js |
| Thêm map cày cấp | Cập nhật GameMap, UserMap, MapMonster, Build Settings, màn tải, MainMenuMapSelector, bộ mã quái và ảnh, themes, luồng NextMap. Logic hiện lấy số map từ ký tự cuối tên scene |

## Bộ kiểm thử sau khi sửa gameplay

| Thử | Kết quả cần thấy | Nếu sai, xem |
| --- | --- | --- |
| Mở từ LoadingScene và đăng nhập lại | Một phiên hoạt động, menu hiện hồ sơ và ví | /health, /api/me, LoadingScreen.Start |
| Chuyển tab túi nhanh rồi mở lại | Mặc định Tất cả, response cũ không ghi đè tab mới | BindInventoryCategories, LoadItems |
| Đeo hai bùa lần lượt | Một bùa hoạt động, HP đổi theo món sau | PUT /inventory/equipment dưới /api, bonuses |
| Nâng kỹ năng cấp 1 với đủ tài nguyên | Cấp 2, trừ 100 coin và 1 đá cường hóa | nextUpgradeCost, CurrencyLedger, UserItem |
| Hướng Sói vào cạnh Ground_Short rồi lướt | Dừng trước khối. Có thể bay qua bằng W | PlayerController2D.Sweep, collider, giới hạn của đợt |
| Hoàn thành đợt quái | Hàng rào biến mất, nhận tiến trình sau khi chốt | CountKill, ClearZone, sessions/:id/finish |
| Mở túi B trong PvE | Tạm dừng, chỉnh số lượng, trừ đúng số đã dùng | BattleBag, zones/consume |
| Tiếp cận rương khi quái còn sống | Chưa được thưởng. Sau khi hạ quái và đến gần, nhận đúng một lượt | Vaults, /api/zones/chest |
| Hai tài khoản vào đấu trường trong cùng 10 giây | Cùng room, nhìn thấy nhau, trao đổi sát thương, xếp thứ tự khi kết thúc | Duel, ShowRound, advance, strike |
| Để client thứ hai rời trận | Đối thủ rời không còn hoạt động, room của người còn lại tiếp tục | leave, online, seen trong zones.js |
| Tắt và mở lại client sau giao dịch | Ví và kho khớp với API | Cache GET, ApplyWallet, /api/inventory |

## Tra lỗi nhanh

- **Có nền nhưng chưa có quái.** Kiểm tra API và token. Xem BattleSession.Ready, vị trí so với mốc Approach và RouteHint. EnemySpawner được tắt trong trận chính.
- **Không bấm được nút.** Xem EventSystem, Image.raycastTarget của lớp phủ, CanvasGroup.blocksRaycasts và trạng thái interactable. Khi shop đang xử lý, processing ngăn thao tác trùng.
- **Thiếu ảnh.** Kiểm tra đường dẫn Resources.Load, mã kit, tham chiếu GUID và sprite con. Khi đổi ảnh giữ nguyên .meta nếu tài sản vẫn là cùng một đối tượng.
- **API trả lỗi.** 400 thường liên quan dữ liệu hoặc điều kiện nghiệp vụ, 401 liên quan token, 402 thiếu tiền, 403 quyền hoặc trạng thái tài khoản, 409 xung đột. Đọc thêm error.code và error.message trong JSON.
- **Build chạy khác Editor.** Mở đúng thư mục build và kiểm tra API cục bộ hoặc tham số -mwServer. So thứ tự scene được bật, package và log build.

## Kiểm tra lại tài liệu

Từ thư mục gốc, chạy `node docs/tools/check.mjs`. Số errors phải bằng 0. Công cụ so danh sách Git với files.md, kiểm tra liên kết Markdown cục bộ và số mục scene, C#, prefab. Khi vừa thêm file mới, Git cần theo dõi file đó trước khi tạo lại chỉ mục. Kiểm tra thủ công sau khi đổi ý nghĩa nghiệp vụ, phương thức, tên node hoặc thứ tự route.
