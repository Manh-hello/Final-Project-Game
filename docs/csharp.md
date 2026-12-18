# C# theo từng tệp

[← Mục lục](README.md)

Tìm theo tên file. Bấm tên file để mở mã. Danh sách phương thức chỉ trích khai báo nhận diện được, có thể thiếu hàm lồng hoặc chữ ký nhiều dòng. Trường SerializeField cho biết chỗ cần kiểm tra trong Inspector. Giá trị đã lưu xem theo scene.

## Assets/Editor

### ApiSessionTools

[ApiSessionTools.cs](../Assets/Editor/ApiSessionTools.cs)

Xóa phiên API cục bộ trong Editor để thử lại đăng nhập. Không xóa tài khoản trên MySQL.

- Menu Editor — `Monster Wars/Clear local API session`
- Phương thức — `ClearLocalApiSession`

### BiomeMapBuilder

[BiomeMapBuilder.cs](../Assets/Editor/BiomeMapBuilder.cs)

Dựng địa hình sa mạc và tuyết theo chiều rộng rừng. Kiểm tra prefab, vị trí platform và collider sau khi chạy.

- Menu Editor — `Tools/Biome Maps/Build Desert and Snow`
- Phương thức — `BuildAll`, `Folder`, `CopyArt`, `BuildAssets`, `LargestComponent`, `BuildMap`, `DesertLayout`, `SnowLayout`, `Gap`, `Rand`, `Group`, `Marker`, `Place`, `Platform`, `Pool`, `Stretch`, `Wall`

### ForestMapBuilder

[ForestMapBuilder.cs](../Assets/Editor/ForestMapBuilder.cs)

Tách mảnh ảnh rừng, bố trí nền, nền đất và vật trang trí. Có thể ghi lại tài nguyên đã chỉnh tay.

- Menu Editor — `Tools/Forest Map/Build in GamePlayMap1`
- Phương thức — `Build`, `Folder`, `Scan`, `GetSpriteOutlines`, `Outlines`, `Simplify`, `MakePrefab`, `Group`, `Rand`, `InGap`, `Place`, `Platform`, `Stretch`, `Marker`

### ForestMapIntegration

[ForestMapIntegration.cs](../Assets/Editor/ForestMapIntegration.cs)

Ghép rừng thiết kế với GamePlayMap1 đang có. Đối chiếu camera và điểm xuất phát sau khi ghép.

- Menu Editor — `Tools/Forest Map/Integrate with current GamePlayMap1`
- Phương thức — `Integrate`, `Boundary`

### GamePlayMap1GameplaySetup

[GamePlayMap1GameplaySetup.cs](../Assets/Editor/GamePlayMap1GameplaySetup.cs)

Thiết lập đối tượng gameplay cho bản đồ đầu. Kiểm tra thay đổi YAML trước khi giữ kết quả.

- Menu Editor — `Monster Wars/Gameplay/Set up GamePlayMap1`
- Phương thức — `Apply`, `ConfigureSpawner`, `ConfigureManager`, `BindResultButtons`, `FindTransform`, `FindGameObject`, `FindDirectChild`

### MainMenuMapHitAreaSetup

[MainMenuMapHitAreaSetup.cs](../Assets/Editor/MainMenuMapHitAreaSetup.cs)

Lưu vùng nhận click cho ba thẻ map. Dùng khi thay đổi kích thước hoặc vị trí thẻ.

- Menu Editor — `Tools/Monster Wars/Save MainMenu map click areas`
- Phương thức — `SaveMapClickAreas`, `SetWalletPlaceholder`

### PetPrefabGenerator

[PetPrefabGenerator.cs](../Assets/Editor/PetPrefabGenerator.cs)

Sinh prefab trưng bày thú. Dùng riêng với đối tượng chiến đấu có điều khiển và vật lý.

- Menu Editor — `Monster Wars/Generate pet display prefabs`
- Phương thức — `GenerateMissingOnProjectOpen`, `Generate`

### WindowsRelease

[WindowsRelease.cs](../Assets/Editor/WindowsRelease.cs)

Lấy scene bật trong Build Settings, kiểm tra scene mở đầu rồi build Windows x64. Đọc Logs/WindowsRelease.txt nếu lỗi.

- Menu Editor — `Monster Wars/Build/Windows x64`
- Phương thức — `Build`

## Assets/Plugins/Demigiant/DOTween/Modules

### DOTweenModuleAudio

[DOTweenModuleAudio.cs](../Assets/Plugins/Demigiant/DOTween/Modules/DOTweenModuleAudio.cs)

Module DOTween của Demigiant cho Audio. Đọc khi cần đối chiếu extension tween và điều kiện biên dịch của thư viện.

- Phương thức — `DOComplete`, `DOKill`, `DOFlip`, `DOGoto`, `DOPause`, `DOPlay`, `DOPlayBackwards`, `DOPlayForward`, `DORestart`, `DORewind`, `DOSmoothRewind`, `DOTogglePause`

### DOTweenModuleEPOOutline

[DOTweenModuleEPOOutline.cs](../Assets/Plugins/Demigiant/DOTween/Modules/DOTweenModuleEPOOutline.cs)

