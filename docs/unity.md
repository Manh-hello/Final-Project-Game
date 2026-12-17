# Đọc GameObject, component và tài nguyên

[← Mục lục](README.md) · [Cây 22 scene](scenes.md) · [Script theo file](csharp.md) · [Prefab](prefabs.md) · [Tìm tài sản](files.md)

## Cách tra một đối tượng

1. Mở [trang MainMenu](scenes/MainMenu.md). Tìm EnterButton. Đường dẫn bắt đầu từ MainCanvas, sau đó Screens và HubScreen. Trong Hierarchy, mở theo thứ tự này.
2. Chọn đối tượng và đọc Inspector. Component Button nhận click, LoadSceneButton có trường sceneName và loadingScene. Xem cả MainMenuMapSelector khi đang chạy vì listener có thể được gắn lại.
3. Nếu đối tượng là prefab, chọn nguồn trong Project và kiểm tra Overrides của instance. Ví dụ [PlayerScene](scenes/PlayerScene.md) tham chiếu năm instance [PetRow](../Assets/Prefabs/UI/PetRow.prefab). Sửa nguồn có thể ảnh hưởng tất cả hàng.
4. Nếu đối tượng chỉ có khi Play, tìm `new GameObject`, `Instantiate`, `AddComponent` hoặc `RuntimeInitializeOnLoadMethod` trong [Assets/Scripts](../Assets/Scripts/Data/ApiSceneController.cs). Thay đổi tạm trong Play Mode thường mất sau khi dừng.

## Bảng đọc Inspector

| Component | Tác dụng trong project | Kiểm tra khi lỗi |
| --- | --- | --- |
| Transform | Vị trí, xoay, scale theo cha | So sánh localPosition với position, đặc biệt khi hiệu ứng gắn vào Player |
| RectTransform | Định vị UI theo anchor, pivot và kích thước | Nút lệch ở màn hình hẹp thường liên quan anchor hoặc CanvasScaler |
| Camera | Quyết định vùng nhìn | Tag MainCamera, orthographicSize và tọa độ camera |
| UniversalAdditionalCameraData, Light2D | Dữ liệu URP của camera và chiếu sáng 2D | Renderer2D, material của sprite và sorting layer được đèn tác động |
| AudioListener | Điểm nghe của người chơi | Nếu có cảnh báo nhiều listener, kiểm tra camera nào còn bật |
| AudioSource | Phát nhạc và clip tại runtime | Âm lượng, mute và thiết lập mw.audioEnabled |
| SpriteRenderer | Vẽ thú, địa hình, icon vật phẩm trong thế giới | sprite, flipX, color, sortingLayer và sortingOrder |
| Animator | Điều khiển clip và trạng thái hoạt ảnh | BattleSession tắt Animator trên Player rồi tự đặt sprite cho Pet artwork |
| Rigidbody2D | Mô phỏng vị trí và vận tốc | bodyType, simulated, gravityScale và chế độ phát hiện va chạm |
| CapsuleCollider2D | Vùng va chạm bo tròn của Player | offset, size và isTrigger. Hình vẽ và collider có thể khác kích thước |
| BoxCollider2D, PolygonCollider2D | Khối đặc, nền, bậc hoặc dốc | Bật Gizmos và so biên collider với hình. Kiểm tra ma trận layer |
| Canvas, CanvasScaler, CanvasRenderer | Mặt phẳng UI, tỉ lệ tham chiếu và kết xuất đồ họa | Canvas.sortingOrder và referenceResolution. HUD dùng 1280 × 720 |
| CanvasGroup | Độ trong suốt và quyền tương tác của nhóm | alpha bằng 0 vẫn có thể chặn chuột nếu blocksRaycasts còn bật |
| GraphicRaycaster | Tìm UI dưới con trỏ trên Canvas | Hình trang trí có raycastTarget có thể che nút |
| EventSystem, InputSystemUIInputModule | Chuyển sự kiện thiết bị vào UI | Kiểm tra EventSystem hoạt động và module input đúng |
| Button, Image | Nhận click và hiển thị sprite hoặc nền | Kiểm tra interactable, targetGraphic, listener trong Awake và Start |
| TextMeshProUGUI, TMP_InputField | Hiển thị chữ và nhận dữ liệu đăng nhập | Font hỗ trợ tiếng Việt, tham chiếu ô nhập, kiểu nhập và placeholder |
| Text | Nhãn uGUI tạo động trong shop và trận | Xem font, kích cỡ, rich text và bounds. Có màn dùng TMP, có màn dùng Text |
| LayoutElement | Gợi ý kích thước khi dàn UI | preferredWidth, preferredHeight và layout cha |
| Mask, RectMask2D | Giới hạn vùng vẽ con theo hình hoặc hình chữ nhật | Icon bị cắt khi vượt ra ngoài cha |
| Shadow, Outline | Đổ bóng và viền chữ | Màu, độ lệch và độ tương phản với nền |

