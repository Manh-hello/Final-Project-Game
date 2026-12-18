# Monster Wars · Phân chia nội dung học cho hai người

[Mục lục](README.md) · [Sơ đồ kiến trúc](kien-truc.md) · [Các scene](scenes.md)

## Tài liệu tự học và bảo vệ

- [Người 1 · Đăng ký, ba map PvE, kỹ năng và tiến trình](nguoi-1.md)
- [Người 2 · Khai thác, kho đồ, cửa hàng và đấu trường](nguoi-2.md)

Mỗi người có 4 buổi học riêng, mỗi buổi khoảng 60 phút. Dành thêm 30 phút học chung trước khi chia phần và 30 phút ghép demo cuối cùng. Đây là thời lượng đề xuất. Mỗi người nên tự giải thích được một thao tác từ nút bấm, qua C#, đến API và dữ liệu lưu trong MySQL.

## Phần chung · 30 phút

1. Mở [LoadingScene](scenes/LoadingScene.md), đăng nhập và đi đến [MainMenu](scenes/MainMenu.md). Xem cách [MonsterWarsApiClient](../Assets/Scripts/Data/MonsterWarsApiClient.cs) gửi yêu cầu và [ApiSceneController](../Assets/Scripts/Data/ApiSceneController.cs) đưa dữ liệu lên giao diện.
2. Mở [BattleSession.Start](../Assets/Scripts/Gameplay/BattleSession.cs). Xác định ba nhánh `Waves()`, `Vaults()` và `Duel()`. Các file khai báo `partial class BattleSession` cùng tạo thành một component. Không cần tìm một GameObject riêng cho mỗi file.
3. Mở [schema Prisma](../monster-wars-api/prisma/schema.prisma), lần theo User → PlayerProfile → thú đang chọn. Phân biệt Pet là loài và UserPet là thú của một tài khoản.

## Người 1 · Ba map cày cấp và phát triển nhân vật

| Buổi | Nội dung và thứ tự đọc | Bài thực hành |
| --- | --- | --- |
| 1 | Đăng ký, chọn thú, hồ sơ, chọn bản đồ. Đọc [LoadingScreen](../Assets/Scripts/UI/LoadingScreen.cs), [MainMenuMapSelector](../Assets/Scripts/UI/MainMenuMapSelector.cs), [player.js](../monster-wars-api/src/services/player.js) và [maps.js](../monster-wars-api/src/routes/maps.js). | Chỉ ra nơi cấp thú đầu tiên, mở map đầu và kiểm tra map bị khóa. |
| 2 | Rừng nguyên sinh, Sa mạc tử địa, Băng nguyên. Đọc [chiến đấu](chien-dau.md), [BattleRoute](../Assets/Scripts/Gameplay/BattleRoute.cs), [EnemyAI](../Assets/Scripts/Gameplay/EnemyAI.cs), [EnemyPatterns](../Assets/Scripts/Gameplay/EnemyPatterns.cs). | Theo một đợt quái từ Approach đến Waves, giải thích cách chọn quái, độ khó và hành vi boss. So sánh cấu hình ba map, chỉ cần trình bày vòng lặp chung một lần. |
| 3 | Di chuyển, va chạm, HP, MP, animation và kỹ năng. Đọc [PlayerController2D](../Assets/Scripts/PlayerController2D.cs), [SkillManager](../Assets/Scripts/Core/SkillManager.cs), [BattleHud](../Assets/Scripts/Gameplay/BattleHud.cs), [DragonCast](../Assets/Scripts/Gameplay/DragonCast.cs). | Nhấn H rồi J. Chỉ ra nơi gán phím, kiểm tra MP, hồi chiêu và gây sát thương. Giải thích vì sao Rồng bay được còn Sói chỉ nhảy. |
| 4 | Thắng thua, EXP, mở thú, tiến hóa, nâng chiêu, nhiệm vụ và thành tựu. Đọc [sessions.js](../monster-wars-api/src/routes/sessions.js), [pets.js](../monster-wars-api/src/routes/pets.js), [phát triển nhân vật](phat-trien-nhan-vat.md). | Theo dõi kết quả từ màn thắng đến PlayerScene, QuestScene, AchievementScene. Giải thích điều kiện mở Bạch Hổ Băng và giới hạn cấp kỹ năng. |

**Luồng cần nhớ**  
Chọn map → `POST /api/sessions/start` → nhận `sessionId` → đánh các đợt quái → `POST /api/sessions/:id/finish` → cập nhật tiến trình.

**Bảng cần nắm**  
GameMap, MapMonster, Monster, UserMap, GameSession, GameSessionDrop, UserPet, UserPetSkill, UserQuest, UserAchievement.

## Người 2 · Bạn phụ trách khai thác, kinh tế và multiplayer