Module DOTween của Demigiant cho EPOOutline. Đọc khi cần đối chiếu extension tween và điều kiện biên dịch của thư viện.

- Phương thức — `DOKill`

### DOTweenModulePhysics

[DOTweenModulePhysics.cs](../Assets/Plugins/Demigiant/DOTween/Modules/DOTweenModulePhysics.cs)

Module DOTween của Demigiant cho Physics. Đọc khi cần đối chiếu extension tween và điều kiện biên dịch của thư viện.

- Phương thức — `DOJump`

### DOTweenModulePhysics2D

[DOTweenModulePhysics2D.cs](../Assets/Plugins/Demigiant/DOTween/Modules/DOTweenModulePhysics2D.cs)

Module DOTween của Demigiant cho Physics2D. Đọc khi cần đối chiếu extension tween và điều kiện biên dịch của thư viện.

- Phương thức — `DOJump`

### DOTweenModuleSprite

[DOTweenModuleSprite.cs](../Assets/Plugins/Demigiant/DOTween/Modules/DOTweenModuleSprite.cs)

Module DOTween của Demigiant cho Sprite. Đọc khi cần đối chiếu extension tween và điều kiện biên dịch của thư viện.

- Phương thức — `DOGradientColor`, `DOBlendableColor`

### DOTweenModuleUI

[DOTweenModuleUI.cs](../Assets/Plugins/Demigiant/DOTween/Modules/DOTweenModuleUI.cs)

Module DOTween của Demigiant cho UI. Đọc khi cần đối chiếu extension tween và điều kiện biên dịch của thư viện.

- Phương thức — `DOGradientColor`, `DOPunchAnchorPos`, `DOShakeAnchorPos`, `DOJumpAnchorPos`, `DONormalizedPos`, `DOHorizontalNormalizedPos`, `DOVerticalNormalizedPos`, `DOBlendableColor`, `SwitchToRectTransform`

### DOTweenModuleUIToolkit

[DOTweenModuleUIToolkit.cs](../Assets/Plugins/Demigiant/DOTween/Modules/DOTweenModuleUIToolkit.cs)

Module DOTween của Demigiant cho UIToolkit. Đọc khi cần đối chiếu extension tween và điều kiện biên dịch của thư viện.

- Phương thức — `DOPunch`, `DOShake`

### DOTweenModuleUnityVersion

[DOTweenModuleUnityVersion.cs](../Assets/Plugins/Demigiant/DOTween/Modules/DOTweenModuleUnityVersion.cs)

Module DOTween của Demigiant cho UnityVersion. Đọc khi cần đối chiếu extension tween và điều kiện biên dịch của thư viện.

- Phương thức — `DOGradientColor`, `WaitForCompletion`, `WaitForRewind`, `WaitForKill`, `WaitForElapsedLoops`, `WaitForPosition`, `WaitForStart`, `AsyncWaitForCompletion`, `AsyncWaitForRewind`, `AsyncWaitForKill`, `AsyncWaitForElapsedLoops`, `AsyncWaitForPosition`, `AsyncWaitForStart`

### DOTweenModuleUtils

[DOTweenModuleUtils.cs](../Assets/Plugins/Demigiant/DOTween/Modules/DOTweenModuleUtils.cs)

Module DOTween của Demigiant cho Utils. Đọc khi cần đối chiếu extension tween và điều kiện biên dịch của thư viện.

- Phương thức — `Init`, `Preserver`, `PlaymodeStateChanged`, `SetOrientationOnPath`, `HasRigidbody2D`, `HasRigidbody`

## Assets/Scripts/Core

### BeamEffect

[BeamEffect.cs](../Assets/Scripts/Core/BeamEffect.cs) · `BeamEffect`

Điều khiển hiệu ứng dạng tia theo hướng tung chiêu. Trong BattleSession, script trên bản sao hiệu ứng bị tắt khi tái sử dụng hình ảnh.

- Phương thức — `Start`, `LateUpdate`
- Tham chiếu trực tiếp — [fire-breath](../Assets/Art/Sprites/Effects/Dragon/Prefabs/fire-breath.prefab)

### PlayerSkills

[PlayerSkills.cs](../Assets/Scripts/Core/PlayerSkills.cs) · `PlayerSkills`

Bộ Skill cũ chứa effectPrefab, spawnPoint, Animator và hồi chiêu. Khi sửa phím H J K L của bản build, xem SkillManager và BattleHud.

- Trường riêng có SerializeField — `sprite`
- Phương thức — `Awake`, `Update`, `UseSkill`, `GetAimDirection`, `FindNearestEnemy`
- Tham chiếu trực tiếp — [0 (1)](../Assets/_Recovery/0%20%281%29.unity)

### SkillEffect

[SkillEffect.cs](../Assets/Scripts/Core/SkillEffect.cs) · `SkillEffect`

Hành vi gốc của prefab kỹ năng. BattleSession.Release tự xử lý trúng đòn, tránh tính sát thương lần thứ hai ở prefab.

