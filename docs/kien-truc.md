# Kiến trúc và vòng đời

[← Mục lục](README.md) · [Scene](scenes.md) · [C#](csharp.md) · [API](api.md)

## Ranh giới trách nhiệm

```mermaid
flowchart LR
  UI[Scene và HUD] --> C[ApiSceneController hoặc BattleSession]
  C --> H[MonsterWarsApiClient]
  H -->|HTTP JSON| A[Express]
  A --> R[Router và middleware]
  R --> S[Service và Prisma]
  S --> DB[(MySQL)]
  R --> M[Phòng PvP trong bộ nhớ]
  C --> P[PlayerPrefs và cache]
```

Unity vẽ khung hình, nhận phím và điều khiển chiến đấu PvE. API quản lý tài khoản, ví và tiến độ. Với PvP, server mô phỏng vị trí và đòn đánh dựa trên input nhận được. MySQL lưu kết quả đã ghi. Trạng thái phòng đang chơi nằm trong tiến trình Node, nên khởi động lại API giữa trận sẽ làm mất phòng.

## Một lần mở game

1. [LoadingScreen.Start](../Assets/Scripts/UI/LoadingScreen.cs) lấy đích từ [SceneLoader](../Assets/Scripts/UI/SceneLoader.cs). Khi không có đích yêu cầu, LoadingScene dùng MainMenu. Nếu có token cũ, client gọi GET /api/me. Lỗi xác thực làm mất phiên, lỗi kết nối có nhánh giữ phiên cục bộ.
2. Khi cần đăng nhập, form gọi API xác thực. Một màn tải map không chứa form có thể chuyển qua LoadingScene. Nút chọn thú ban đầu dùng mã loài.
3. [ApiSceneController.Install](../Assets/Scripts/Data/ApiSceneController.cs) chạy qua RuntimeInitializeOnLoadMethod, tạo đối tượng sống qua các lần đổi scene. OnScene đánh dấu scene mới. LateUpdate gắn dữ liệu sau khi UIScreenManager chạy Start và trước khi Unity vẽ khung hình. Khi thiếu dữ liệu tài khoản, màn chờ che thông tin mẫu và cho phép nhấn thử lại nếu có lỗi.
4. Khi MainMenu có phiên, MountBook tạo Canvas chứa các nút bổ sung. Game tải song song hồ sơ, danh sách thú và bản đồ khi kiểm tra phiên vào MainMenu. Túi đồ và thành tựu được tải trước ở menu. /api/me cung cấp ví, /api/pets cung cấp thú đang chọn. [MainMenuMapSelector](../Assets/Scripts/UI/MainMenuMapSelector.cs) nối lại sự kiện EnterButton với ExploreSelectedMap.
5. [ScreenButton](../Assets/Scripts/UI/ScreenButton.cs) điều hướng tới các scene quản lý. Riêng Settings mở bảng ngay trong menu. Sổ tay và SHOP dùng chung lớp phủ của FieldGuide.

## Đọc các đường chuyển scene

```mermaid
flowchart TD
 L[LoadingScene] --> M[MainMenu]
 M --> U[Profile / Player / Inventory / Quest / Achievement]
 U --> M
 M --> T[LoadingMap1Scene, LoadingMap2Scene, LoadingMap3Scene]
 T --> G[GamePlayMap tương ứng]
 M --> Z[CrystalMine hoặc CrystalArena]
 Z -->|CrystalField.Start| F[GamePlayMap1]
 F -->|TakeMode| B[Vaults hoặc Duel]
 G -->|Hub| L
 B -->|Hub| L
```

Có ba cách điều hướng cần phân biệt khi sửa lỗi.

| Dấu hiệu | Điểm cần đọc | Ví dụ |
| --- | --- | --- |
| Scene thay ngay | SceneManager.LoadScene | Chọn InventoryScene |
| Đi qua thanh tải | SceneLoader.Load và ConsumeTargetScene | Khám phá map 2 qua LoadingMap2Scene |
| Vẫn ở scene cũ | Canvas và callback tạo bằng code | Mở shop, xem sổ quái, chọn trang bị |

**Ví dụ dễ nhầm.** Trong YAML, EnterButton có giá trị mặc định GamePlayMap1. Khi MainMenuMapSelector hoạt động, code xóa listener runtime cũ và gắn hàm dùng lựa chọn hiện hành. Nếu bấm sa mạc lại vào rừng, kiểm tra selectedIndex, dữ liệu /api/maps và callback trước khi đổi trường trong Inspector.

## Ai tạo đối tượng nào?

| Thời điểm | Điểm tạo | Tìm trong Play Mode |
| --- | --- | --- |
| Bắt đầu và khi cần gọi API | MonsterWarsApiClient.Ensure | Client giữ token và gửi request |
| Sau khi tải scene | ApiSceneController.Install | Đối tượng tồn tại qua scene |
| Vào menu có phiên | FieldGuide.MountBook | Field guide, Shade, Journal và các nút |
| Mở SHOP | Shop.OpenShop → ShopPage | Thẻ vật phẩm, số lượng và xác nhận |
| Player thức dậy | SkillManager.Awake | BattleSession trên Player |
| Chuẩn bị trận | BattleSession.Awake và Start | Health, Mana, BattleHud, Pet artwork, Battle HUD |
| Mở túi lần đầu | BattleHud.BuildBag | Supplies dưới Battle HUD |
| Gặp quái hoặc đối thủ | Waves, Vaults, ShowRound | Prefab địch hoặc SpriteRenderer và nhãn tạo động |

## Cách đọc lớp partial

Một lớp C# có thể được chia thành nhiều file. Các phần dưới đây cùng dùng trạng thái của một instance. Tìm khai báo lớp chính trước khi tìm component trong Inspector.

| Lớp | Phần mở rộng | Dữ liệu liên kết |
| --- | --- | --- |
| ApiSceneController | FieldGuide, Shop | api, scene, overlay, sheet, revision, processing |
| BattleSession | BattleRoute, BattleSupplies, BattleSpellArt, BattleZones | Data, hp, mana, actor, hud, enemies, Ground |
| BattleHud | BattleBag, BattleSkin | battle, root, modal, Label, ButtonAt |
| EnemyAI | EnemyPatterns | battle, rb, health, rank, attackDamage |

## Cache, bất đồng bộ và thời gian

- Fetch có thể gọi callback **hai lần**, lần đầu từ cache rồi cập nhật khi phản hồi HTTP khác dữ liệu cũ. Các GET cùng đường dẫn tài khoản dùng chung yêu cầu đang chạy và tái sử dụng kết quả trong 5 giây. Thao tác ghi thành công buộc GET tiếp theo kiểm tra lại máy chủ. Khi chuyển scene, Fetch bỏ qua phản hồi thuộc màn hình trước. Khi render danh sách phải dọn slot cũ. Khi đổi tab nhanh, kiểm tra revision của FieldGuide hoặc tabAtRequest của túi đồ.
- Unity dùng JsonUtility. Trường JSON cần trùng tên và kiểu với lớp dữ liệu C#. Ví dụ profile.gold được gửi dưới dạng chuỗi, gems là số. Phân biệt giá trị 0 thật với trường bị thiếu khi parse.
- MonsterWarsApiClient.Request thử gia hạn sau 401 và chia sẻ lần refresh đang chạy. Refresh token cũ bị thu hồi ở API. Khi đổi máy chủ, khóa lưu phiên có tiền tố theo ServerScope.
- Time.timeScale bằng 0 dừng nhiều xử lý vật lý và coroutine dùng WaitForSeconds. WaitForSecondsRealtime vẫn chạy. PvP dựa vào đồng hồ server, mở menu không dừng trận.
- PlayerPrefs lưu tùy chọn và dữ liệu hiển thị gần nhất. Đối chiếu dữ liệu thật bằng GET /api/me, /api/pets và /api/inventory khi số trên UI chưa khớp.