| Buổi | Nội dung và thứ tự đọc | Bài thực hành |
| --- | --- | --- |
| 1 | Hang Ngọc Bích. Đọc [CrystalMine](scenes/CrystalMine.md), [CrystalField](../Assets/Scripts/Gameplay/CrystalField.cs), phần Vaults trong [BattleZones](../Assets/Scripts/Gameplay/BattleZones.cs) và [zones.js](../monster-wars-api/src/routes/zones.js). | Vào hang, xem cấp quái, hạ quái giữ rương và kiểm tra kho. Chỉ ra dữ liệu nào client báo lên và server kiểm tra gì để tránh nhận trùng. |
| 2 | Túi đồ, cửa hàng, trang bị, cường hóa, bộ đồ và ngoại hình. Đọc [Shop](../Assets/Scripts/Data/Shop.cs), [BattleBag](../Assets/Scripts/Gameplay/BattleBag.cs), [ProgressionPanel](../Assets/Scripts/Data/ProgressionPanel.cs), [gear.js](../monster-wars-api/src/services/gear.js) và [shop.js](../monster-wars-api/src/routes/shop.js). | Dùng tài khoản thử để so sánh số lượng, số dư và chỉ số trước và sau một giao dịch. Phân biệt dùng vật phẩm trong trận với mặc trang bị ngoài trận. |
| 3 | Đấu trường Thiên Vân, phòng riêng, ghép trận, đồng bộ vị trí, HP, MP và kỹ năng. Đọc [ArenaPanel](../Assets/Scripts/Data/ArenaPanel.cs), [ArenaConnection](../Assets/Scripts/Gameplay/ArenaConnection.cs), Duel và ShowRound trong BattleZones, [arenaSocket.js](../monster-wars-api/src/arenaSocket.js). | Dùng hai tài khoản vào cùng phòng. Giải thích một lần nhấn J từ lúc gửi lệnh đến lúc đối thủ thấy HP giảm. Chỉ ra phần tính sát thương phía server. |
| 4 | Co-op boss, hồi sinh, mất kết nối, lịch sử, điểm mùa và triển khai. Đọc [đấu trường](dau-truong.md), [arena.js](../monster-wars-api/src/services/arena.js), phần `/pvp` trong maps.js và [Render/TiDB](render-tidb.md). | Phân biệt phòng riêng với trận hạng. Giải thích dữ liệu nào mất khi restart API, dữ liệu nào còn trong TiDB và điều kiện thắng boss co-op. |

**Hai luồng cần nhớ**

- Khai thác → `POST /api/zones/join` với `rank=false` → Vaults → `POST /api/zones/chest` → kho đồ.
- Đấu trường → `POST /api/zones/join` với `rank=true` → nhận mã định danh phòng → WebSocket `/api/zones/ws` → ShowRound → kết quả và lịch sử. Trường `mode` phân biệt ranked, private và coop.

**Bảng và dữ liệu cần nắm**  
Item, UserItem, CurrencyLedger, RewardReceipt, PlayerProfile. Phòng đang chơi nằm trong RAM của tiến trình API. Mã mời sáu số và mã định danh phòng dùng để đồng bộ là hai giá trị khác nhau.

## Cách chia những file dùng chung

| File | Người 1 | Người 2 |
| --- | --- | --- |
| BattleSession.cs | Start, Cast, Waves, End, Finish | Nhánh Mine/Arena, PendingRoom, chuyển lệnh sang Duel |
| ApiSceneController.cs | Hồ sơ, thú, kỹ năng, nhiệm vụ, thành tựu | Túi đồ, chọn vật phẩm, liên kết cửa hàng và trang bị |
| BattleHud.cs | Gán phím, thanh HP/MP cá nhân, hồi chiêu | Mã phòng, ping, HP/MP đối thủ, kết quả PvP |
| maps.js | Tiến trình và mở khóa map | Lịch sử, điểm và bảng xếp hạng mùa |

## Ghép demo · 30 phút

- **10 phút người 1** — Vào menu, chọn thú, đánh một đợt quái rồi giải thích phần thưởng. Chuẩn bị sẵn tài khoản mở đủ map để so sánh ba vùng.
- **10 phút người 2** — Mở rương, kiểm tra kho, tạo phòng và mời người 1 vào. Cả hai dùng cùng URL máy chủ và hai tài khoản riêng. Dùng phòng riêng để demo giao chiến, dùng lịch sử trận hạng để giải thích điểm mùa.
- **10 phút hỏi chéo** — Người 1 hỏi vì sao vào hang lại thấy GamePlayMap1 trong Editor. Người 2 hỏi vì sao kỹ năng PvE và PvP dùng cùng phím nhưng sát thương được tính ở hai nơi. Mỗi người mở đúng hàm xử lý để trả lời.