- Phương thức — `Launch`, `Start`, `Update`, `OnTriggerEnter2D`
- Tham chiếu trực tiếp — [PlantBite](../Assets/Art/Sprites/Effects/CarnivorousPlant/Prefabs/PlantBite.prefab), [PlantHeal](../Assets/Art/Sprites/Effects/CarnivorousPlant/Prefabs/PlantHeal.prefab), [PlantThornWhip](../Assets/Art/Sprites/Effects/CarnivorousPlant/Prefabs/PlantThornWhip.prefab), [PlantVenom](../Assets/Art/Sprites/Effects/CarnivorousPlant/Prefabs/PlantVenom.prefab), [dragon_echo](../Assets/Art/Sprites/Effects/Dragon/Prefabs/dragon_echo.prefab), [dragon_meteor](../Assets/Art/Sprites/Effects/Dragon/Prefabs/dragon_meteor.prefab), [dragon_nor](../Assets/Art/Sprites/Effects/Dragon/Prefabs/dragon_nor.prefab), [fire-breath](../Assets/Art/Sprites/Effects/Dragon/Prefabs/fire-breath.prefab), [WolfClaw](../Assets/Art/Sprites/Effects/Wolf/Prefabs/WolfClaw.prefab), [WolfDash](../Assets/Art/Sprites/Effects/Wolf/Prefabs/WolfDash.prefab), [WolfFang](../Assets/Art/Sprites/Effects/Wolf/Prefabs/WolfFang.prefab), [WolfHowl](../Assets/Art/Sprites/Effects/Wolf/Prefabs/WolfHowl.prefab)

### SkillManager

[SkillManager.cs](../Assets/Scripts/Core/SkillManager.cs) · `SkillManager`

Đọc hotkey từng SkillSlot. Trong GamePlayMap, Awake thêm BattleSession, thao tác cast chuyển sang BattleSession.Cast.

- Trường riêng có SerializeField — `sprite`
- Phương thức — `Awake`, `Update`, `UseById`, `UseByIndex`, `Cast`
- Tham chiếu trực tiếp — [GameLogicTest](../Assets/Scenes/GameLogicTest.unity), [GamePlayMap1](../Assets/Scenes/GamePlayMap1.unity), [GamePlayMap2](../Assets/Scenes/GamePlayMap2.unity), [GamePlayMap3](../Assets/Scenes/GamePlayMap3.unity), [0 (2)](../Assets/_Recovery/0%20%282%29.unity)

## Assets/Scripts/Data

### ApiSceneController

[ApiSceneController.cs](../Assets/Scripts/Data/ApiSceneController.cs) · `ApiSceneController`

Theo dõi sceneLoaded, lấy hồ sơ, thú, túi đồ, nhiệm vụ và thành tựu. Tìm nhiều node bằng tên. Khi đổi tên UI phải sửa cả hàm tìm.

- Phương thức — `Install`, `OnEnable`, `OnDisable`, `Start`, `OnScene`, `LateUpdate`, `ShowLoadingCover`, `LoadScene`, `Fetch`, `LoadProfile`, `ApplyMainMenuProfile`, `RefreshWallet`, `LoadPets`, `LoadQuests`, `LoadAchievements`, `LoadItems`, `LoadInventoryWallet`, `ApplyWalletCache`, `ApplyWallet`, `ApplyWalletFromCachedProfile`, `TryParseProfile`, `SetWalletDisplay`, `RenderPetList`, `UpgradeSkill`, `ApplySelectedPet`, `ApplyPetSprite`, `SetImageSprite`, `SelectPetAt`, `RenderQuestPage`, `SelectQuest`, `RenderAchievementPage`, `SelectAchievement`, `RenderRows`, `SetRowText`, `BindClaimButton`, `ConfigureClaim`, `BindPager`, `ChangePage`, `ClaimQuest`, `ClaimAchievement`, `BindInventoryCategories`, `BindCategory`, `RenderInventory`, `SelectItem`, `UseItemAt`, `CreateTextHitArea`, `OverlayText`, `SetOverlayText`, `ClearGenerated`, `ClearDetail`, `SetProgress`, `ShowStatus`, `HandleApiError`, `DisplayPetName`, `FormatPlayTime`, `FindObject`, `FindRect`, `FindButton`, `FindText`, `SetText`

### ArenaPanel

[ArenaPanel.cs](../Assets/Scripts/Data/ArenaPanel.cs) · `ApiSceneController`

Cho phép tạo phòng hoặc nhập mã, ghép trận và xem lịch sử cùng bảng xếp hạng theo tháng.

- Phương thức — `ArenaMenu`, `Mode`, `InvitePage`, `JoinArena`, `EnterArena`, `SeasonPage`, `RenderSeason`

### FieldGuide

[FieldGuide.cs](../Assets/Scripts/Data/FieldGuide.cs) · `ApiSceneController`

Phần của ApiSceneController tạo Sổ tay, liên kết hai chế độ mới, shop, trang bị và hộp tiến hóa. revision bỏ kết quả của trang đã đóng.

- Phương thức — `Card`, `Note`, `Chip`, `Picture`, `MountBook`, `CloseBook`, `Header`, `ErrorPage`, `ShowPage`, `ReadPage`, `MonsterArt`, `BestiaryPage`, `GearPage`, `EquipItem`, `Scores`, `ScorePage`, `Badge`, `Daily`, `CollectActivity`, `ClaimDay`, `PreviewForm`, `Reveal`, `ChangeForm`