Các component tự viết như PlayerController2D, Health, SkillManager và ScreenButton được giải thích theo từng file trong [C#](csharp.md). Giá trị target trong ScreenButton lưu theo thứ tự enum [ScreenId](../Assets/Scripts/UI/UIScreenManager.cs).

| Giá trị | Tên enum | Hành vi trong ScreenButton |
| ---: | --- | --- |
| 0 | Hub | MainMenu |
| 1 | CharacterSelect | Chưa ánh xạ scene |
| 2 | PlayerManagement | PlayerScene |
| 3 | Profile | ProfileScene |
| 4 | Inventory | InventoryScene |
| 5 | Quest | QuestScene |
| 6 | Achievement | AchievementScene |
| 7 | Bestiary | Sổ quái mở từ FieldGuide, không có scene riêng trong switch |
| 8 | Settings | Bật hoặc tắt MainMenuSettingsPanel |
| 9 | LoadingMap1 | LoadingMap1Scene |

Thêm mục enum vào giữa có thể làm các giá trị số đang lưu trỏ sai đích. Kiểm tra các scene và prefab có trường target sau khi thay đổi thứ tự.

## Bản đồ tài nguyên

| Nguồn | Cách dùng | Khi chỉnh sửa |
| --- | --- | --- |
| [BattleCatalog.asset](../Assets/Resources/BattleCatalog.asset) | Kit theo mã thú, sprite, hiệu ứng, âm thanh và prefab địch | Mỗi kit cần đủ 12 khung movement, 16 khung casts và 4 ô cho icon, effect, sound |
| [Catalog chân dung](../Assets/Resources/MonsterWarsPetSpriteCatalog.asset) | Tra ảnh thú cơ bản | So mã loài với API, chú ý CarnivorousPlant |
| [PetForms.png](../Assets/Resources/PetForms.png) | Ba cột Dragon, Wolf, Cây. Bậc 2 ở trên, bậc 3 ở dưới | PetForms.Get cắt bằng chiều rộng chia 3 và chiều cao chia 2 |
| [GearIcons.png](../Assets/Resources/GearIcons.png) | Lưới 2 × 2 | Theo thứ tự trái sang phải, từ trên xuống là starter_charm, forest_gem, sand_boots, frost_charm |
| [ZoneFields.png](../Assets/Resources/ZoneFields.png) | Hang phía trên, đấu trường phía dưới | Backdrop cắt theo nửa chiều cao và bỏ mép giáp nhau |
| [ClaimButtonBackground.png](../Assets/Resources/ClaimButtonBackground.png) | Nền nút dùng chung | Kiểm tra kiểu import Sprite và cách co giãn |
| [BattleAudio](../Assets/Resources/BattleAudio/audio-pack.json) | Clip gọi theo tên như forest, dunes, snow, boss, revive | Đổi tên cần sửa đường dẫn Resources.Load |
| [Âm thanh kỹ năng](../Assets/Audio/audio-pack.json) | Clip của từng đòn, được kit tham chiếu | So thứ tự với slot trong combat.js |
| [InputSystem_Actions](../Assets/Settings/InputSystem_Actions.inputactions) | Cấu hình action của Input System | Các phím đọc trực tiếp bằng Keyboard.current còn phải đổi trong script |
| [Renderer2D](../Assets/Settings/Renderer2D.asset) và [UniversalRP](../Assets/Settings/UniversalRP.asset) | Kết xuất 2D và pipeline | Kiểm tra GraphicsSettings và QualitySettings nếu Editor khác build |

**Tìm một sprite bị mất.** Mở asset .meta của ảnh, lấy guid, tìm trong prefab, .unity hoặc .asset. fileID cho biết sprite con cụ thể trong cùng ảnh. Giữ .meta đi cùng file khi di chuyển. Với đường dẫn `Resources.Load`, tra thêm chuỗi tên trong C# vì có thể không có GUID tham chiếu trực tiếp.

**Đọc file trong Git.** .anim chứa clip, .controller chứa sơ đồ trạng thái, .prefab là mẫu đối tượng, .unity lưu scene. Assets/Editor chứa công cụ chạy trong Editor. Art ở gốc là tư liệu ngoài Assets. Captures chứa ảnh đối chiếu, có thể cũ hơn giao diện hiện hành.
