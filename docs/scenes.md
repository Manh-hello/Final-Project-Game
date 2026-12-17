# Tra cứu scene

[← Mục lục](README.md)

Đọc theo cột Build để đối chiếu [EditorBuildSettings](../ProjectSettings/EditorBuildSettings.asset). Thứ tự trong danh sách khác thứ tự người chơi đi qua. Bấm tên để xem cây GameObject và cấu hình.

| Trạng thái | Scene | Vai trò | Script nội bộ trực tiếp |
| --- | --- | --- | --- |
| Build 0 | [LoadingScene](scenes/LoadingScene.md) | Cổng vào game và màn tải dùng chung. Bắt đầu Play ở đây để tạo phiên, sau đó đi MainMenu hoặc đích đã lưu. | LoadingScreen |
| Build 1 | [MainMenu](scenes/MainMenu.md) | Chọn một trong ba map, xem ví và thú. Sổ tay, SHOP, Khai thác và Đấu hạng do MountBook thêm khi có phiên. | ScreenButton, UIScreen, LoadSceneButton, UIScreenManager |
| Build 2 | [ProfileScene](scenes/ProfileScene.md) | Hồ sơ tài khoản và ảnh thú. Cấp tài khoản và cấp thú thuộc hai bản ghi khác nhau. | ScreenButton |
| Build 3 | [QuestScene](scenes/QuestScene.md) | Danh sách nhiệm vụ theo kỳ. Khi không thể nhận, so sánh progress, target và status từ /api/quests. | ScreenButton |
| Build 4 | [AchievementScene](scenes/AchievementScene.md) | Danh sách thành tựu dài hạn. Phân biệt trạng thái đã mở với đã nhận thưởng. | ScreenButton |
| Build 5 | [PlayerScene](scenes/PlayerScene.md) | Chọn thú, xem kỹ năng, nâng cấp và tiến hóa. Bấm icon để đổi kỹ năng, đối chiếu skillPage với slotIndex. | ScreenButton |
| Build 6 | [InventoryScene](scenes/InventoryScene.md) | Mở ở tab tất cả. Lọc category, dùng tinh thể hoặc đổi trang bị. Đọc RenderInventory và SelectItem. | ScreenButton |
| Build 7 | [LoadingMap1Scene](scenes/LoadingMap1Scene.md) | Màn tải trung gian cho GamePlayMap1. Kiểm tra đích từ SceneLoader và fallbackScene trên LoadingScreen. | LoadingScreen |
| Build 8 | [LoadingMap2Scene](scenes/LoadingMap2Scene.md) | Màn tải trung gian cho GamePlayMap2. Kiểm tra đích từ SceneLoader và fallbackScene trên LoadingScreen. | LoadingScreen |
| Build 9 | [LoadingMap3Scene](scenes/LoadingMap3Scene.md) | Màn tải trung gian cho GamePlayMap3. Kiểm tra đích từ SceneLoader và fallbackScene trên LoadingScreen. | LoadingScreen |
| Build 10 | [GamePlayMap1](scenes/GamePlayMap1.md) | Rừng nguyên sinh. Nấm tinh, Cóc độc và Cổ thụ. Cũng là scene nền dùng chung của hang và đấu trường. | ForestCameraFollow, GameManager, EnemySpawner, PlayerController2D, SkillManager, Health, Mana, UIBar |
| Build 11 | [GamePlayMap2](scenes/GamePlayMap2.md) | Sa mạc tử địa. Bọ cạp, Hổ mang và Hoàng đế cát. Kiểm tra mở khóa sau khi thắng rừng. | ForestCameraFollow, PlayerController2D, SkillManager |
| Build 12 | [GamePlayMap3](scenes/GamePlayMap3.md) | Băng nguyên. Thú băng, Hồn tuyết và Khổng lồ băng. Kiểm tra hiệu ứng đóng băng và trạng thái sau trận cuối. | ForestCameraFollow, PlayerController2D, SkillManager |
| Build 13 | [CrystalMine](scenes/CrystalMine.md) | Điểm vào hang tài nguyên. Sau khi chuyển sang GamePlayMap1, Vaults dựng rương và quái canh theo phản hồi /api/zones/join. | CrystalField |
| Build 14 | [CrystalArena](scenes/CrystalArena.md) | Điểm vào PvP. CrystalField chuyển sang GamePlayMap1, sau đó BattleZones.Duel đồng bộ phòng. Sân và đối thủ được dựng lúc chạy. | CrystalField |
| Ngoài build | [GamePlayMap1_BeforeForest](scenes/GamePlayMap1_BeforeForest.md) | Bản sao trước khi tích hợp rừng. Chỉ dùng để đối chiếu với map 1 hiện tại. | — |
| Ngoài build | [GameLogicTest](scenes/GameLogicTest.md) | Scene thử nghiệm gameplay, dùng để xem các đối tượng và hành vi riêng lẻ. | ForestAmbient, UIBar, SkillManager, PlayerController2D, Health, Mana, EnemySpawner, ForestCameraFollow, GameManager, GameplayDoctor |
| Ngoài build | [SampleScene](scenes/SampleScene.md) | Scene mẫu Unity. Xem hierarchy để so sánh với các scene đã cấu hình. | — |
| Ngoài build | [URP2DSceneTemplate](scenes/URP2DSceneTemplate.md) | Mẫu tạo scene URP 2D trong Settings. Dùng để kiểm tra thành phần mặc định của mẫu. | — |
| Ngoài build | [0 (1)](scenes/0__1_.md) | Bản phục hồi trong _Recovery. Dùng để đối chiếu trước khi khôi phục. | CameraFollow2D, PlayerController2D, PlayerSkills |
| Ngoài build | [0 (2)](scenes/0__2_.md) | Bản phục hồi trong _Recovery. Dùng để đối chiếu trước khi khôi phục. | CameraFollow2D, PlayerController2D, SkillManager |
| Ngoài build | [0](scenes/0.md) | Bản phục hồi trong _Recovery. Dùng để đối chiếu trước khi khôi phục. | — |