### MonsterWarsApiClient

[MonsterWarsApiClient.cs](../Assets/Scripts/Data/MonsterWarsApiClient.cs) · `MonsterWarsApiClient`

Đối tượng dùng lại giữa scene. Ghép URL, đính kèm token, xử lý 401, làm mới phiên và cache GET theo đường dẫn.

- Trường riêng có SerializeField — `baseUrl`
- Phương thức — `NormalizeServer`, `ServerUrl`, `SelectServer`, `Awake`, `Ensure`, `Prefetch`, `Download`, `InvalidateReads`, `Request`, `Send`, `Renew`, `Login`, `Register`, `SaveTokens`, `LogoutFromServer`, `Logout`, `TryGetCachedResponse`, `ClearCachedAccountData`, `CacheResponse`, `GetCacheKey`

### PetDetails

[PetDetails.cs](../Assets/Scripts/Data/PetDetails.cs) · `ApiSceneController`

Hiện thuộc tính, chuyển chiêu và so sánh chỉ số trước và sau khi nâng.

- Phương thức — `PetDamage`, `SkillPower`, `Timing`, `RenderPetDetails`, `DrawAttributes`, `Row`, `DrawSkills`, `PreviewSkill`

### PetSpriteCatalog

[PetSpriteCatalog.cs](../Assets/Scripts/Data/PetSpriteCatalog.cs) · `PetSpriteCatalog`

Bảng liên kết mã thú với sprite. Kiểm tra asset MonsterWarsPetSpriteCatalog khi ảnh thú cơ bản bị thiếu.

- Phương thức — `Get`

### ProgressionPanel

[ProgressionPanel.cs](../Assets/Scripts/Data/ProgressionPanel.cs) · `ApiSceneController`

Lựa chọn độ khó, skin, danh hiệu, hào quang và xác nhận cường hóa.

- Phương thức — `DifficultyPage`, `Customize`, `Choices`, `SaveLook`, `EnhancePreview`, `Enhance`

### Shop

[Shop.cs](../Assets/Scripts/Data/Shop.cs) · `ApiSceneController`

Phần của ApiSceneController dựng lưới hàng, chọn số lượng, xem tổng tiền, gửi đơn và cập nhật ví. Giá thực do API trả về.

- Phương thức — `OpenShop`, `ShopPage`, `Buy`

## Assets/Scripts/Environment

### BiomeBackdrop

[BiomeBackdrop.cs](../Assets/Scripts/Environment/BiomeBackdrop.cs) · `BiomeBackdrop`

Điều khiển phông nền của biome. Đối chiếu tham chiếu camera và renderer trong prefab bản đồ.

- Phương thức — `LateUpdate`, `FitToCamera`
- Tham chiếu trực tiếp — [DesertMap_Designed](../Assets/Prefabs/Environment/DesertMap_Designed.prefab), [SnowMap_Designed](../Assets/Prefabs/Environment/SnowMap_Designed.prefab)

### CameraFollow2D

[CameraFollow2D.cs](../Assets/Scripts/Environment/CameraFollow2D.cs) · `CameraFollow2D`

Camera bám mục tiêu 2D. Kiểm tra script thực sự gắn trên Main Camera trước khi thay đổi giới hạn.

- Trường riêng có SerializeField — `target`, `bounds`, `smooth`, `yOffset`
- Phương thức — `Awake`, `LateUpdate`
- Tham chiếu trực tiếp — [0 (1)](../Assets/_Recovery/0%20%281%29.unity), [0 (2)](../Assets/_Recovery/0%20%282%29.unity)

### ForestAmbient

[ForestAmbient.cs](../Assets/Scripts/Environment/ForestAmbient.cs) · `ForestAmbient`

Tạo chuyển động môi trường rừng. Kiểm tra khi cảnh nền thay đổi theo thời gian.

- Phương thức — `Awake`, `Update`
- Tham chiếu trực tiếp — [Sand_Wisp](../Assets/Prefabs/Environment/Desert/Sand_Wisp.prefab), [Sparkle_BlueA](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_BlueA.prefab), [Sparkle_BlueB](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_BlueB.prefab), [Sparkle_BlueSmall](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_BlueSmall.prefab), [Sparkle_BlueTiny](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_BlueTiny.prefab), [Sparkle_CyanA](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_CyanA.prefab), [Sparkle_CyanB](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_CyanB.prefab), [Sparkle_CyanSmall](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_CyanSmall.prefab), [Sparkle_CyanTiny](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_CyanTiny.prefab), [Sparkle_PinkA](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_PinkA.prefab), [Sparkle_PinkB](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_PinkB.prefab), [Sparkle_PinkC](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_PinkC.prefab), [Sparkle_PinkSmall](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_PinkSmall.prefab), [Sparkle_Purple](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_Purple.prefab), [Sparkle_TinyCyan](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_TinyCyan.prefab), [Water_Ripple](../Assets/Prefabs/Environment/Forest/Effects/Water_Ripple.prefab), [Water_Splash](../Assets/Prefabs/Environment/Forest/Effects/Water_Splash.prefab), [Snow_Sparkles](../Assets/Prefabs/Environment/Snow/Snow_Sparkles.prefab), [GameLogicTest](../Assets/Scenes/GameLogicTest.unity)

### ForestCameraFollow

[ForestCameraFollow.cs](../Assets/Scripts/Environment/ForestCameraFollow.cs) · `ForestCameraFollow`

Giới hạn camera theo biên bản đồ. BattleRoute còn dùng mapMax.x để đặt đích cuối.

- Phương thức — `Awake`, `SnapToTarget`, `LateUpdate`, `ClampToMap`
- Tham chiếu trực tiếp — [GameLogicTest](../Assets/Scenes/GameLogicTest.unity), [GamePlayMap1](../Assets/Scenes/GamePlayMap1.unity), [GamePlayMap2](../Assets/Scenes/GamePlayMap2.unity), [GamePlayMap3](../Assets/Scenes/GamePlayMap3.unity)

## Assets/Scripts/Gameplay

### ArenaConnection

[ArenaConnection.cs](../Assets/Scripts/Gameplay/ArenaConnection.cs)

Kết nối WebSocket có xác thực, gửi thao tác, đọc trạng thái mới nhất và đo độ trễ.

- Phương thức — `Take`, `ArenaConnection`, `Receive`, `Send`, `Dispose`

### BattleBag

[BattleBag.cs](../Assets/Scripts/Gameplay/BattleBag.cs) · `BattleHud`

Phần BattleHud tải túi, chọn loại và số lượng, trừ vật phẩm qua zones/consume. PvE dừng thời gian khi mở, PvP vẫn chạy.

- Phương thức — `Tag`, `Track`, `ZoneResult`, `BuildBag`, `ToggleBag`, `LoadBag`, `SelectSupply`, `Change`, `Consume`

### BattleCatalog

[BattleCatalog.cs](../Assets/Scripts/Gameplay/BattleCatalog.cs) · `BattleCatalog`

ScriptableObject cung cấp bộ sprite, icon, âm thanh, hiệu ứng và prefab địch. Mã của kit phải khớp API.

- Phương thức — `Icon`, `Get`, `Frame`

### BattleHud

[BattleHud.cs](../Assets/Scripts/Gameplay/BattleHud.cs) · `BattleHud`

Tạo HUD bằng code, liên kết thanh HP/MP, phím kỹ năng, trạng thái boss và bảng tạm dừng. Tìm Battle HUD khi đang Play.

- Phương thức — `OnDestroy`, `Box`, `Paint`, `Label`, `ButtonAt`, `Bar`, `Refresh`, `AttachBars`, `Build`, `Bind`, `Boss`, `Shake`, `LateUpdate`, `Status`, `Open`, `Pause`, `Error`

### BattleRoute

[BattleRoute.cs](../Assets/Scripts/Gameplay/BattleRoute.cs) · `BattleSession`

Xác định mặt đất, vùng di chuyển, bẫy, mốc chặn và điểm spawn. Khi kẹt ở một tọa độ, kiểm tra Left và Right trước.

- Phương thức — `PrepareRoute`, `ConstrainPlayer`, `Approach`, `ClearZone`, `SpawnPoint`, `Mark`, `Fall`, `Fade`, `Impact`

### BattleSession

[BattleSession.cs](../Assets/Scripts/Gameplay/BattleSession.cs) · `BattleSession`

Điều phối vòng đời PvE và chế độ đặc biệt. Nhận dữ liệu trận, chuẩn bị thú, phát chiêu, chạy đợt quái và gửi kết quả.

- Phương thức — `Full`, `Awake`, `Start`, `LateUpdate`, `Remaining`, `Cast`, `ApplySkillHit`, `Release`, `BuildFrames`, `MakeFrames`, `OnDestroy`, `Waves`, `End`, `Finish`, `Restart`, `Hub`, `Update`

### BattleSkin

[BattleSkin.cs](../Assets/Scripts/Gameplay/BattleSkin.cs) · `BattleHud`

Phần BattleHud tạo viền, thông báo, hộp hồi sinh và kết quả. Arrange đặt lại vị trí và callback của nút.

- Phương thức — `OutlineArt`, `Panel`, `Gem`, `Notify`, `Arrange`, `Revive`, `Result`

### BattleSpellArt

[BattleSpellArt.cs](../Assets/Scripts/Gameplay/BattleSpellArt.cs) · `BattleSession`

Phần BattleSession tạo texture phép và hào quang theo biome, dọn tài nguyên khi hủy trận.

- Phương thức — `CreateSpell`, `Orb`, `Erupt`, `Rise`, `ReleaseArt`

### BattleSupplies

[BattleSupplies.cs](../Assets/Scripts/Gameplay/BattleSupplies.cs) · `BattleSession`

Phần BattleSession quản lý rương dọc đường, trái dùng nhanh, combo, âm thanh, checkpoint và hồi sinh.

- Phương thức — `CountKill`, `Clip`, `Theme`, `Cue`, `PauseMusic`, `Chest`, `Collect`, `UseFruit`, `Knockout`, `Revive`, `NextMap`

### BattleZones

[BattleZones.cs](../Assets/Scripts/Gameplay/BattleZones.cs) · `BattleSession`

Phần BattleSession xử lý rương có quái canh và PvP. Duel gửi lệnh, ShowRound dựng trạng thái trả về, DuelFx hiển thị chiêu.

- Phương thức — `ItemName`, `Backdrop`, `Vaults`, `VaultResult`, `ShowBoss`, `CloseArena`, `SendLeave`, `Duel`, `SeparateTag`, `ShowRound`, `Vector3`, `FallPrize`, `DuelFx`

### CrystalField

[CrystalField.cs](../Assets/Scripts/Gameplay/CrystalField.cs) · `CrystalField`

Ghi tên chế độ rồi chuyển sang GamePlayMap1. TakeMode lấy tên đúng một lần để tránh áp dụng sang trận thường.

- Phương thức — `Start`, `TakeMode`
- Tham chiếu trực tiếp — [CrystalArena](../Assets/Scenes/CrystalArena.unity), [CrystalMine](../Assets/Scenes/CrystalMine.unity)

### DamagePopup

[DamagePopup.cs](../Assets/Scripts/Gameplay/DamagePopup.cs) · `DamagePopup`

Hiện số sát thương, hồi máu và chữ nổi tại tọa độ thế giới. Số hiển thị xuất phát từ lời gọi Spawn.

- Phương thức — `Spawn`, `Init`, `Update`

### DragonCast

[DragonCast.cs](../Assets/Scripts/Gameplay/DragonCast.cs) · `BattleSession`

Đồng bộ khung hình, hướng đòn, âm thanh và thời điểm gây sát thương cho bốn chiêu Rồng.

- Phương thức — `DragonPose`, `MeteorFrame`, `FireCore`, `ClearDragonArt`, `DragonEffect`

### EnemyAI

[EnemyAI.cs](../Assets/Scripts/Gameplay/EnemyAI.cs) · `EnemyAI`

Khởi tạo địch từ Spawn, nhận Strike, xử lý choáng, chậm và sát thương theo thời gian. Địch chết được ẩn để tái sử dụng.

- Trường riêng có SerializeField — `patrolSpeed`, `chaseSpeed`, `patrolDistance`, `detectRange`, `loseRange`, `attackRange`, `attackDamage`, `attackCooldown`, `attackTrigger`
- Phương thức — `Setup`, `Strike`, `Burn`, `ResetStatics`, `OnEnable`, `OnDisable`, `Awake`, `Start`, `FixedUpdate`, `DoPatrol`, `DoChase`, `DoAttack`, `Move`, `OnDrawGizmosSelected`
- Tham chiếu trực tiếp — [Enemy_Slime](../Assets/Prefabs/Enemies/Enemy_Slime.prefab)

### EnemyPatterns

[EnemyPatterns.cs](../Assets/Scripts/Gameplay/EnemyPatterns.cs) · `EnemyAI`

Phần EnemyAI chọn đòn theo loài, báo vùng nguy hiểm, tấn công rồi nghỉ. Kiểm tra Pattern và TickPattern khi sửa boss.

- Phương thức — `BeginPattern`, `ClearWarning`, `Limit`, `Pattern`, `TickPattern`, `Execute`, `SecondBite`, `Pool`, `Projectile`, `Phantom`

### EnemySpawner

[EnemySpawner.cs](../Assets/Scripts/Gameplay/EnemySpawner.cs) · `EnemySpawner`

Bộ sinh địch độc lập. BattleSession.Awake vô hiệu hóa bộ này để tránh sinh trùng với Waves.

- Trường riêng có SerializeField — `enemyPrefab`, `totalToSpawn`, `maxAlive`, `interval`, `startDelay`, `areaWidth`, `rayHeight`, `groundMask`, `spawnLift`, `spawnPoints`
- Phương thức — `Start`, `Run`, `SpawnOne`, `OnDrawGizmosSelected`
- Tham chiếu trực tiếp — [GameLogicTest](../Assets/Scenes/GameLogicTest.unity), [GamePlayMap1](../Assets/Scenes/GamePlayMap1.unity)

### GameManager

[GameManager.cs](../Assets/Scripts/Gameplay/GameManager.cs) · `GameManager`

Luồng quản lý thắng thua cũ. Trong trận dùng BattleSession, component này bị vô hiệu hóa khi khởi tạo.

- Trường riêng có SerializeField — `player`, `spawner`, `gameOverPanel`, `winPanel`
- Phương thức — `Start`, `OnDisable`, `Update`, `GameOver`, `Win`, `Restart`, `ReturnToHub`
- Tham chiếu trực tiếp — [GameLogicTest](../Assets/Scenes/GameLogicTest.unity), [GamePlayMap1](../Assets/Scenes/GamePlayMap1.unity)

### GameplayDoctor

[GameplayDoctor.cs](../Assets/Scripts/Gameplay/GameplayDoctor.cs) · `GameplayDoctor`

Tiện ích chẩn đoán trong debug build. Kiểm tra tag Player, collider và ghi trạng thái ra Console.

- Phương thức — `Start`, `Check`, `SkillManagerUsesMana`, `Report`
- Tham chiếu trực tiếp — [GameLogicTest](../Assets/Scenes/GameLogicTest.unity)

### Health

[Health.cs](../Assets/Scripts/Gameplay/Health.cs) · `Health`

Giữ HP hiện tại và tối đa. TakeDamage phát sự kiện sát thương và chết, Heal cộng máu, Sync nhận HP từ PvP.

- Trường riêng có SerializeField — `maxHealth`, `showPopup`, `popupColor`, `popupOffset`
- Phương thức — `Awake`, `ResetForBattle`, `Start`, `Sync`, `TakeDamage`, `Heal`
- Tham chiếu trực tiếp — [Enemy_Slime](../Assets/Prefabs/Enemies/Enemy_Slime.prefab), [GameLogicTest](../Assets/Scenes/GameLogicTest.unity), [GamePlayMap1](../Assets/Scenes/GamePlayMap1.unity)

### Mana

[Mana.cs](../Assets/Scripts/Gameplay/Mana.cs) · `Mana`

Quản lý MP, hồi theo thời gian và TrySpend. Trong PvP giá trị hiển thị lấy từ máy chủ.

- Trường riêng có SerializeField — `maxMana`, `regenPerSecond`
- Phương thức — `Awake`, `ResetForBattle`, `Start`, `Update`, `TrySpend`, `Restore`, `Notify`
- Tham chiếu trực tiếp — [GameLogicTest](../Assets/Scenes/GameLogicTest.unity), [GamePlayMap1](../Assets/Scenes/GamePlayMap1.unity)

### PetForms

[PetForms.cs](../Assets/Scripts/Gameplay/PetForms.cs)

Chọn sprite và mô tả nội tại theo mã thú và bậc tiến hóa. Đối chiếu PetForms.png khi thay hình.

- Phương thức — `Tint`, `Element`, `Get`, `Passive`

### UIBar

[UIBar.cs](../Assets/Scripts/Gameplay/UIBar.cs) · `UIBar`

Hiển thị chỉ số trên thanh UI. HUD tạo từ BattleHud có đường cập nhật riêng trong Refresh.

- Trường riêng có SerializeField — `source`, `target`, `fill`, `label`, `smooth`
- Phương thức — `Start`, `Set`, `Update`, `OnDestroy`
- Tham chiếu trực tiếp — [GameLogicTest](../Assets/Scenes/GameLogicTest.unity), [GamePlayMap1](../Assets/Scenes/GamePlayMap1.unity)

### WorldBar

[WorldBar.cs](../Assets/Scripts/Gameplay/WorldBar.cs) · `WorldBar`

Tạo thanh máu trong thế giới phía trên nhân vật, bù tỉ lệ cha. Kiểm tra sorting và độ lệch khi thanh bị che.

- Trường riêng có SerializeField — `health`, `mana`, `width`, `height`, `gap`, `hideWhenFull`, `healthColor`, `manaColor`, `backColor`
- Phương thức — `Pixel`, `Awake`, `Start`, `MakeBar`, `NewSr`, `OnHealth`, `OnMana`, `OnDestroy`
- Tham chiếu trực tiếp — [Enemy_Slime](../Assets/Prefabs/Enemies/Enemy_Slime.prefab)

## Assets/Scripts

### PauseMenu

[PauseMenu.cs](../Assets/Scripts/PauseMenu.cs) · `PauseMenu`

Điều khiển menu tạm dừng riêng. Kiểm tra BattleHud.Pause khi sửa giao diện chiến đấu chính.

- Trường riêng có SerializeField — `panel`
- Phương thức — `Pause`, `Resume`, `QuitToHub`

### PlayerController2D

[PlayerController2D.cs](../Assets/Scripts/PlayerController2D.cs) · `PlayerController2D`

Nhận WASD, mũi tên, Space. FixedUpdate đặt vận tốc, Sweep quét bậc Ground_ và chặn cả khi Dash.

- Trường riêng có SerializeField — `speed`, `verticalSpeed`, `acceleration`, `sprite`, `anim`
- Phương thức — `Freeze`, `Configure`, `Grounded`, `Dash`, `Awake`, `Update`, `Sweep`, `FixedUpdate`
- Tham chiếu trực tiếp — [GameLogicTest](../Assets/Scenes/GameLogicTest.unity), [GamePlayMap1](../Assets/Scenes/GamePlayMap1.unity), [GamePlayMap2](../Assets/Scenes/GamePlayMap2.unity), [GamePlayMap3](../Assets/Scenes/GamePlayMap3.unity), [0 (1)](../Assets/_Recovery/0%20%281%29.unity), [0 (2)](../Assets/_Recovery/0%20%282%29.unity)

## Assets/Scripts/Player

### ForestPlayerController

[ForestPlayerController.cs](../Assets/Scripts/Player/ForestPlayerController.cs) · `ForestPlayerController`

Điều khiển nhân vật thử nghiệm trong rừng. Phân biệt với PlayerController2D trên Player của trận chính.

- Phương thức — `Awake`, `Start`, `Update`, `FixedUpdate`, `Respawn`, `OnDisable`, `OnApplicationFocus`
- Tham chiếu trực tiếp — [Wolf_TestPlayer](../Assets/Prefabs/Players/Wolf_TestPlayer.prefab)

## Assets/Scripts/UI

### LoadSceneButton

[LoadSceneButton.cs](../Assets/Scripts/UI/LoadSceneButton.cs) · `LoadSceneButton`

Chuyển scene qua nút. Kiểm tra tên đích trong Inspector và danh sách scene build.

- Trường riêng có SerializeField — `sceneName`, `loadingScene`
- Phương thức — `Awake`
- Tham chiếu trực tiếp — [MainMenu](../Assets/Scenes/MainMenu.unity)

### LoadingScreen

[LoadingScreen.cs](../Assets/Scripts/UI/LoadingScreen.cs) · `LoadingScreen`

Điểm vào xác thực, biểu mẫu đăng nhập hoặc đăng ký, tiến độ tải và chuyển đến đích do SceneLoader lưu.

- Trường riêng có SerializeField — `fill`, `loadingText`, `tipText`, `minDuration`, `fillSpeed`, `fallbackScene`, `apiBaseUrl`, `requestTimeoutSeconds`, `tips`, `authPanel`, `usernameInput`, `messageText`, `submitButton`
- Phương thức — `Start`, `ShowAuthPanel`, `ConfigureAuthPanel`, `BuildServerPicker`, `ReadServer`, `CheckServer`, `ToggleMode`, `ApplyMode`, `SubmitAuth`, `ReadError`, `ShowMessage`, `ShowFatal`, `SetVisible`, `BuildStarterChoices`, `SelectStarter`, `SetAnchors`
- Tham chiếu trực tiếp — [LoadingMap1Scene](../Assets/Scenes/LoadingMap1Scene.unity), [LoadingMap2Scene](../Assets/Scenes/LoadingMap2Scene.unity), [LoadingMap3Scene](../Assets/Scenes/LoadingMap3Scene.unity), [LoadingScene](../Assets/Scenes/LoadingScene.unity)

### MainMenuMapSelector

[MainMenuMapSelector.cs](../Assets/Scripts/UI/MainMenuMapSelector.cs) · `MainMenuMapSelector`

Đọc danh sách bản đồ, khôi phục lựa chọn, nhận click và chọn scene tải. Kiểm tra mã GamePlayMap và trạng thái mở khóa.

- Phương thức — `Install`, `OnEnable`, `OnDisable`, `Start`, `OnSceneLoaded`, `BindMapInfoGroup`, `LoadMaps`, `ApplyMaps`, `BindMapButtons`, `SelectMap`, `RestoreServerSelection`, `SaveSelectedMap`, `RefreshDifficulty`, `RenderSelectedMap`, `BuildMapInfo`, `ShowMapStatus`, `SetExploreEnabled`, `ExploreSelectedMap`, `FindMapIndexForScene`, `FindMapIndexForId`, `SceneIndex`, `FindDescendant`, `FindButton`, `FindText`

### MainMenuSettingsPanel

[MainMenuSettingsPanel.cs](../Assets/Scripts/UI/MainMenuSettingsPanel.cs) · `MainMenuSettingsPanel`

Khởi tạo bảng cài đặt menu lúc chạy. Quản lý âm thanh, thông tin người chơi và thao tác tài khoản.

- Phương thức — `Install`, `OnEnable`, `OnDisable`, `Start`, `Toggle`, `OnSceneLoaded`, `EnsurePanel`, `SetOpen`, `ToggleAudio`, `UpdateAudioLabel`, `BeginLogout`, `LogoutAndReturnToLogin`, `CreateText`

### SceneLoader

[SceneLoader.cs](../Assets/Scripts/UI/SceneLoader.cs)

Giữ TargetScene trong lúc chuyển qua scene loading. ConsumeTargetScene lấy rồi xóa đích, dùng fallback nếu trống.

- Phương thức — `ConsumeTargetScene`, `Load`

### ScreenButton

[ScreenButton.cs](../Assets/Scripts/UI/ScreenButton.cs) · `ScreenButton`

Ánh xạ ScreenId của Button sang scene. Kiểm tra target khi nút điều hướng sai.

- Trường riêng có SerializeField — `target`
- Phương thức — `SceneOf`, `Awake`, `Go`
- Tham chiếu trực tiếp — [AchievementScene](../Assets/Scenes/AchievementScene.unity), [InventoryScene](../Assets/Scenes/InventoryScene.unity), [MainMenu](../Assets/Scenes/MainMenu.unity), [PlayerScene](../Assets/Scenes/PlayerScene.unity), [ProfileScene](../Assets/Scenes/ProfileScene.unity), [QuestScene](../Assets/Scenes/QuestScene.unity)

### UIScreen

[UIScreen.cs](../Assets/Scripts/UI/UIScreen.cs) · `UIScreen`

Đại diện một màn hình UI để trình quản lý điều khiển hiện và ẩn.

- Phương thức — `Show`, `Hide`
- Tham chiếu trực tiếp — [MainMenu](../Assets/Scenes/MainMenu.unity)

### UIScreenManager

[UIScreenManager.cs](../Assets/Scripts/UI/UIScreenManager.cs) · `UIScreenManager`

Quản lý màn hình ban đầu và chuyển UI. ApiSceneController đợi một khung hình trước khi nối dữ liệu vào các node.

- Trường riêng có SerializeField — `screens`, `startScreen`
- Phương thức — `Awake`, `Start`, `Show`
- Tham chiếu trực tiếp — [MainMenu](../Assets/Scenes/MainMenu.unity)
