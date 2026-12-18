# Người 1 · Từ đăng ký đến chiến thắng ba map PvE

[Phân công chung](phan-cong-hoc.md) · [Tài liệu người 2](nguoi-2.md) · [Vấn đáp](#luyện-vấn-đáp) · [Demo](#kịch-bản-demo-10-phút) · [Tra cứu từng hàm](#tra-cứu-mã-nguồn)

**Câu mở đầu khi bảo vệ**

> Em phụ trách giải thích quá trình từ lúc người chơi chọn thú đến lúc kết thúc một trận cày cấp. Em sẽ dùng một đòn Cào của Rồng để chỉ ra phần nào Unity xử lý tại máy, sau đó mở API để giải thích vì sao số quái đã hạ được chuyển thành EXP và tiến độ cho đúng tài khoản.

Học theo bốn buổi dưới đây. Mỗi buổi hãy tự vẽ lại đường đi của dữ liệu, sau đó mở các hàm in đậm trong phần tra cứu. Tập nói cả trường hợp thành công và một trường hợp bị từ chối.

## Buổi 1 · Từ nút đăng ký đến bản đồ

1. Bắt đầu tại [LoadingScene](scenes/LoadingScene.md). **LoadingScreen.Start** quyết định dùng phiên cũ hay hiện form. Khi đăng ký, **BuildStarterChoices** dựng lựa chọn có hình và **SelectStarter** ghi nhận thú được chọn. **SubmitAuth** chuyển dữ liệu sang MonsterWarsApiClient.
2. Theo đường `POST /api/auth/register` tới **createPlayer**. Mở [schema.prisma](../monster-wars-api/prisma/schema.prisma) để phân biệt User quản lý tài khoản, PlayerProfile lưu hồ sơ, Pet chứa mẫu loài và UserPet chứa cá thể người chơi nuôi. Hai tài khoản chọn Rồng dùng cùng mẫu Pet nhưng mỗi người có EXP riêng. UserPetSkill gắn tiến độ chiêu với cá thể. UserMapProgress giữ tiến trình từng bản đồ.
3. **issueTokens** cấp cặp token. Access token đi cùng yêu cầu cần đăng nhập. Khi hết hạn, client thử **Renew** để đổi phiên. Đăng xuất thu hồi refresh token và dọn dữ liệu máy. Khi demo chỉ mở tên trường, tránh hiện token thật.
4. Đến [MainMenu](scenes/MainMenu.md), **ApiSceneController.OnScene** đánh dấu cần liên kết UI. **LateUpdate** chạy sau khi màn hình khởi tạo. **Fetch** có thể vẽ dữ liệu đã lưu trước, sau đó cập nhật theo phản hồi. Khi chưa có dữ liệu, lớp che giúp người dùng tránh nhìn thấy thông tin mẫu. Mã phiên scene giúp loại phản hồi của màn đã đóng.
5. **MainMenuMapSelector.LoadMaps** đọc `GET /api/maps`. **RestoreServerSelection** tìm map đã chọn theo ID. **SelectMap** đổi giao diện và **SaveSelectedMap** gửi lựa chọn qua `PATCH /api/me`. **ExploreSelectedMap** đi qua màn tải. **SceneLoader.ConsumeTargetScene** đọc rồi xóa tên đích để lần tải sau không đi nhầm.

**Thực hành.** Với tài khoản mới, kiểm tra chỉ thú sở hữu mới được chọn. Nếu có một dòng Bạch Hổ Băng bị khóa, đối chiếu RenderPetList với danh sách trả về từ /api/pets. Một ô giới thiệu điều kiện mở khóa chưa chứng minh tài khoản có UserPet tương ứng.

## Buổi 2 · Một vòng lặp cho ba map

| Màn chơi | Ba loài đặc trưng trong combat.js | Điểm cần chỉ khi demo |
| --- | --- | --- |
| [Rừng nguyên sinh](scenes/GamePlayMap1.md) | Nấm tinh, Cóc độc, Cổ thụ | Chỉ ra mốc đầu và rào giới hạn |
| [Sa mạc tử địa](scenes/GamePlayMap2.md) | Bọ cạp, Hổ mang, Hoàng đế cát | Đối chiếu dữ liệu loài với map rừng |
| [Băng nguyên](scenes/GamePlayMap3.md) | Thú băng, Hồn tuyết, Khổng lồ băng | Chỉ nhánh mở FrostCub sau chiến thắng |

1. **SkillManager.Awake** chuẩn bị BattleSession. Các file khai báo `partial class BattleSession` hợp thành một lớp C#. Mở Player khi Play để xem component thật. EnemySpawner cũ bị tắt để tránh sinh hai lần.
2. **BattleSession.Start** gửi yêu cầu mở lượt `POST /api/sessions/start`. Server xác minh thú, map và độ khó. GameSession giữ định danh phiên. **fighter** tính chỉ số thú. **enemyStats** áp hệ số độ khó. Ba mức Thường, Khó, Ác mộng lần lượt có hệ số HP quái 1 / 1,5 / 2,2, đòn đánh 1 / 1,3 / 1,7 và thưởng 1 / 1,5 / 2,25.
3. **Waves** điều phối các khu. **Approach** đưa người chơi tới mốc x bằng 8, nửa đường và cuối đường. **Full** xét số địch đang hoạt động, trong khi tổng cần sinh thuộc cấu hình đợt. Ví dụ tổng 6 và giới hạn 2 nghĩa là có thể hạ đủ 6 qua nhiều lần bổ sung. **ClearZone** dỡ rào để đi tiếp.
4. **EnemyAI.Setup** nhận cấu hình. Trong **FixedUpdate**, lần theo **TickPattern → Pattern → Execute** ở EnemyPatterns. Quan sát cảnh báo trước khi quái tung chiêu. Limit giữ tọa độ trong vùng. Projectile, Pool và SecondBite thể hiện ba cách triển khai khác nhau gồm đạn, vùng độc và nhịp cắn tiếp.
5. Khi HP về 0, sự kiện chết giúp BattleSession cập nhật **CountKill** theo mã loài. Khi dọn đủ đợt hoặc thua, **End** chuyển sang **Finish**. Phân biệt chấm dứt điều khiển trên máy với xác nhận phần thưởng ở API.

## Buổi 3 · Tự tính một lần đánh

| Phím | Slot | Rồng | MP | Hồi chiêu | Bắt đầu ra đòn |
| --- | --- | --- | ---: | ---: | ---: |
| H | 0 | Cào | 0 | 0,48 giây | 0,16 giây |
| J | 1 | Phun lửa | 15 | 2 giây | 0,16 giây |
| K | 2 | Hỏa cầu | 22 | 3 giây | 0,22 giây |
| L | 3 | Thét | 30 | 6 giây | 0,18 giây |

- **BattleHud.Bind → SkillManager.Update → BattleSession.Cast**. Nút trên HUD và bàn phím quy về slot. Cast kiểm tra Ready, Ended, trạng thái tạm dừng, khoảng cách giữa hai lần ra chiêu và hồi chiêu. Nếu MP dưới 22 thì K không phóng cầu lửa. Kiểm tra Remaining để phân biệt thiếu MP với đang hồi.
- **DragonEffect → ApplySkillHit → EnemyAI.Strike → Health.TakeDamage**. Pha lấy đà quyết định lúc hiệu ứng bắt đầu. Phun lửa bám Rồng trong 0,9 giây. Tập mục tiêu đã trúng ngăn một chiêu tính lại sát thương trực tiếp mỗi frame. Burn là hiệu ứng riêng có ba nhịp.
- **Ví dụ hợp lệ.** Rồng cấp 3, Cào cấp 2, bậc 1. Giá trị gốc 32 nhân hệ số loài 1,22 rồi làm tròn thành 39. Hệ số tăng là `1 + 0,04 × (3−1) + 0,12 × (2−1) + 0,15 × (1−1) = 1,20`. Đánh trung tính không chí mạng được 47. Đánh thuận hệ được `round(39 × 1,20 × 1,25) = 59`. Chí mạng nhân 1,6 trước khi làm tròn cuối. Vòng thuận là Hỏa → Mộc → Phong → Băng → Hỏa. Chiều ngược nhân 0,85.
- **PlayerController2D.Update → FixedUpdate**. Đọc lệnh theo khung hình rồi áp chuyển động theo bước vật lý. Configure nhận khả năng bay của Rồng. Với Sói, kiểm tra Grounded và trọng lực khi rời nền. Sweep xét quãng đường đến vật cản. Khi thử lỗi đi xuyên bậc, xem cả collider của bậc và bộ điều khiển gắn trên Player.

## Buổi 4 · Từ kết quả tới nâng cấp

1. Tại `POST /api/sessions/:id/finish`, kiểm tra người sở hữu, phiên còn chơi, số lượng quái và điều kiện dọn sạch nếu bật requireFullClear. Lệnh updateMany có điều kiện đóng phiên giúp chỉ một lượt xử lý đủ điều kiện ghi thưởng. Các cập nhật trong transaction cùng thành công hoặc được hoàn tác.
2. **addPetExp** dùng **expToNext**. Từ cấp 1 cần 100 EXP, cấp 2 cần 150. Nhận 270 EXP từ cấp 1, EXP ban đầu bằng 0, sẽ lên cấp 3 và dư 20. Thắng map 1 và 2 mở thêm thú khởi đầu theo thứ tự dữ liệu khi còn thiếu. Thắng map 3 xét cấp FrostCub.
3. **PreviewSkill → UpgradeSkill → POST /api/pets/:id/skills/:skillId/upgrade**. Trần là số nhỏ hơn giữa cấp thú và 10. Nâng từ 2 lên 3 cần thú ít nhất cấp 3, 200 vàng và 2 đá cường hóa. Kiểm tra CurrencyLedger cho vàng và UserItem cho đá. Tiến hóa đi qua endpoint evolve với điều kiện, giá và vật liệu riêng.
4. **trackQuest** cộng tiến độ theo sự kiện và kỳ. **syncAchievements** đối chiếu mốc tích lũy. Khi bấm nhận, server kiểm tra điều kiện và trạng thái nhận. Phân biệt đủ tiến độ với đã nhận quà.

## Luyện vấn đáp

**1. Vì sao phải lưu UserPet thay vì thêm level vào Pet?**  
Một loài được dùng chung. Nếu ghi cấp lên mẫu loài, hai người dùng cùng loài sẽ dùng chung tiến độ. UserPet cho phép ràng buộc quyền sở hữu, cấp, EXP và bậc theo cá thể.

**2. Tại sao mở menu nhanh vẫn có thể thấy số cũ?**  
Client dùng lại GET còn mới trong thời gian ngắn và có thể hiển thị cache khi chờ mạng. Đối chiếu Fetch, InvalidateReads và phản hồi /me sau thao tác ghi. Lớp che chỉ xử lý khi chưa có dữ liệu.

**3. Vì sao chỉ khóa nút trên giao diện chưa đủ bảo vệ map?**  
Client có thể gửi yêu cầu độc lập. Route start phải xác minh tiến trình của chính người đang đăng nhập trước khi tạo phiên.

**4. Nếu thêm map 4 thì sửa đâu?**  
Thêm scene vào cấu hình build và bộ chọn map, khai báo GameMap, MapMonster và luật mở khóa, bổ sung texture vùng và kiểm tra MakeFrames. Rà các đoạn ánh xạ theo chỉ số đang giả định có ba vùng.

**5. Coroutine có phải luồng chạy riêng không?**  
Coroutine Unity tạm nhường ở yield và chạy tiếp trong vòng lặp của Unity. Đoạn tính toán nặng trước yield vẫn có thể làm chậm frame. Approach dùng cơ chế này để chờ người chơi di chuyển.

**6. Vì sao Sói không bay được dù cùng prefab điều khiển?**  
Cấu hình theo thú quyết định quyền bay. Với thú đi bộ, lệnh nhảy phụ thuộc tiếp đất. Có thể kiểm chứng bằng cách giữ hướng lên sau khi Sói đã rời nền.

**7. Sửa phím K có cần mở cả ba scene?**  
Kiểm tra BattleHud.Bind, ánh xạ slot và nhãn hiển thị dùng chung. Nếu K phát đúng chiêu nhưng sai hình, tra DragonCast và thứ tự sprite thay vì đổi ID kỹ năng.

**8. Vì sao Cây có thể mạnh khi sát thương thấp?**  
Cây có hệ số máu 1,4, sát thương 0,68 và hồi thụ động. Rồng thiên về sát thương với hệ số 1,22. Sói có thêm tốc độ và chí mạng cơ bản 28%. Đánh giá cả thời gian sống và khả năng tiếp cận mục tiêu.

**9. Máu quái giảm sau khi hiệu ứng đã tắt có phải lỗi không?**  
Theo dõi EnemyAI.Burn. Sát thương theo thời gian tiếp tục sau đòn ban đầu. Nếu cùng một khung hình mất nhiều lần máu trực tiếp thì kiểm tra tập mục tiêu đã trúng.

**10. Hai yêu cầu kết thúc cùng lúc có nhận quà hai lần không?**  
Điểm cần mở là điều kiện trạng thái trong updateMany và cách kiểm tra số bản ghi cập nhật. Khi phiên đã được đóng, lần sau không còn đủ điều kiện cộng thưởng. Nút bị vô hiệu hóa chỉ giúp giảm bấm lặp.

**11. Server có chứng minh được từng đòn PvE hợp lệ không?**  
Chưa. Unity mô phỏng giao tranh và gửi tổng số hạ. Server kiểm tra giới hạn và trạng thái phiên. Muốn xác minh sâu hơn cần mô phỏng trên server hoặc đối chiếu nhật ký thao tác.

**12. Cấp thú 2, chiêu 2, đủ tiền thì nâng được không?**  
Chưa. Cấp tiếp theo là 3, vượt trần hiện tại. Hãy lên cấp thú trước. Khi đủ cấp vẫn cần đúng loại đá và vàng.

**13. Nếu đã trừ vàng mà thiếu đá thì sao?**  
Các bước cùng dùng transaction và truyền cùng tx. Khi removeItem báo lỗi làm transaction thất bại, thay đổi vàng cũng được hoàn tác. Kiểm chứng bằng số dư và lịch sử giao dịch.

**14. Phần nào bàn giao cho người 2?**  
Ngay tại BattleSession.Start, chế độ hang gọi Vaults và đấu trường gọi Duel. Cùng phím J nhưng trong PvP lệnh chuyển sang pendingCast để máy chủ xử lý.

## Kịch bản demo 10 phút

- **Phút 0 đến 2** — Mở menu bằng tài khoản thử, chỉ ID thú đang chọn và một mốc mở khóa.
- **Phút 2 đến 5** — Chọn map, xem một dấu báo đòn, nhấn H và K, chỉ số MP trước và sau.
- **Phút 5 đến 8** — Chỉ bộ đếm quái, mở route finish và giải thích ví dụ 270 EXP. Chuẩn bị tài khoản đã mở map 3 để tránh chờ cày cấp.
- **Phút 8 đến 10** — So sánh một chiêu chạm trần với một chiêu đủ điều kiện. Chuyển sang giải thích điểm rẽ Vaults và Duel cho người 2.

## Tra cứu mã nguồn

Có **87 file** và **507 mục** gồm phương thức, hàm và route. Bấm tên file để mở mã nguồn hoặc bấm tên hàm để đến dòng định nghĩa trên GitHub. Hai dòng trùng tên có thể là hai phiên bản khác tham số. Callback viết trực tiếp trong hàm được giải thích cùng luồng cha. Mốc dòng có thể đổi sau khi sửa code.

**01 · Từ tài khoản đến map**  
[LoadingScreen.cs](#loadingscreencs) · [MonsterWarsApiClient.cs](#monsterwarsapiclientcs) · [ApiSceneController.cs](#apiscenecontrollercs) · [MainMenuMapSelector.cs](#mainmenumapselectorcs) · [SceneLoader.cs](#sceneloadercs) · [MainMenuSettingsPanel.cs](#mainmenusettingspanelcs) · [LoadSceneButton.cs](#loadscenebuttoncs) · [ScreenButton.cs](#screenbuttoncs) · [UIScreen.cs](#uiscreencs) · [UIScreenManager.cs](#uiscreenmanagercs) · [auth.js](#authjs) · [auth.js](#authjs) · [player.js](#playerjs) · [me.js](#mejs) · [maps.js](#mapsjs) · [catalog.js](#catalogjs)

**02 · Vòng đời trận và quái**  
[BattleSession.cs](#battlesessioncs) · [BattleRoute.cs](#battleroutecs) · [EnemyAI.cs](#enemyaics) · [EnemyPatterns.cs](#enemypatternscs) · [BattleSupplies.cs](#battlesuppliescs) · [sessions.js](#sessionsjs) · [combat.js](#combatjs) · [BattleCatalog.cs](#battlecatalogcs) · [BiomeBackdrop.cs](#biomebackdropcs) · [CameraFollow2D.cs](#camerafollow2dcs) · [ForestAmbient.cs](#forestambientcs) · [ForestCameraFollow.cs](#forestcamerafollowcs)

**03 · Điều khiển, sát thương và hình ảnh**  
[PlayerController2D.cs](#playercontroller2dcs) · [SkillManager.cs](#skillmanagercs) · [BattleHud.cs](#battlehudcs) · [DragonCast.cs](#dragoncastcs) · [Health.cs](#healthcs) · [Mana.cs](#manacs) · [DamagePopup.cs](#damagepopupcs) · [BattleSkin.cs](#battleskincs) · [BattleSpellArt.cs](#battlespellartcs) · [UIBar.cs](#uibarcs) · [WorldBar.cs](#worldbarcs) · [PauseMenu.cs](#pausemenucs) · [fighter.js](#fighterjs) · [depth.js](#depthjs)

**04 · Phát triển nhân vật và phần thưởng**  
[PetDetails.cs](#petdetailscs) · [PetSpriteCatalog.cs](#petspritecatalogcs) · [PetForms.cs](#petformscs) · [FieldGuide.cs](#fieldguidecs) · [ProgressionPanel.cs](#progressionpanelcs) · [pets.js](#petsjs) · [pets.js](#petsjs) · [leveling.js](#levelingjs) · [quests.js](#questsjs) · [quests.js](#questsjs) · [activities.js](#activitiesjs) · [achievements.js](#achievementsjs) · [achievements.js](#achievementsjs) · [bestiary.js](#bestiaryjs) · [period.js](#periodjs) · [currency.js](#currencyjs) · [inventory.js](#inventoryjs) · [depth.js](#depthjs) · [progression.js](#progressionjs) · [retention.js](#retentionjs)

**05 · Công cụ Editor và các đường xử lý phụ**  
[ApiSessionTools.cs](#apisessiontoolscs) · [BiomeMapBuilder.cs](#biomemapbuildercs) · [ForestMapBuilder.cs](#forestmapbuildercs) · [ForestMapIntegration.cs](#forestmapintegrationcs) · [GamePlayMap1GameplaySetup.cs](#gameplaymap1gameplaysetupcs) · [MainMenuMapHitAreaSetup.cs](#mainmenumaphitareasetupcs) · [PetPrefabGenerator.cs](#petprefabgeneratorcs) · [BeamEffect.cs](#beameffectcs) · [PlayerSkills.cs](#playerskillscs) · [SkillEffect.cs](#skilleffectcs) · [EnemySpawner.cs](#enemyspawnercs) · [GameManager.cs](#gamemanagercs) · [GameplayDoctor.cs](#gameplaydoctorcs) · [ForestPlayerController.cs](#forestplayercontrollercs)

**API nền và khởi tạo dữ liệu**  
[app.js](#appjs) · [server.js](#serverjs) · [config.js](#configjs) · [db.js](#dbjs) · [auth.js](#authjs) · [error.js](#errorjs) · [validate.js](#validatejs) · [asyncHandler.js](#asynchandlerjs) · [httpError.js](#httperrorjs) · [ids.js](#idsjs) · [seed.js](#seedjs)

## 01 · Từ tài khoản đến map

### [LoadingScreen.cs](../Assets/Scripts/UI/LoadingScreen.cs)

Điểm vào xác thực, biểu mẫu đăng nhập hoặc đăng ký, tiến độ tải và chuyển đến đích do SceneLoader lưu.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Start`](../Assets/Scripts/UI/LoadingScreen.cs#L47) | Kiểm tra phiên, chuẩn bị dữ liệu và chuyển đến scene đích. |
| [`ShowAuthPanel`](../Assets/Scripts/UI/LoadingScreen.cs#L112) | Hiện vùng xác thực khi cần đăng nhập. |
| [`ConfigureAuthPanel`](../Assets/Scripts/UI/LoadingScreen.cs#L123) | Nối ô nhập và callback đăng nhập, đăng ký. |
| [`BuildServerPicker`](../Assets/Scripts/UI/LoadingScreen.cs#L136) | Tạo phần chọn máy chủ. |
| [`ReadServer`](../Assets/Scripts/UI/LoadingScreen.cs#L161) | Đọc địa chỉ đang chọn. |
| [`CheckServer`](../Assets/Scripts/UI/LoadingScreen.cs#L168) | Kiểm tra khả năng kết nối. |
| [`ToggleMode`](../Assets/Scripts/UI/LoadingScreen.cs#L194) | Đổi giữa đăng nhập và tạo tài khoản. |
| [`ApplyMode`](../Assets/Scripts/UI/LoadingScreen.cs#L195) | Ẩn hiện trường và đổi nhãn theo chế độ. |
| [`SubmitAuth`](../Assets/Scripts/UI/LoadingScreen.cs#L234) | Đọc dữ liệu và gọi Login hoặc Register. |
| [`ReadError`](../Assets/Scripts/UI/LoadingScreen.cs#L294) | Lấy thông báo từ phản hồi lỗi. |
| [`ShowMessage`](../Assets/Scripts/UI/LoadingScreen.cs#L303) | Hiện phản hồi tại form. |
| [`ShowFatal`](../Assets/Scripts/UI/LoadingScreen.cs#L304) | Báo lỗi chặn việc tải tiếp. |
| [`SetVisible`](../Assets/Scripts/UI/LoadingScreen.cs#L305) | Ẩn hiện ô nhập. |
| [`SetVisible`](../Assets/Scripts/UI/LoadingScreen.cs#L306) | Ẩn hiện nhãn TMP. |
| [`SetVisible`](../Assets/Scripts/UI/LoadingScreen.cs#L307) | Ẩn hiện nút. |
| [`BuildStarterChoices`](../Assets/Scripts/UI/LoadingScreen.cs#L308) | Dựng lựa chọn thú kèm hình. |
| [`SelectStarter`](../Assets/Scripts/UI/LoadingScreen.cs#L346) | Ghi lựa chọn và đánh dấu thú đầu. |
| [`SetAnchors`](../Assets/Scripts/UI/LoadingScreen.cs#L360) | Đặt neo dọc cho vùng UI. |
| [`SetAnchors`](../Assets/Scripts/UI/LoadingScreen.cs#L368) | Lấy RectTransform ô nhập rồi đặt neo. |

### [MonsterWarsApiClient.cs](../Assets/Scripts/Data/MonsterWarsApiClient.cs)

Đối tượng dùng lại giữa scene. Ghép URL, đính kèm token, xử lý 401, làm mới phiên và cache GET theo đường dẫn.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`NormalizeServer`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L31) | Chuẩn hóa địa chỉ máy chủ trước khi nối đường dẫn. |
| [`ServerUrl`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L49) | Lấy URL của cấu hình đang chọn. |
| [`SelectServer`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L50) | Đổi máy chủ và tách dữ liệu phiên tương ứng. |
| [`Awake`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L59) | Khởi tạo client dùng xuyên scene. |
| [`Ensure`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L66) | Cung cấp instance kể cả khi scene chưa có sẵn. |
| [`Prefetch`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L80) | Khởi động GET sớm để màn kế tiếp dùng lại. |
| [`Download`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L86) | Tải và lưu kết quả GET dùng chung. |
| [`InvalidateReads`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L100) | Đánh dấu dữ liệu đọc cần lấy mới sau thao tác ghi. |
| [`Request`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L107) | Điều phối yêu cầu, dùng lại GET còn mới hoặc đang chạy. |
| [`Send`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L134) | Tạo UnityWebRequest, gắn token, nhận mã HTTP và nội dung. |
| [`Renew`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L191) | Thử đổi refresh token để gửi lại yêu cầu bị từ chối. |
| [`Login`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L216) | Gửi thông tin đăng nhập và nhận phiên. |
| [`Register`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L226) | Gửi thông tin tài khoản cùng lựa chọn thú đầu. |
| [`SaveTokens`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L233) | Lưu cặp token trả về. |
| [`LogoutFromServer`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L244) | Yêu cầu server thu hồi phiên trước khi thoát. |
| [`Logout`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L256) | Dọn phiên trên thiết bị. |
| [`TryGetCachedResponse`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L266) | Tìm phản hồi cũ theo khóa để dựng UI sớm. |
| [`ClearCachedAccountData`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L273) | Xóa thông tin cache gắn tài khoản. |
| [`CacheResponse`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L289) | Lưu nội dung phản hồi cho lần hiển thị sau. |
| [`GetCacheKey`](../Assets/Scripts/Data/MonsterWarsApiClient.cs#L296) | Tạo khóa phân biệt endpoint và máy chủ. |

### [ApiSceneController.cs](../Assets/Scripts/Data/ApiSceneController.cs)

Theo dõi sceneLoaded, lấy hồ sơ, thú, túi đồ, nhiệm vụ và thành tựu. Tìm nhiều node bằng tên. Khi đổi tên UI phải sửa cả hàm tìm.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Install`](../Assets/Scripts/Data/ApiSceneController.cs#L56) | Tạo controller dùng xuyên scene sau khi Unity tải scene. |
| [`OnEnable`](../Assets/Scripts/Data/ApiSceneController.cs#L64) | Đăng ký sự kiện nạp scene. |
| [`OnDisable`](../Assets/Scripts/Data/ApiSceneController.cs#L65) | Hủy đăng ký để tránh xử lý trùng. |
| [`Start`](../Assets/Scripts/Data/ApiSceneController.cs#L72) | Khởi động liên kết với scene đầu. |
| [`OnScene`](../Assets/Scripts/Data/ApiSceneController.cs#L73) | Tăng phiên bản scene và đánh dấu cần gắn lại giao diện. |
| [`LateUpdate`](../Assets/Scripts/Data/ApiSceneController.cs#L79) | Xử lý bindPending sau Start của các màn hình. |
| [`ShowLoadingCover`](../Assets/Scripts/Data/ApiSceneController.cs#L87) | Che dữ liệu mẫu khi còn yêu cầu chưa có cache. |
| [`LoadScene`](../Assets/Scripts/Data/ApiSceneController.cs#L115) | Chọn loader tương ứng với tên scene. |
| [`Fetch`](../Assets/Scripts/Data/ApiSceneController.cs#L148) | Đọc cache, gọi API và chỉ đưa kết quả lên scene còn hiệu lực. |
| [`LoadProfile`](../Assets/Scripts/Data/ApiSceneController.cs#L171) | Lấy hồ sơ để cập nhật menu. |
| [`ApplyMainMenuProfile`](../Assets/Scripts/Data/ApiSceneController.cs#L198) | Điền tên, thú, cấp và tiến độ của tài khoản. |
| [`RefreshWallet`](../Assets/Scripts/Data/ApiSceneController.cs#L209) | Đồng bộ lại số dư sau thao tác thay đổi ví. |
| [`LoadPets`](../Assets/Scripts/Data/ApiSceneController.cs#L218) | Lấy danh sách thú sở hữu và dựng phần chọn thú. |
| [`LoadQuests`](../Assets/Scripts/Data/ApiSceneController.cs#L233) | Tải tiến độ nhiệm vụ cho trang danh sách. |
| [`LoadAchievements`](../Assets/Scripts/Data/ApiSceneController.cs#L244) | Tải thành tựu cùng trạng thái nhận thưởng. |
| [`LoadItems`](../Assets/Scripts/Data/ApiSceneController.cs#L255) | Đọc kho rồi áp dụng bộ lọc hiện tại. |
| [`LoadInventoryWallet`](../Assets/Scripts/Data/ApiSceneController.cs#L268) | Nạp số dư để hiển thị cùng kho. |
| [`ApplyWalletCache`](../Assets/Scripts/Data/ApiSceneController.cs#L278) | Thử điền ví ngay từ dữ liệu đã lưu. |
| [`ApplyWallet`](../Assets/Scripts/Data/ApiSceneController.cs#L296) | Ghi giá trị ví nhận được lên UI. |
| [`ApplyWalletFromCachedProfile`](../Assets/Scripts/Data/ApiSceneController.cs#L313) | Lấy phần ví từ hồ sơ cache nếu hợp lệ. |
| [`TryParseProfile`](../Assets/Scripts/Data/ApiSceneController.cs#L321) | Kiểm tra và chuyển JSON thành dữ liệu hồ sơ. |
| [`SetWalletDisplay`](../Assets/Scripts/Data/ApiSceneController.cs#L329) | Định dạng nội dung hiển thị số dư. |
| [`RenderPetList`](../Assets/Scripts/Data/ApiSceneController.cs#L337) | Dựng từng hàng thú, phân biệt thú đã có và ô khóa. |
| [`UpgradeSkill`](../Assets/Scripts/Data/ApiSceneController.cs#L407) | Gửi yêu cầu nâng cấp chiêu và cập nhật dữ liệu sau phản hồi. |
| [`ApplySelectedPet`](../Assets/Scripts/Data/ApiSceneController.cs#L418) | Gắn thú được chọn vào vùng chi tiết. |
| [`ApplyPetSprite`](../Assets/Scripts/Data/ApiSceneController.cs#L461) | Chọn sprite phù hợp loài và hình thái. |
| [`SetImageSprite`](../Assets/Scripts/Data/ApiSceneController.cs#L474) | Đặt ảnh và trạng thái hiển thị khi có hoặc thiếu sprite. |
| [`SelectPetAt`](../Assets/Scripts/Data/ApiSceneController.cs#L487) | Chọn thú theo chỉ số hàng và đồng bộ lựa chọn. |
| [`RenderQuestPage`](../Assets/Scripts/Data/ApiSceneController.cs#L495) | Cắt danh sách nhiệm vụ theo trang. |
| [`SelectQuest`](../Assets/Scripts/Data/ApiSceneController.cs#L509) | Đưa mục tiêu và thưởng của nhiệm vụ lên phần chi tiết. |
| [`RenderAchievementPage`](../Assets/Scripts/Data/ApiSceneController.cs#L524) | Hiển thị một trang thành tựu. |
| [`SelectAchievement`](../Assets/Scripts/Data/ApiSceneController.cs#L538) | Đưa thành tựu được chọn lên vùng chi tiết. |
| [`RenderRows`](../Assets/Scripts/Data/ApiSceneController.cs#L551) | Gán nội dung và thao tác cho các hàng được dùng. |
| [`SetRowText`](../Assets/Scripts/Data/ApiSceneController.cs#L575) | Điền chữ của một hàng. |
| [`BindClaimButton`](../Assets/Scripts/Data/ApiSceneController.cs#L593) | Nối thao tác nhận thưởng với nút. |
| [`ConfigureClaim`](../Assets/Scripts/Data/ApiSceneController.cs#L623) | Đổi nhãn và điều kiện bấm theo trạng thái nhận. |
| [`BindPager`](../Assets/Scripts/Data/ApiSceneController.cs#L636) | Gắn nút trước và sau cho danh sách. |
| [`ChangePage`](../Assets/Scripts/Data/ApiSceneController.cs#L644) | Đổi trang trong phạm vi hợp lệ rồi dựng lại. |
| [`ClaimQuest`](../Assets/Scripts/Data/ApiSceneController.cs#L653) | Gửi ID nhiệm vụ để server xét thưởng. |
| [`ClaimAchievement`](../Assets/Scripts/Data/ApiSceneController.cs#L663) | Gửi ID thành tựu rồi tải lại tiến độ. |
| [`BindInventoryCategories`](../Assets/Scripts/Data/ApiSceneController.cs#L673) | Liên kết các tab của kho đồ. |
| [`BindCategory`](../Assets/Scripts/Data/ApiSceneController.cs#L682) | Gắn một tab với bộ lọc loại vật phẩm. |
| [`RenderInventory`](../Assets/Scripts/Data/ApiSceneController.cs#L691) | Lọc danh sách và vẽ các ô thuộc trang hiện tại. |
| [`SelectItem`](../Assets/Scripts/Data/ApiSceneController.cs#L758) | Đưa vật phẩm được bấm vào bảng thông tin. |
| [`UseItemAt`](../Assets/Scripts/Data/ApiSceneController.cs#L785) | Dùng vật phẩm tại chỉ số được chọn qua API. |
| [`CreateTextHitArea`](../Assets/Scripts/Data/ApiSceneController.cs#L798) | Tạo vùng bấm cho nhãn chữ. |
| [`OverlayText`](../Assets/Scripts/Data/ApiSceneController.cs#L817) | Tạo lớp chữ hiển thị trên giao diện có sẵn. |
| [`SetOverlayText`](../Assets/Scripts/Data/ApiSceneController.cs#L834) | Thay nội dung lớp chữ. |
| [`ClearGenerated`](../Assets/Scripts/Data/ApiSceneController.cs#L841) | Dọn đối tượng sinh động trước lần vẽ kế tiếp. |
| [`ClearDetail`](../Assets/Scripts/Data/ApiSceneController.cs#L847) | Xóa nội dung chi tiết cũ khi đổi mục. |
| [`SetProgress`](../Assets/Scripts/Data/ApiSceneController.cs#L853) | Cập nhật tiến độ hiện tại so với mục tiêu. |
| [`ShowStatus`](../Assets/Scripts/Data/ApiSceneController.cs#L860) | Báo trạng thái thao tác trên màn hình. |
| [`HandleApiError`](../Assets/Scripts/Data/ApiSceneController.cs#L871) | Xử lý lỗi API và phiên không còn hợp lệ. |
| [`DisplayPetName`](../Assets/Scripts/Data/ApiSceneController.cs#L881) | Đổi dữ liệu thú thành tên hiển thị. |
| [`FormatPlayTime`](../Assets/Scripts/Data/ApiSceneController.cs#L882) | Chuyển thời lượng chơi thành chuỗi dễ đọc. |
| [`FindObject`](../Assets/Scripts/Data/ApiSceneController.cs#L885) | Tìm đối tượng UI theo tên. |
| [`FindRect`](../Assets/Scripts/Data/ApiSceneController.cs#L886) | Lấy RectTransform để bố trí. |
| [`FindButton`](../Assets/Scripts/Data/ApiSceneController.cs#L887) | Tìm component nút để gắn callback. |
| [`FindText`](../Assets/Scripts/Data/ApiSceneController.cs#L888) | Lấy thành phần chữ cần sửa. |
| [`SetText`](../Assets/Scripts/Data/ApiSceneController.cs#L889) | Ghi nội dung vào nhãn đích. |

### [MainMenuMapSelector.cs](../Assets/Scripts/UI/MainMenuMapSelector.cs)

Đọc danh sách bản đồ, khôi phục lựa chọn, nhận click và chọn scene tải. Kiểm tra mã GamePlayMap và trạng thái mở khóa.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Install`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L46) | Tạo bộ chọn map tự động. |
| [`OnEnable`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L54) | Theo dõi sự kiện đổi scene. |
| [`OnDisable`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L55) | Gỡ theo dõi. |
| [`Start`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L57) | Gắn với scene ban đầu. |
| [`OnSceneLoaded`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L64) | Tìm lại phần chọn map sau khi tải. |
| [`BindMapInfoGroup`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L91) | Liên kết vùng thông tin của map. |
| [`LoadMaps`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L116) | Gọi API lấy danh sách map. |
| [`ApplyMaps`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L124) | Áp kết quả và trạng thái mở khóa. |
| [`BindMapButtons`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L161) | Gắn từng vùng click với lựa chọn. |
| [`SelectMap`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L177) | Chọn map và cập nhật giao diện. |
| [`RestoreServerSelection`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L194) | Khôi phục ID map từ hồ sơ. |
| [`SaveSelectedMap`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L208) | Gửi thay đổi lựa chọn về server. |
| [`RefreshDifficulty`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L216) | Cập nhật nhãn độ khó. |
| [`RenderSelectedMap`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L218) | Vẽ thông tin map hiện tại. |
| [`BuildMapInfo`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L241) | Ghép mô tả và điều kiện vào map. |
| [`ShowMapStatus`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L263) | Báo lỗi hoặc trạng thái map. |
| [`SetExploreEnabled`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L270) | Bật tắt quyền bấm khám phá. |
| [`ExploreSelectedMap`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L276) | Đi đến scene đã chọn qua màn tải. |
| [`FindMapIndexForScene`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L297) | Tra vị trí theo tên scene. |
| [`FindMapIndexForId`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L304) | Tra vị trí theo ID database. |
| [`SceneIndex`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L311) | Quy đổi tên scene sang thứ tự map. |
| [`FindDescendant`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L318) | Tìm con trong cây UI. |
| [`FindButton`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L326) | Tra nút theo tên. |
| [`FindText`](../Assets/Scripts/UI/MainMenuMapSelector.cs#L336) | Tra nhãn theo tên. |

### [SceneLoader.cs](../Assets/Scripts/UI/SceneLoader.cs)

Giữ TargetScene trong lúc chuyển qua scene loading. ConsumeTargetScene lấy rồi xóa đích, dùng fallback nếu trống.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`ConsumeTargetScene`](../Assets/Scripts/UI/SceneLoader.cs#L7) | Lấy rồi xóa scene đích đã lưu. |
| [`Load`](../Assets/Scripts/UI/SceneLoader.cs#L15) | Chọn LoadingScene mặc định. |
| [`Load`](../Assets/Scripts/UI/SceneLoader.cs#L18) | Lưu tên đích rồi mở màn tải chỉ định. |

### [MainMenuSettingsPanel.cs](../Assets/Scripts/UI/MainMenuSettingsPanel.cs)

Khởi tạo bảng cài đặt menu lúc chạy. Quản lý âm thanh, thông tin người chơi và thao tác tài khoản.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Install`](../Assets/Scripts/UI/MainMenuSettingsPanel.cs#L22) | Tạo bộ điều khiển cài đặt. |
| [`OnEnable`](../Assets/Scripts/UI/MainMenuSettingsPanel.cs#L30) | Đăng ký đổi scene. |
| [`OnDisable`](../Assets/Scripts/UI/MainMenuSettingsPanel.cs#L31) | Hủy đăng ký. |
| [`Start`](../Assets/Scripts/UI/MainMenuSettingsPanel.cs#L33) | Chuẩn bị menu đầu. |
| [`Toggle`](../Assets/Scripts/UI/MainMenuSettingsPanel.cs#L35) | Đảo trạng thái mở. |
| [`OnSceneLoaded`](../Assets/Scripts/UI/MainMenuSettingsPanel.cs#L41) | Gắn lại khi tải menu. |
| [`EnsurePanel`](../Assets/Scripts/UI/MainMenuSettingsPanel.cs#L55) | Tạo bảng nếu chưa có. |
| [`SetOpen`](../Assets/Scripts/UI/MainMenuSettingsPanel.cs#L102) | Đồng bộ trạng thái bật và tắt. |
| [`ToggleAudio`](../Assets/Scripts/UI/MainMenuSettingsPanel.cs#L108) | Đổi trạng thái âm thanh. |
| [`UpdateAudioLabel`](../Assets/Scripts/UI/MainMenuSettingsPanel.cs#L116) | Cập nhật nhãn âm thanh. |
| [`BeginLogout`](../Assets/Scripts/UI/MainMenuSettingsPanel.cs#L123) | Khởi động đăng xuất. |
| [`LogoutAndReturnToLogin`](../Assets/Scripts/UI/MainMenuSettingsPanel.cs#L128) | Thu hồi phiên và quay về đăng nhập. |
| [`CreateText`](../Assets/Scripts/UI/MainMenuSettingsPanel.cs#L142) | Tạo chữ cho bảng. |

### [LoadSceneButton.cs](../Assets/Scripts/UI/LoadSceneButton.cs)

Chuyển scene qua nút. Kiểm tra tên đích trong Inspector và danh sách scene build.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Awake`](../Assets/Scripts/UI/LoadSceneButton.cs#L10) | Gắn sự kiện tải scene cho nút khi khởi tạo. |

### [ScreenButton.cs](../Assets/Scripts/UI/ScreenButton.cs)

Ánh xạ ScreenId của Button sang scene. Kiểm tra target khi nút điều hướng sai.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`SceneOf`](../Assets/Scripts/UI/ScreenButton.cs#L10) | Ánh xạ lựa chọn sang tên scene. |
| [`Awake`](../Assets/Scripts/UI/ScreenButton.cs#L22) | Gắn thao tác cho nút. |
| [`Go`](../Assets/Scripts/UI/ScreenButton.cs#L24) | Chuyển sang màn đã chọn. |

### [UIScreen.cs](../Assets/Scripts/UI/UIScreen.cs)

Đại diện một màn hình UI để trình quản lý điều khiển hiện và ẩn.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Show`](../Assets/Scripts/UI/UIScreen.cs#L10) | Bật màn hình. |
| [`Hide`](../Assets/Scripts/UI/UIScreen.cs#L19) | Ẩn màn hình. |

### [UIScreenManager.cs](../Assets/Scripts/UI/UIScreenManager.cs)

Quản lý màn hình ban đầu và chuyển UI. ApiSceneController nối dữ liệu trong LateUpdate sau bước Start.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Awake`](../Assets/Scripts/UI/UIScreenManager.cs#L23) | Khởi tạo quản lý các màn UI. |
| [`Start`](../Assets/Scripts/UI/UIScreenManager.cs#L33) | Hiển thị màn mặc định ban đầu. |
| [`Show`](../Assets/Scripts/UI/UIScreenManager.cs#L35) | Chuyển màn đang mở sang màn yêu cầu. |

### [auth.js](../monster-wars-api/src/routes/auth.js)

Đăng ký và quản lý phiên.

Gốc API dùng trong bảng là `/api/auth`.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`POST /register`](../monster-wars-api/src/routes/auth.js#L22) | Kiểm tra dữ liệu đăng ký và gọi createPlayer để tạo hồ sơ cùng thú đầu. |
| [`POST /login`](../monster-wars-api/src/routes/auth.js#L45) | Đối chiếu thông tin đăng nhập và cấp cặp token. |
| [`POST /refresh`](../monster-wars-api/src/routes/auth.js#L65) | Tiêu thụ refresh token hợp lệ rồi đổi phiên. |
| [`POST /logout`](../monster-wars-api/src/routes/auth.js#L73) | Thu hồi refresh token khi đăng xuất. |

### [auth.js](../monster-wars-api/src/services/auth.js)

Cấp token, tiêu thụ refresh token khi làm mới và thu hồi phiên.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`sha256`](../monster-wars-api/src/services/auth.js#L6) | Băm token trước khi đối chiếu với dữ liệu lưu. |
| [`issueTokens`](../monster-wars-api/src/services/auth.js#L8) | Phát access token và refresh token cho tài khoản. |
| [`consumeRefreshToken`](../monster-wars-api/src/services/auth.js#L22) | Kiểm tra và vô hiệu hóa lượt dùng refresh token cũ. |
| [`revokeRefreshToken`](../monster-wars-api/src/services/auth.js#L33) | Thu hồi refresh token đã cấp. |

### [player.js](../monster-wars-api/src/services/player.js)

Tạo người chơi gồm hồ sơ, thú khởi đầu, map đầu và vật phẩm ban đầu.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`createPlayer`](../monster-wars-api/src/services/player.js#L7) | Khởi tạo người dùng, hồ sơ, thú đầu và map khởi điểm. |

### [me.js](../monster-wars-api/src/routes/me.js)

Hồ sơ người đang đăng nhập.

Gốc API dùng trong bảng là `/api/me`.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`GET /`](../monster-wars-api/src/routes/me.js#L14) | Lấy hồ sơ, ví và thống kê người gọi. |
| [`PATCH /`](../monster-wars-api/src/routes/me.js#L73) | Cập nhật trường hồ sơ được phép như lựa chọn map. |
| [`GET /ledger`](../monster-wars-api/src/routes/me.js#L92) | Đọc lịch sử biến động số dư của tài khoản. |

### [maps.js](../monster-wars-api/src/routes/maps.js)

Mở khóa và bảng xếp hạng.

Gốc API dùng trong bảng là `/api/maps`.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`GET /`](../monster-wars-api/src/routes/maps.js#L13) | Ghép danh sách bản đồ với tiến trình tài khoản. |
| [`GET /pvp`](../monster-wars-api/src/routes/maps.js#L43) | Chọn mùa qua offset, trả top 20, điểm cá nhân và tối đa 100 trận gần đây. |
| [`GET /ranking`](../monster-wars-api/src/routes/maps.js#L58) | Trả bảng xếp hạng chung của tài khoản. |
| [`GET /:id/leaderboard`](../monster-wars-api/src/routes/maps.js#L67) | Lọc thành tích theo ID bản đồ. |

### [catalog.js](../monster-wars-api/src/routes/catalog.js)

Danh mục chung của game.

Gốc API dùng trong bảng là `/api/catalog`.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`GET /pets`](../monster-wars-api/src/routes/catalog.js#L8) | Trả danh mục loài để xem các lựa chọn thú. |
| [`GET /items`](../monster-wars-api/src/routes/catalog.js#L18) | Trả định nghĩa vật phẩm dùng chung. |
| [`GET /skills`](../monster-wars-api/src/routes/catalog.js#L22) | Trả danh mục kỹ năng gốc. |
| [`GET /monsters`](../monster-wars-api/src/routes/catalog.js#L26) | Trả danh mục quái gốc. |

## 02 · Vòng đời trận và quái

### [BattleSession.cs](../Assets/Scripts/Gameplay/BattleSession.cs)

Điều phối vòng đời PvE và chế độ đặc biệt. Nhận dữ liệu trận, chuẩn bị thú, phát chiêu, chạy đợt quái và gửi kết quả.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Full`](../Assets/Scripts/Gameplay/BattleSession.cs#L39) | Đếm quái còn hoạt động toàn vùng và cùng loại để giới hạn spawn. |
| [`Ensure`](../Assets/Scripts/Gameplay/BattleSession.cs#L66) | Lấy component T hoặc gắn mới nếu thiếu. |
| [`Awake`](../Assets/Scripts/Gameplay/BattleSession.cs#L67) | Nhận diện map và khởi tạo phụ thuộc của trận. |
| [`Start`](../Assets/Scripts/Gameplay/BattleSession.cs#L87) | Lấy dữ liệu trận và phân nhánh Waves, Vaults hoặc Duel. |
| [`LateUpdate`](../Assets/Scripts/Gameplay/BattleSession.cs#L155) | Giới hạn vị trí khi đánh máy và cập nhật phần hiển thị. |
| [`Remaining`](../Assets/Scripts/Gameplay/BattleSession.cs#L183) | Trả số giây còn hồi, chặn giá trị âm. |
| [`Cast`](../Assets/Scripts/Gameplay/BattleSession.cs#L184) | Kiểm tra trạng thái và slot, chuyển lệnh PvP hoặc xử lý MP và hồi chiêu PvE. |
| [`ApplySkillHit`](../Assets/Scripts/Gameplay/BattleSession.cs#L204) | Áp dụng sát thương lên quái theo sức chiêu, hệ và chí mạng. |
| [`Release`](../Assets/Scripts/Gameplay/BattleSession.cs#L221) | Chờ nhịp ra đòn và điều khiển hiệu ứng chiêu thông thường. |
| [`BuildFrames`](../Assets/Scripts/Gameplay/BattleSession.cs#L264) | Chuẩn bị bộ frame quái cho vùng đang chơi. |
| [`MakeFrames`](../Assets/Scripts/Gameplay/BattleSession.cs#L268) | Cắt texture theo các mốc riêng từng vùng thành mảng sprite. |
| [`OnDestroy`](../Assets/Scripts/Gameplay/BattleSession.cs#L285) | Dọn tài nguyên tạo trong trận khi đổi scene. |
| [`Waves`](../Assets/Scripts/Gameplay/BattleSession.cs#L295) | Qua từng mốc, sinh quái theo giới hạn và đợi diệt hết. |
| [`End`](../Assets/Scripts/Gameplay/BattleSession.cs#L330) | Đóng trạng thái chiến đấu và bắt đầu xử lý kết quả. |
| [`Finish`](../Assets/Scripts/Gameplay/BattleSession.cs#L341) | Gửi kết quả và thống kê hạ quái lấy thưởng chính thức. |
| [`Restart`](../Assets/Scripts/Gameplay/BattleSession.cs#L372) | Nạp lại lượt chơi. |
| [`Hub`](../Assets/Scripts/Gameplay/BattleSession.cs#L373) | Quay về khu menu. |
| [`Update`](../Assets/Scripts/Gameplay/BattleSession.cs#L374) | Xử lý các cập nhật theo frame như hồi máu thụ động ngoài PvP. |

### [BattleRoute.cs](../Assets/Scripts/Gameplay/BattleRoute.cs)

Xác định mặt đất, vùng di chuyển, bẫy, mốc chặn và điểm spawn. Khi kẹt ở một tọa độ, kiểm tra Left và Right trước.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`PrepareRoute`](../Assets/Scripts/Gameplay/BattleRoute.cs#L15) | Lấy mặt đất, kích thước collider và biên đường đi. |
| [`ConstrainPlayer`](../Assets/Scripts/Gameplay/BattleRoute.cs#L37) | Giữ nhân vật trong đoạn đang được phép đi. |
| [`Approach`](../Assets/Scripts/Gameplay/BattleRoute.cs#L44) | Dẫn tới mốc đầu, giữa hoặc cuối và đặt tiếp tế trên đường. |
| [`ClearZone`](../Assets/Scripts/Gameplay/BattleRoute.cs#L90) | Dỡ hàng rào đã dùng khi xong đợt. |
| [`SpawnPoint`](../Assets/Scripts/Gameplay/BattleRoute.cs#L98) | Tính vị trí sinh quái trong khu vực. |
| [`Mark`](../Assets/Scripts/Gameplay/BattleRoute.cs#L105) | Tạo sprite đánh dấu có kích thước, màu và góc. |
| [`Fall`](../Assets/Scripts/Gameplay/BattleRoute.cs#L117) | Sao chép hình quái để diễn hoạt lúc ngã. |
| [`Fade`](../Assets/Scripts/Gameplay/BattleRoute.cs#L126) | Giảm độ hiện của hiệu ứng rồi dọn. |
| [`Impact`](../Assets/Scripts/Gameplay/BattleRoute.cs#L138) | Bỏ qua khi được bảo vệ, đang lướt hoặc tạm dừng, còn lại trừ máu và xử lý đóng băng. |

### [EnemyAI.cs](../Assets/Scripts/Gameplay/EnemyAI.cs)

Khởi tạo địch từ Spawn, nhận Strike, xử lý choáng, chậm và sát thương theo thời gian. Địch chết được ẩn để tái sử dụng.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Setup`](../Assets/Scripts/Gameplay/EnemyAI.cs#L45) | Gắn loài, chỉ số và tham chiếu trận cho quái mới. |
| [`Strike`](../Assets/Scripts/Gameplay/EnemyAI.cs#L72) | Nhận đòn, chớp sáng và áp hiệu ứng theo mã chiêu. |
| [`Burn`](../Assets/Scripts/Gameplay/EnemyAI.cs#L84) | Gây ba nhịp bỏng cách nhau 0,55 giây nếu còn sống. |
| [`ResetStatics`](../Assets/Scripts/Gameplay/EnemyAI.cs#L93) | Xóa trạng thái tĩnh trước lượt chạy mới. |
| [`OnEnable`](../Assets/Scripts/Gameplay/EnemyAI.cs#L95) | Đăng ký quái đang hoạt động. |
| [`OnDisable`](../Assets/Scripts/Gameplay/EnemyAI.cs#L96) | Gỡ quái khỏi tập theo dõi. |
| [`Awake`](../Assets/Scripts/Gameplay/EnemyAI.cs#L98) | Lấy component vật lý và trạng thái. |
| [`Start`](../Assets/Scripts/Gameplay/EnemyAI.cs#L109) | Hoàn thiện khởi tạo trước vòng AI. |
| [`FixedUpdate`](../Assets/Scripts/Gameplay/EnemyAI.cs#L115) | Chạy mẫu hành vi hoặc chuyển tuần tra, đuổi, đánh theo bước vật lý. |
| [`DoPatrol`](../Assets/Scripts/Gameplay/EnemyAI.cs#L150) | Di chuyển trong khu tuần tra. |
| [`DoChase`](../Assets/Scripts/Gameplay/EnemyAI.cs#L158) | Bám theo mục tiêu. |
| [`DoAttack`](../Assets/Scripts/Gameplay/EnemyAI.cs#L167) | Kiểm tra điều kiện ra đòn. |
| [`Move`](../Assets/Scripts/Gameplay/EnemyAI.cs#L182) | Thực hiện dịch chuyển theo hướng. |
| [`OnDrawGizmosSelected`](../Assets/Scripts/Gameplay/EnemyAI.cs#L188) | Vẽ vùng kiểm tra khi chọn trong Editor. |

### [EnemyPatterns.cs](../Assets/Scripts/Gameplay/EnemyPatterns.cs)

Phần EnemyAI chọn đòn theo loài, báo vùng nguy hiểm, tấn công rồi nghỉ. Kiểm tra Pattern và TickPattern khi sửa boss.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`BeginPattern`](../Assets/Scripts/Gameplay/EnemyPatterns.cs#L18) | Khởi tạo loài và trạng thái theo dõi. |
| [`ClearWarning`](../Assets/Scripts/Gameplay/EnemyPatterns.cs#L31) | Dọn dấu cảnh báo sau pha chuẩn bị. |
| [`Limit`](../Assets/Scripts/Gameplay/EnemyPatterns.cs#L37) | Kẹp tọa độ trong biên giao tranh. |
| [`Pattern`](../Assets/Scripts/Gameplay/EnemyPatterns.cs#L41) | Chọn chiêu theo loài và chu kỳ. |
| [`TickPattern`](../Assets/Scripts/Gameplay/EnemyPatterns.cs#L57) | Tiến qua các bước theo dõi, báo trước, thi triển và hồi. |
| [`Execute`](../Assets/Scripts/Gameplay/EnemyPatterns.cs#L115) | Chạy hành vi của đòn đã chọn. |
| [`SecondBite`](../Assets/Scripts/Gameplay/EnemyPatterns.cs#L139) | Tạo nhịp cắn bổ sung sau khoảng chờ. |
| [`Pool`](../Assets/Scripts/Gameplay/EnemyPatterns.cs#L146) | Tạo vũng độc tồn tại có thời hạn. |
| [`Projectile`](../Assets/Scripts/Gameplay/EnemyPatterns.cs#L156) | Di chuyển đạn và xét va trúng. |
| [`Phantom`](../Assets/Scripts/Gameplay/EnemyPatterns.cs#L175) | Dựng đòn bóng ảo theo mẫu quái. |

### [BattleSupplies.cs](../Assets/Scripts/Gameplay/BattleSupplies.cs)

Phần BattleSession quản lý rương dọc đường, trái dùng nhanh, combo, âm thanh, checkpoint và hồi sinh.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`CountKill`](../Assets/Scripts/Gameplay/BattleSupplies.cs#L17) | Cộng số quái hạ theo mã cho báo cáo kết trận. |
| [`Clip`](../Assets/Scripts/Gameplay/BattleSupplies.cs#L32) | Tra clip âm thanh dùng trong trận. |
| [`Theme`](../Assets/Scripts/Gameplay/BattleSupplies.cs#L37) | Chọn nhạc nền. |
| [`Cue`](../Assets/Scripts/Gameplay/BattleSupplies.cs#L49) | Phát âm báo cho một sự kiện. |
| [`PauseMusic`](../Assets/Scripts/Gameplay/BattleSupplies.cs#L54) | Dừng hoặc tiếp tục nhạc theo trạng thái. |
| [`Chest`](../Assets/Scripts/Gameplay/BattleSupplies.cs#L61) | Tạo hình rương tại tọa độ chỉ định. |
| [`Collect`](../Assets/Scripts/Gameplay/BattleSupplies.cs#L94) | Ghi checkpoint và tăng bộ đếm rương. |
| [`UseFruit`](../Assets/Scripts/Gameplay/BattleSupplies.cs#L106) | Xử lý dùng quả phục hồi. |
| [`Knockout`](../Assets/Scripts/Gameplay/BattleSupplies.cs#L117) | Mở luồng xử lý khi HP cạn. |
| [`Revive`](../Assets/Scripts/Gameplay/BattleSupplies.cs#L127) | Khôi phục nhân vật để tiếp tục lượt chơi. |
| [`NextMap`](../Assets/Scripts/Gameplay/BattleSupplies.cs#L146) | Chuyển sang map kế tiếp. |

### [sessions.js](../monster-wars-api/src/routes/sessions.js)

Trận cày cấp.

Gốc API dùng trong bảng là `/api/sessions`.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`POST /start`](../monster-wars-api/src/routes/sessions.js#L31) | Xác minh map, thú và độ khó rồi tạo phiên đang chơi. |
| [`POST /:id/finish`](../monster-wars-api/src/routes/sessions.js#L86) | Kiểm tra chủ phiên, kết quả và số quái, chốt thưởng và cập nhật tiến độ trong giao dịch. |
| [`GET /`](../monster-wars-api/src/routes/sessions.js#L257) | Trả lịch sử phiên PvE. |

### [combat.js](../monster-wars-api/prisma/combat.js)

Khai báo bộ kỹ năng theo thứ tự ô, dữ liệu quái và phân bố đợt. Thay đổi file cần áp dụng vào DB mới tác động đến bản ghi cũ.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`combat`](../monster-wars-api/prisma/combat.js#L27) | Cập nhật chỉ số gốc, bộ kỹ năng và dữ liệu giao tranh trong transaction seed. |

### [BattleCatalog.cs](../Assets/Scripts/Gameplay/BattleCatalog.cs)

ScriptableObject cung cấp bộ sprite, icon, âm thanh, hiệu ứng và prefab địch. Mã của kit phải khớp API.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Icon`](../Assets/Scripts/Gameplay/BattleCatalog.cs#L15) | Tra biểu tượng theo mã vật phẩm. |
| [`Get`](../Assets/Scripts/Gameplay/BattleCatalog.cs#L37) | Tra bộ hình, animation và hiệu ứng theo loài. |
| [`Frame`](../Assets/Scripts/Gameplay/BattleCatalog.cs#L46) | Cắt một phần texture theo tọa độ và chiều rộng. |

### [BiomeBackdrop.cs](../Assets/Scripts/Environment/BiomeBackdrop.cs)

Điều khiển phông nền của biome. Đối chiếu tham chiếu camera và renderer trong prefab bản đồ.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`LateUpdate`](../Assets/Scripts/Environment/BiomeBackdrop.cs#L13) | Cập nhật nền sau khi camera di chuyển. |
| [`FitToCamera`](../Assets/Scripts/Environment/BiomeBackdrop.cs#L15) | Tính tỷ lệ phủ khung nhìn theo kích thước camera. |

### [CameraFollow2D.cs](../Assets/Scripts/Environment/CameraFollow2D.cs)

Camera bám mục tiêu 2D. Kiểm tra script thực sự gắn trên Main Camera trước khi thay đổi giới hạn.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Awake`](../Assets/Scripts/Environment/CameraFollow2D.cs#L12) | Chuẩn bị tham chiếu camera. |
| [`LateUpdate`](../Assets/Scripts/Environment/CameraFollow2D.cs#L14) | Bám mục tiêu sau bước di chuyển để giảm rung. |

### [ForestAmbient.cs](../Assets/Scripts/Environment/ForestAmbient.cs)

Tạo chuyển động môi trường rừng. Kiểm tra khi cảnh nền thay đổi theo thời gian.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Awake`](../Assets/Scripts/Environment/ForestAmbient.cs#L14) | Khởi tạo chi tiết môi trường rừng. |
| [`Update`](../Assets/Scripts/Environment/ForestAmbient.cs#L21) | Cập nhật chuyển động môi trường theo thời gian. |

### [ForestCameraFollow.cs](../Assets/Scripts/Environment/ForestCameraFollow.cs)

Giới hạn camera theo biên bản đồ. BattleRoute còn dùng mapMax.x để đặt đích cuối.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Awake`](../Assets/Scripts/Environment/ForestCameraFollow.cs#L15) | Khởi tạo camera rừng và đích theo dõi. |
| [`SnapToTarget`](../Assets/Scripts/Environment/ForestCameraFollow.cs#L17) | Đặt ngay camera tại mục tiêu khi bắt đầu. |
| [`LateUpdate`](../Assets/Scripts/Environment/ForestCameraFollow.cs#L30) | Theo nhân vật sau khi vị trí đã đổi. |
| [`ClampToMap`](../Assets/Scripts/Environment/ForestCameraFollow.cs#L42) | Chặn tâm camera để khung nhìn nằm trong biên map. |

## 03 · Điều khiển, sát thương và hình ảnh

### [PlayerController2D.cs](../Assets/Scripts/PlayerController2D.cs)

Nhận WASD, mũi tên, Space. FixedUpdate đặt vận tốc, Sweep quét bậc Ground_ và chặn cả khi Dash.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Freeze`](../Assets/Scripts/PlayerController2D.cs#L16) | Khóa chuyển động trong thời gian hiệu lực. |
| [`Configure`](../Assets/Scripts/PlayerController2D.cs#L20) | Gán tốc độ và quyền bay theo thú. |
| [`Grounded`](../Assets/Scripts/PlayerController2D.cs#L28) | Kiểm tra có nền đỡ dưới chân. |
| [`Dash`](../Assets/Scripts/PlayerController2D.cs#L39) | Bắt đầu lướt có giới hạn. |
| [`Awake`](../Assets/Scripts/PlayerController2D.cs#L42) | Lấy Rigidbody2D và collider. |
| [`Update`](../Assets/Scripts/PlayerController2D.cs#L50) | Đọc hướng và yêu cầu nhảy hoặc bay. |
| [`Sweep`](../Assets/Scripts/PlayerController2D.cs#L75) | Quét theo hướng đi để giới hạn quãng đường trước vật cản. |
| [`FixedUpdate`](../Assets/Scripts/PlayerController2D.cs#L97) | Áp vận tốc theo trạng thái tiếp đất, bay, lướt và va chạm. |

### [SkillManager.cs](../Assets/Scripts/Core/SkillManager.cs)

Đọc hotkey từng SkillSlot. Trong GamePlayMap, Awake thêm BattleSession, thao tác cast chuyển sang BattleSession.Cast.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Awake`](../Assets/Scripts/Core/SkillManager.cs#L51) | Tìm hoặc gắn BattleSession trong scene gameplay để chọn nhánh chiến đấu. |
| [`Update`](../Assets/Scripts/Core/SkillManager.cs#L67) | Đọc bàn phím theo danh sách slot đã bind. |
| [`UseById`](../Assets/Scripts/Core/SkillManager.cs#L84) | Tìm slot bằng định danh chiêu. |
| [`UseByIndex`](../Assets/Scripts/Core/SkillManager.cs#L90) | Nhận chỉ số slot từ UI hoặc phím, chuyển cho bộ xử lý. |
| [`Cast`](../Assets/Scripts/Core/SkillManager.cs#L95) | Thi triển theo cấu hình SkillManager khi dùng đường xử lý riêng. |

### [BattleHud.cs](../Assets/Scripts/Gameplay/BattleHud.cs)

Tạo HUD bằng code, liên kết thanh HP/MP, phím kỹ năng, trạng thái boss và bảng tạm dừng. Tìm Battle HUD khi đang Play.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`OnDestroy`](../Assets/Scripts/Gameplay/BattleHud.cs#L22) | Dọn tài nguyên HUD khi hủy. |
| [`Box`](../Assets/Scripts/Gameplay/BattleHud.cs#L26) | Tạo khung RectTransform theo neo và tọa độ. |
| [`Paint`](../Assets/Scripts/Gameplay/BattleHud.cs#L31) | Tô hình ảnh cho một vùng UI. |
| [`Label`](../Assets/Scripts/Gameplay/BattleHud.cs#L34) | Tạo chữ với màu và cỡ chỉ định. |
| [`ButtonAt`](../Assets/Scripts/Gameplay/BattleHud.cs#L42) | Đặt nút và nối hành động. |
| [`Bar`](../Assets/Scripts/Gameplay/BattleHud.cs#L50) | Dựng thanh chỉ số có phần tô. |
| [`RivalBars.Refresh`](../Assets/Scripts/Gameplay/BattleHud.cs#L61) | Chia HP và MP hiện tại cho tối đa, chặn mẫu số dưới 1, kẹp tỷ lệ thanh vào 0 đến 1. |
| [`AttachBars`](../Assets/Scripts/Gameplay/BattleHud.cs#L68) | Nối thanh với nguồn HP và MP. |
| [`Build`](../Assets/Scripts/Gameplay/BattleHud.cs#L76) | Dựng giao diện trận, nút chiêu và các bảng phụ. |
| [`Bind`](../Assets/Scripts/Gameplay/BattleHud.cs#L140) | Gán H, J, K, L và hành động bấm tương ứng từng slot. |
| [`Boss`](../Assets/Scripts/Gameplay/BattleHud.cs#L163) | Bật hoặc cập nhật vùng thông tin boss. |
| [`Refresh`](../Assets/Scripts/Gameplay/BattleHud.cs#L164) | Đồng bộ trạng thái trận và thời gian hồi lên HUD. |
| [`Shake`](../Assets/Scripts/Gameplay/BattleHud.cs#L190) | Kích hoạt rung khi có tác động. |
| [`LateUpdate`](../Assets/Scripts/Gameplay/BattleHud.cs#L191) | Cập nhật hiệu ứng giao diện ở cuối frame. |
| [`Status`](../Assets/Scripts/Gameplay/BattleHud.cs#L196) | Đổi dòng báo trạng thái. |
| [`Open`](../Assets/Scripts/Gameplay/BattleHud.cs#L201) | Mở khung thông báo với các lựa chọn. |
| [`Pause`](../Assets/Scripts/Gameplay/BattleHud.cs#L206) | Điều khiển tạm dừng từ giao diện. |
| [`Error`](../Assets/Scripts/Gameplay/BattleHud.cs#L219) | Trình bày sự cố và lối thoát cho người chơi. |

### [DragonCast.cs](../Assets/Scripts/Gameplay/DragonCast.cs)

Đồng bộ khung hình, hướng đòn, âm thanh và thời điểm gây sát thương cho bốn chiêu Rồng.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`DragonPose`](../Assets/Scripts/Gameplay/DragonCast.cs#L13) | Đổi tư thế Rồng theo tiến độ động tác. |
| [`MeteorFrame`](../Assets/Scripts/Gameplay/DragonCast.cs#L33) | Chọn hình cầu lửa theo pha. |
| [`FireCore`](../Assets/Scripts/Gameplay/DragonCast.cs#L44) | Tạo và lưu phần lõi lửa từ ảnh tụ năng lượng. |
| [`ClearDragonArt`](../Assets/Scripts/Gameplay/DragonCast.cs#L56) | Dọn sprite tạo riêng cho Rồng. |
| [`DragonEffect`](../Assets/Scripts/Gameplay/DragonCast.cs#L63) | Đồng bộ tư thế, hướng, âm thanh và thời điểm xét trúng. |

### [Health.cs](../Assets/Scripts/Gameplay/Health.cs)

Giữ HP hiện tại và tối đa. TakeDamage phát sự kiện sát thương và chết, Heal cộng máu, Sync nhận HP từ PvP.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Awake`](../Assets/Scripts/Gameplay/Health.cs#L21) | Khởi tạo lượng máu. |
| [`ResetForBattle`](../Assets/Scripts/Gameplay/Health.cs#L22) | Đặt lại giới hạn và HP đầu trận. |
| [`Start`](../Assets/Scripts/Gameplay/Health.cs#L27) | Đồng bộ trạng thái ban đầu. |
| [`Sync`](../Assets/Scripts/Gameplay/Health.cs#L29) | Nhận giá trị HP từ nguồn bên ngoài. |
| [`TakeDamage`](../Assets/Scripts/Gameplay/Health.cs#L34) | Trừ HP và xử lý ngưỡng chết. |
| [`Heal`](../Assets/Scripts/Gameplay/Health.cs#L47) | Cộng HP trong giới hạn. |

### [Mana.cs](../Assets/Scripts/Gameplay/Mana.cs)

Quản lý MP, hồi theo thời gian và TrySpend. Trong PvP giá trị hiển thị lấy từ máy chủ.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Awake`](../Assets/Scripts/Gameplay/Mana.cs#L17) | Khởi tạo mana. |
| [`ResetForBattle`](../Assets/Scripts/Gameplay/Mana.cs#L18) | Đặt chỉ số mana khi vào trận. |
| [`Start`](../Assets/Scripts/Gameplay/Mana.cs#L26) | Thông báo giá trị đầu. |
| [`Update`](../Assets/Scripts/Gameplay/Mana.cs#L28) | Hồi MP theo thời gian. |
| [`TrySpend`](../Assets/Scripts/Gameplay/Mana.cs#L35) | Chỉ trừ khi đủ chi phí và báo thành công. |
| [`Restore`](../Assets/Scripts/Gameplay/Mana.cs#L44) | Bù mana tới giới hạn. |
| [`Notify`](../Assets/Scripts/Gameplay/Mana.cs#L50) | Phát thay đổi cho giao diện. |

### [DamagePopup.cs](../Assets/Scripts/Gameplay/DamagePopup.cs)

Hiện số sát thương, hồi máu và chữ nổi tại tọa độ thế giới. Số hiển thị xuất phát từ lời gọi Spawn.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Spawn`](../Assets/Scripts/Gameplay/DamagePopup.cs#L14) | Sinh chữ sát thương tại vị trí trúng đòn. |
| [`Init`](../Assets/Scripts/Gameplay/DamagePopup.cs#L24) | Đặt trị số và kiểu hiển thị. |
| [`Update`](../Assets/Scripts/Gameplay/DamagePopup.cs#L37) | Cho chữ bay lên rồi biến mất. |

### [BattleSkin.cs](../Assets/Scripts/Gameplay/BattleSkin.cs)

Phần BattleHud tạo viền, thông báo, hộp hồi sinh và kết quả. Arrange đặt lại vị trí và callback của nút.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`OutlineArt`](../Assets/Scripts/Gameplay/BattleSkin.cs#L15) | Chuẩn bị viền đồ họa của HUD. |
| [`Panel`](../Assets/Scripts/Gameplay/BattleSkin.cs#L35) | Ghép nền và viền thành một bảng. |
| [`Gem`](../Assets/Scripts/Gameplay/BattleSkin.cs#L42) | Vẽ ô hình thoi trang trí. |
| [`Notify`](../Assets/Scripts/Gameplay/BattleSkin.cs#L49) | Hiện thông báo ngắn trên HUD. |
| [`Arrange`](../Assets/Scripts/Gameplay/BattleSkin.cs#L55) | Đặt lại vị trí, chữ và callback nút kết quả. |
| [`Revive`](../Assets/Scripts/Gameplay/BattleSkin.cs#L63) | Dựng lựa chọn hồi sinh khi bị hạ. |
| [`Result`](../Assets/Scripts/Gameplay/BattleSkin.cs#L70) | Hiển thị kết quả cùng các hành động tiếp theo. |

### [BattleSpellArt.cs](../Assets/Scripts/Gameplay/BattleSpellArt.cs)

Phần BattleSession tạo texture phép và hào quang theo biome, dọn tài nguyên khi hủy trận.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`CreateSpell`](../Assets/Scripts/Gameplay/BattleSpellArt.cs#L8) | Tạo sprite dùng cho hiệu ứng phép. |
| [`Orb`](../Assets/Scripts/Gameplay/BattleSpellArt.cs#L51) | Đặt khối hiệu ứng tròn theo vị trí và màu. |
| [`Erupt`](../Assets/Scripts/Gameplay/BattleSpellArt.cs#L59) | Tạo cụm mảnh nhô lên và rung màn hình. |
| [`Rise`](../Assets/Scripts/Gameplay/BattleSpellArt.cs#L73) | Diễn hoạt kích thước từng mảnh theo thời gian. |
| [`ReleaseArt`](../Assets/Scripts/Gameplay/BattleSpellArt.cs#L84) | Giải phóng phần đồ họa tạo lúc chạy. |

### [UIBar.cs](../Assets/Scripts/Gameplay/UIBar.cs)

Hiển thị chỉ số trên thanh UI. HUD tạo từ BattleHud có đường cập nhật riêng trong Refresh.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Start`](../Assets/Scripts/Gameplay/UIBar.cs#L19) | Gắn nguồn chỉ số cho thanh UI. |
| [`Set`](../Assets/Scripts/Gameplay/UIBar.cs#L36) | Đặt mức đích của thanh. |
| [`Update`](../Assets/Scripts/Gameplay/UIBar.cs#L42) | Cập nhật phần tô hiển thị. |
| [`OnDestroy`](../Assets/Scripts/Gameplay/UIBar.cs#L48) | Gỡ đăng ký khi hủy. |

### [WorldBar.cs](../Assets/Scripts/Gameplay/WorldBar.cs)

Tạo thanh máu trong thế giới phía trên nhân vật, bù tỉ lệ cha. Kiểm tra sorting và độ lệch khi thanh bị che.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Pixel`](../Assets/Scripts/Gameplay/WorldBar.cs#L19) | Tạo sprite nền đơn sắc. |
| [`Awake`](../Assets/Scripts/Gameplay/WorldBar.cs#L30) | Chuẩn bị thanh trên đầu nhân vật. |
| [`Start`](../Assets/Scripts/Gameplay/WorldBar.cs#L36) | Đăng ký nguồn máu và mana. |
| [`MakeBar`](../Assets/Scripts/Gameplay/WorldBar.cs#L61) | Tạo nền và lõi của một thanh. |
| [`NewSr`](../Assets/Scripts/Gameplay/WorldBar.cs#L73) | Tạo SpriteRenderer con. |
| [`OnHealth`](../Assets/Scripts/Gameplay/WorldBar.cs#L85) | Đổi độ dài theo HP. |
| [`OnMana`](../Assets/Scripts/Gameplay/WorldBar.cs#L93) | Đổi độ dài theo MP. |
| [`OnDestroy`](../Assets/Scripts/Gameplay/WorldBar.cs#L100) | Gỡ các sự kiện theo dõi. |

### [PauseMenu.cs](../Assets/Scripts/PauseMenu.cs)

Điều khiển menu tạm dừng riêng. Kiểm tra BattleHud.Pause khi sửa giao diện chiến đấu chính.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Pause`](../Assets/Scripts/PauseMenu.cs#L7) | Dừng thời gian và mở menu. |
| [`Resume`](../Assets/Scripts/PauseMenu.cs#L13) | Khôi phục thời gian chơi. |
| [`QuitToHub`](../Assets/Scripts/PauseMenu.cs#L19) | Thoát trận về menu. |

### [fighter.js](../monster-wars-api/src/services/fighter.js)

Tính stats từ loài, cấp, tiến hóa và trang bị. fighter trả bộ kỹ năng dùng khi mở trận.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`stats`](../monster-wars-api/src/services/fighter.js#L19) | Tính chỉ số chiến đấu từ loài, hình thái và phần cộng. |
| [`fighter`](../monster-wars-api/src/services/fighter.js#L30) | Ghép chỉ số, ngoại hình và kỹ năng thành dữ liệu trận, bỏ bonus đồ khi chuẩn hóa. |

### [depth.js](../monster-wars-api/src/services/depth.js)

Hệ số độ khó, tương khắc và điều kiện đổi ngoại hình.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`affinity`](../monster-wars-api/src/services/depth.js#L7) | Tra hệ số hệ tấn công so với hệ phòng thủ. |
| [`enemyStats`](../monster-wars-api/src/services/depth.js#L10) | Điều chỉnh thông số quái theo độ khó. |
| [`appearance`](../monster-wars-api/src/services/depth.js#L17) | Ghép lựa chọn ngoại hình, danh hiệu và mốc mở từ hồ sơ. |

## 04 · Phát triển nhân vật và phần thưởng

### [PetDetails.cs](../Assets/Scripts/Data/PetDetails.cs)

Hiện thuộc tính, chuyển chiêu và so sánh chỉ số trước và sau khi nâng.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`PetDamage`](../Assets/Scripts/Data/PetDetails.cs#L10) | Ước lượng sát thương theo loài thú. |
| [`SkillPower`](../Assets/Scripts/Data/PetDetails.cs#L13) | Tính lực chiêu theo cấp và hình thái để so sánh. |
| [`Timing`](../Assets/Scripts/Data/PetDetails.cs#L16) | Định dạng thời gian chiêu cho bảng thông tin. |
| [`RenderPetDetails`](../Assets/Scripts/Data/PetDetails.cs#L19) | Tổ chức các vùng thông tin của thú đang chọn. |
| [`DrawAttributes`](../Assets/Scripts/Data/PetDetails.cs#L38) | Vẽ bảng chỉ số như HP, MP và tốc độ. |
| [`Row`](../Assets/Scripts/Data/PetDetails.cs#L49) | Căn tên và giá trị một dòng trong bảng chỉ số. |
| [`DrawSkills`](../Assets/Scripts/Data/PetDetails.cs#L64) | Tạo các ô kỹ năng kèm nút chọn. |
| [`PreviewSkill`](../Assets/Scripts/Data/PetDetails.cs#L98) | So sánh cấp hiện tại với cấp kế và điều kiện nâng. |

### [PetSpriteCatalog.cs](../Assets/Scripts/Data/PetSpriteCatalog.cs)

Bảng liên kết mã thú với sprite. Kiểm tra asset MonsterWarsPetSpriteCatalog khi ảnh thú cơ bản bị thiếu.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Get`](../Assets/Scripts/Data/PetSpriteCatalog.cs#L10) | Tra ảnh theo mã thú cho phần xem trước. |

### [PetForms.cs](../Assets/Scripts/Gameplay/PetForms.cs)

Chọn sprite và mô tả nội tại theo mã thú và bậc tiến hóa. Đối chiếu PetForms.png khi thay hình.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Tint`](../Assets/Scripts/Gameplay/PetForms.cs#L7) | Chọn màu theo hình thái. |
| [`Element`](../Assets/Scripts/Gameplay/PetForms.cs#L8) | Tra hệ của thú. |
| [`Get`](../Assets/Scripts/Gameplay/PetForms.cs#L9) | Lấy sprite đúng loài và giai đoạn, xử lý riêng FrostCub. |
| [`Passive`](../Assets/Scripts/Gameplay/PetForms.cs#L25) | Diễn giải nội tại cho phần thông tin. |

### [FieldGuide.cs](../Assets/Scripts/Data/FieldGuide.cs)

Phần của ApiSceneController tạo Sổ tay, liên kết hai chế độ mới, shop, trang bị và hộp tiến hóa. revision bỏ kết quả của trang đã đóng.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Card`](../Assets/Scripts/Data/FieldGuide.cs#L38) | Tạo nền thẻ cho một vùng thông tin. |
| [`Note`](../Assets/Scripts/Data/FieldGuide.cs#L45) | Đặt nhãn chữ trong thẻ. |
| [`Chip`](../Assets/Scripts/Data/FieldGuide.cs#L55) | Tạo nút nhỏ và gắn hành động. |
| [`Picture`](../Assets/Scripts/Data/FieldGuide.cs#L66) | Hiện sprite theo kích thước ô. |
| [`MountBook`](../Assets/Scripts/Data/FieldGuide.cs#L72) | Gắn lối mở sổ tay vào menu. |
| [`CloseBook`](../Assets/Scripts/Data/FieldGuide.cs#L110) | Đóng sổ và dọn giao diện. |
| [`Header`](../Assets/Scripts/Data/FieldGuide.cs#L114) | Dựng tiêu đề và điều hướng trang. |
| [`ErrorPage`](../Assets/Scripts/Data/FieldGuide.cs#L129) | Hiện thông báo khi không lấy được dữ liệu. |
| [`ShowPage`](../Assets/Scripts/Data/FieldGuide.cs#L133) | Chọn nội dung trang cần mở. |
| [`ReadPage`](../Assets/Scripts/Data/FieldGuide.cs#L145) | Nạp dữ liệu bất đồng bộ và kiểm tra trang còn hiện hành. |
| [`MonsterArt`](../Assets/Scripts/Data/FieldGuide.cs#L151) | Tra hình minh họa theo loại quái. |
| [`BestiaryPage`](../Assets/Scripts/Data/FieldGuide.cs#L164) | Ghép hình, thông tin và tiến độ gặp quái. |
| [`GearPage`](../Assets/Scripts/Data/FieldGuide.cs#L181) | Liệt kê trang bị và chỉ số đang có. |
| [`EquipItem`](../Assets/Scripts/Data/FieldGuide.cs#L204) | Gửi lựa chọn mặc hoặc tháo rồi cập nhật trang. |
| [`Scores`](../Assets/Scripts/Data/FieldGuide.cs#L215) | Lấy điểm xếp hạng theo lựa chọn. |
| [`ScorePage`](../Assets/Scripts/Data/FieldGuide.cs#L228) | Hiển thị các hàng thứ hạng. |
| [`Badge`](../Assets/Scripts/Data/FieldGuide.cs#L247) | Tạo nhãn trạng thái nổi bật. |
| [`Daily`](../Assets/Scripts/Data/FieldGuide.cs#L256) | Lấy hoạt động theo kỳ và dựng trang. |
| [`CollectActivity`](../Assets/Scripts/Data/FieldGuide.cs#L301) | Gửi yêu cầu nhận thưởng hoạt động. |
| [`ClaimDay`](../Assets/Scripts/Data/FieldGuide.cs#L311) | Xử lý thao tác nhận mốc ngày. |
| [`PreviewForm`](../Assets/Scripts/Data/FieldGuide.cs#L321) | Xem trước hình thái tiến hóa. |
| [`Reveal`](../Assets/Scripts/Data/FieldGuide.cs#L339) | Trình diễn hình thái mở được. |
| [`ChangeForm`](../Assets/Scripts/Data/FieldGuide.cs#L347) | Gửi yêu cầu tiến hóa và cập nhật thú. |

### [ProgressionPanel.cs](../Assets/Scripts/Data/ProgressionPanel.cs)

Lựa chọn độ khó, skin, danh hiệu, hào quang và xác nhận cường hóa.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`DifficultyPage`](../Assets/Scripts/Data/ProgressionPanel.cs#L14) | Gắn lựa chọn độ khó trước khi vào trận. |
| [`Customize`](../Assets/Scripts/Data/ProgressionPanel.cs#L37) | Hiện các tùy chọn ngoại hình cùng điều kiện mở. |
| [`Choices`](../Assets/Scripts/Data/ProgressionPanel.cs#L41) | Tạo nhóm lựa chọn cho từng loại ngoại hình. |
| [`SaveLook`](../Assets/Scripts/Data/ProgressionPanel.cs#L58) | Gửi cấu hình ngoại hình để lưu. |
| [`EnhancePreview`](../Assets/Scripts/Data/ProgressionPanel.cs#L69) | So sánh chỉ số và giá nâng trang bị. |
| [`Enhance`](../Assets/Scripts/Data/ProgressionPanel.cs#L81) | Gửi yêu cầu cường hóa rồi làm mới dữ liệu. |

### [pets.js](../monster-wars-api/src/routes/pets.js)

Thú sở hữu và kỹ năng.

Gốc API dùng trong bảng là `/api/pets`.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`upgradeCost`](../monster-wars-api/src/routes/pets.js#L21) | Tính phí dựa trên cấp chiêu trước khi nâng. |
| [`shape`](../monster-wars-api/src/routes/pets.js#L23) | Chuyển dữ liệu thú sở hữu thành cấu trúc trả cho client. |
| [`loadOwned`](../monster-wars-api/src/routes/pets.js#L68) | Tra thú theo ID và chủ sở hữu để chặn sửa thú người khác. |
| [`GET /`](../monster-wars-api/src/routes/pets.js#L75) | Trả thú sở hữu, chỉ số và ID đang chọn. |
| [`GET /:id`](../monster-wars-api/src/routes/pets.js#L84) | Lấy chi tiết một UserPet. |
| [`PUT /selected`](../monster-wars-api/src/routes/pets.js#L89) | Lưu lựa chọn cho trận kế tiếp. |
| [`PATCH /:id`](../monster-wars-api/src/routes/pets.js#L95) | Đổi biệt danh thú. |
| [`POST /:id/evolve`](../monster-wars-api/src/routes/pets.js#L103) | Kiểm tra bậc, cấp và chi phí trước khi tiến hóa. |
| [`POST /:id/skills/:skillId/upgrade`](../monster-wars-api/src/routes/pets.js#L129) | Kiểm tra trần theo cấp thú, trừ vàng và đá rồi tăng cấp chiêu. |
| [`PUT /appearance`](../monster-wars-api/src/routes/pets.js#L161) | Kiểm tra mốc mở và ghi skin, danh hiệu, hào quang. |

### [pets.js](../monster-wars-api/src/services/pets.js)

Cấp thú, khởi tạo kỹ năng và áp EXP qua nhiều mốc.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`grantPet`](../monster-wars-api/src/services/pets.js#L8) | Thêm thú cho tài khoản cùng dữ liệu ban đầu. |
| [`addPetExp`](../monster-wars-api/src/services/pets.js#L23) | Cộng EXP và xử lý vượt nhiều mốc lên cấp. |

### [leveling.js](../monster-wars-api/src/utils/leveling.js)

Giới hạn cấp thú và kỹ năng, công thức EXP và tên bậc hạng.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`expToNext`](../monster-wars-api/src/utils/leveling.js#L5) | Tính lượng EXP cần để vượt cấp hiện tại. |
| [`rankLabel`](../monster-wars-api/src/utils/leveling.js#L10) | Chuyển điểm thành nhãn hạng. |

### [quests.js](../monster-wars-api/src/routes/quests.js)

Nhiệm vụ theo kỳ.

Gốc API dùng trong bảng là `/api/quests`.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`GET /`](../monster-wars-api/src/routes/quests.js#L17) | Trả nhiệm vụ của kỳ hiện tại và tiến độ. |
| [`POST /activity`](../monster-wars-api/src/routes/quests.js#L44) | Xử lý thưởng hoạt động theo loại được gửi. |
| [`POST /:id/claim`](../monster-wars-api/src/routes/quests.js#L49) | Xác nhận nhiệm vụ đã đủ điều kiện và trao quà. |

### [quests.js](../monster-wars-api/src/services/quests.js)

Ghi tiến độ theo objective, refId và kỳ. grantReward xử lý tiền và vật phẩm.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`trackQuest`](../monster-wars-api/src/services/quests.js#L12) | Cộng tiến độ theo sự kiện và kỳ nhiệm vụ. |
| [`grantReward`](../monster-wars-api/src/services/quests.js#L38) | Cấp tiền hoặc vật phẩm từ cấu hình thưởng. |

### [activities.js](../monster-wars-api/src/services/activities.js)

Điểm danh, boss tuần, luân phiên nhiệm vụ và giảm giá.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`rotation`](../monster-wars-api/src/services/activities.js#L15) | Băm khóa ngày để có lựa chọn ổn định trong ngày. |
| [`visibleQuest`](../monster-wars-api/src/services/activities.js#L18) | Xét mã nhiệm vụ có được hiển thị trong kỳ. |
| [`offerToday`](../monster-wars-api/src/services/activities.js#L21) | Chọn ưu đãi ứng với ngày hiện tại. |
| [`activities`](../monster-wars-api/src/services/activities.js#L25) | Tổng hợp trạng thái điểm danh và boss tuần. |
| [`claimActivity`](../monster-wars-api/src/services/activities.js#L44) | Xác minh kỳ, ghi nhận lần nhận và cấp thưởng. |

### [achievements.js](../monster-wars-api/src/routes/achievements.js)

Thành tựu dài hạn.

Gốc API dùng trong bảng là `/api/achievements`.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`GET /`](../monster-wars-api/src/routes/achievements.js#L14) | Đồng bộ chỉ số tích lũy và trả danh sách mốc. |
| [`POST /:id/claim`](../monster-wars-api/src/routes/achievements.js#L34) | Kiểm tra đã đạt và chưa nhận trước khi phát thưởng. |

### [achievements.js](../monster-wars-api/src/services/achievements.js)

Đối chiếu chỉ số thực tế với mục tiêu và cập nhật thành tựu người chơi.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`metricValues`](../monster-wars-api/src/services/achievements.js#L2) | Tổng hợp chỉ số thực tế cho các điều kiện thành tựu. |
| [`syncAchievements`](../monster-wars-api/src/services/achievements.js#L23) | Đối chiếu chỉ số và ghi tiến trình mốc cho tài khoản. |

### [bestiary.js](../monster-wars-api/src/routes/bestiary.js)

Sổ quái.

Gốc API dùng trong bảng là `/api/bestiary`.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`GET /`](../monster-wars-api/src/routes/bestiary.js#L10) | Ghép thông tin loài với nơi xuất hiện, đồ rơi và số lần hạ. |

### [period.js](../monster-wars-api/src/utils/period.js)

Tạo khóa kỳ nhiệm vụ theo mốc ngày hoặc tuần và độ lệch múi giờ.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`shifted`](../monster-wars-api/src/utils/period.js#L3) | Dịch thời điểm theo múi giờ cấu hình. |
| [`dailyKey`](../monster-wars-api/src/utils/period.js#L5) | Tạo khóa ngày để xác định kỳ nhận. |
| [`weeklyKey`](../monster-wars-api/src/utils/period.js#L10) | Tạo khóa tuần cho hoạt động tuần. |
| [`periodKey`](../monster-wars-api/src/utils/period.js#L20) | Chọn kiểu khóa theo chu kỳ của nhiệm vụ. |

### [currency.js](../monster-wars-api/src/services/currency.js)

Đổi số dư có điều kiện và ghi CurrencyLedger trong cùng giao dịch.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`changeCurrency`](../monster-wars-api/src/services/currency.js#L8) | Ghi thay đổi số dư và nhật ký CurrencyLedger trong giao dịch của bên gọi. |

### [inventory.js](../monster-wars-api/src/services/inventory.js)

Cộng có giới hạn maxStack, trừ khi đủ hàng và xóa dòng về 0.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`addItem`](../monster-wars-api/src/services/inventory.js#L4) | Thêm hoặc tăng số lượng vật phẩm của người dùng. |
| [`removeItem`](../monster-wars-api/src/services/inventory.js#L15) | Kiểm tra và trừ số lượng sở hữu trước khi hoàn tất thao tác. |

### [depth.js](../monster-wars-api/prisma/depth.js)

Đồng bộ thú băng, bốn kỹ năng, độ hiếm và mở khóa cho tài khoản đã thắng map 3.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`depth`](../monster-wars-api/prisma/depth.js#L6) | Tạo hoặc cập nhật Bạch Hổ Băng cùng dữ liệu mở rộng phát triển thú. |

### [progression.js](../monster-wars-api/prisma/progression.js)

Thiết lập dữ liệu tiến hóa và trang bị. Đối chiếu gear.js và PetForms khi thêm một bậc hay món đồ.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`progression`](../monster-wars-api/prisma/progression.js#L5) | Đồng bộ các hình thái tiến hóa và điều kiện phát triển. |

### [retention.js](../monster-wars-api/prisma/retention.js)

Đồng bộ nhiệm vụ, thành tựu cho cơ sở dữ liệu hiện có.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`retention`](../monster-wars-api/prisma/retention.js#L5) | Tạo nhiệm vụ và các mốc thưởng để theo dõi tiến trình chơi. |

## 05 · Công cụ Editor và các đường xử lý phụ

### [ApiSessionTools.cs](../Assets/Editor/ApiSessionTools.cs)

Xóa phiên API cục bộ trong Editor để thử lại đăng nhập. Không xóa tài khoản trên MySQL.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`ClearLocalApiSession`](../Assets/Editor/ApiSessionTools.cs#L8) | Xóa phiên API lưu trên máy để thử lại đăng nhập. Tài khoản trên server vẫn còn. |

### [BiomeMapBuilder.cs](../Assets/Editor/BiomeMapBuilder.cs)

Dựng địa hình sa mạc và tuyết theo chiều rộng rừng. Kiểm tra prefab, vị trí platform và collider sau khi chạy.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`BuildAll`](../Assets/Editor/BiomeMapBuilder.cs#L29) | Điều phối dựng các biome từ tài nguyên nguồn. |
| [`Folder`](../Assets/Editor/BiomeMapBuilder.cs#L57) | Tạo thư mục đích còn thiếu. |
| [`CopyArt`](../Assets/Editor/BiomeMapBuilder.cs#L63) | Chép ảnh vào vùng tài nguyên Unity. |
| [`BuildAssets`](../Assets/Editor/BiomeMapBuilder.cs#L71) | Chuẩn bị asset để đặt trong scene. |
| [`LargestComponent`](../Assets/Editor/BiomeMapBuilder.cs#L141) | Chọn vùng pixel liên thông lớn nhất để loại chi tiết rời. |
| [`BuildMap`](../Assets/Editor/BiomeMapBuilder.cs#L163) | Ghép nền, địa hình và điểm đánh dấu thành một map. |
| [`DesertLayout`](../Assets/Editor/BiomeMapBuilder.cs#L205) | Định vị các đoạn địa hình sa mạc. |
| [`SnowLayout`](../Assets/Editor/BiomeMapBuilder.cs#L225) | Định vị các đoạn địa hình băng tuyết. |
| [`Gap`](../Assets/Editor/BiomeMapBuilder.cs#L258) | Kiểm tra vị trí có nằm trong khoảng trống. |
| [`Rand`](../Assets/Editor/BiomeMapBuilder.cs#L259) | Sinh giá trị ngẫu nhiên cho bố cục. |
| [`Group`](../Assets/Editor/BiomeMapBuilder.cs#L260) | Tạo đối tượng cha gom các phần tử. |
| [`Marker`](../Assets/Editor/BiomeMapBuilder.cs#L261) | Đặt mốc theo tọa độ để runtime tra cứu. |
| [`Place`](../Assets/Editor/BiomeMapBuilder.cs#L262) | Đặt đối tượng đồ họa theo vị trí và tỷ lệ. |
| [`Platform`](../Assets/Editor/BiomeMapBuilder.cs#L270) | Tạo bệ đứng. |
| [`Pool`](../Assets/Editor/BiomeMapBuilder.cs#L276) | Tạo vùng trũng dạng hồ. |
| [`Stretch`](../Assets/Editor/BiomeMapBuilder.cs#L281) | Kéo hình theo kích thước cần phủ. |
| [`Wall`](../Assets/Editor/BiomeMapBuilder.cs#L292) | Tạo biên chặn di chuyển. |

### [ForestMapBuilder.cs](../Assets/Editor/ForestMapBuilder.cs)

Tách mảnh ảnh rừng, bố trí nền, nền đất và vật trang trí. Có thể ghi lại tài nguyên đã chỉnh tay.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Build`](../Assets/Editor/ForestMapBuilder.cs#L24) | Dựng lại rừng trong Editor. |
| [`Folder`](../Assets/Editor/ForestMapBuilder.cs#L185) | Đảm bảo tồn tại đường dẫn lưu asset. |
| [`Scan`](../Assets/Editor/ForestMapBuilder.cs#L191) | Quét tài nguyên nguồn làm đầu vào. |
| [`GetSpriteOutlines`](../Assets/Editor/ForestMapBuilder.cs#L220) | Đọc đường biên của sprite để tạo hình va chạm. |
| [`Outlines`](../Assets/Editor/ForestMapBuilder.cs#L226) | Tập hợp các đường bao. |
| [`Simplify`](../Assets/Editor/ForestMapBuilder.cs#L269) | Giảm số điểm đường bao để collider đơn giản hơn. |
| [`MakePrefab`](../Assets/Editor/ForestMapBuilder.cs#L281) | Lưu đối tượng mẫu thành prefab. |
| [`Group`](../Assets/Editor/ForestMapBuilder.cs#L308) | Gom đối tượng theo nhóm trong Hierarchy. |
| [`Rand`](../Assets/Editor/ForestMapBuilder.cs#L309) | Chọn giá trị ngẫu nhiên cho cảnh. |
| [`InGap`](../Assets/Editor/ForestMapBuilder.cs#L310) | Nhận diện khoảng trống cần tránh khi đặt vật thể. |
| [`Place`](../Assets/Editor/ForestMapBuilder.cs#L311) | Đặt bản thể vào scene. |
| [`Platform`](../Assets/Editor/ForestMapBuilder.cs#L316) | Tạo bệ và phần va chạm. |
| [`Stretch`](../Assets/Editor/ForestMapBuilder.cs#L321) | Co giãn ảnh phủ đoạn đất. |
| [`Marker`](../Assets/Editor/ForestMapBuilder.cs#L332) | Đặt mốc dùng khi chơi. |

### [ForestMapIntegration.cs](../Assets/Editor/ForestMapIntegration.cs)

Ghép rừng thiết kế với GamePlayMap1 đang có. Đối chiếu camera và điểm xuất phát sau khi ghép.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Integrate`](../Assets/Editor/ForestMapIntegration.cs#L14) | Ghép phần rừng với đối tượng gameplay. |
| [`Boundary`](../Assets/Editor/ForestMapIntegration.cs#L111) | Đặt biên vật lý giới hạn map. |

### [GamePlayMap1GameplaySetup.cs](../Assets/Editor/GamePlayMap1GameplaySetup.cs)

Thiết lập đối tượng gameplay cho bản đồ đầu. Kiểm tra thay đổi YAML trước khi giữ kết quả.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Apply`](../Assets/Editor/GamePlayMap1GameplaySetup.cs#L19) | Áp dụng cấu hình gameplay vào scene. |
| [`ConfigureSpawner`](../Assets/Editor/GamePlayMap1GameplaySetup.cs#L95) | Gán dữ liệu các đợt cho spawner cũ. |
| [`ConfigureManager`](../Assets/Editor/GamePlayMap1GameplaySetup.cs#L116) | Nối tham chiếu quản lý trận. |
| [`BindResultButtons`](../Assets/Editor/GamePlayMap1GameplaySetup.cs#L127) | Nối nút chơi lại và thoát trên màn kết quả. |
| [`FindTransform`](../Assets/Editor/GamePlayMap1GameplaySetup.cs#L146) | Tìm Transform trong phân cấp. |
| [`FindGameObject`](../Assets/Editor/GamePlayMap1GameplaySetup.cs#L153) | Tra GameObject để cấu hình. |
| [`FindDirectChild`](../Assets/Editor/GamePlayMap1GameplaySetup.cs#L159) | Chỉ tìm con trực tiếp để tránh lấy nhầm tên. |

### [MainMenuMapHitAreaSetup.cs](../Assets/Editor/MainMenuMapHitAreaSetup.cs)

Lưu vùng nhận click cho ba thẻ map. Dùng khi thay đổi kích thước hoặc vị trí thẻ.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`SaveMapClickAreas`](../Assets/Editor/MainMenuMapHitAreaSetup.cs#L11) | Lưu vùng nhận click trên bản đồ menu. |
| [`SetWalletPlaceholder`](../Assets/Editor/MainMenuMapHitAreaSetup.cs#L73) | Đặt nội dung ví tạm trong scene trước khi nạp hồ sơ. |

### [PetPrefabGenerator.cs](../Assets/Editor/PetPrefabGenerator.cs)

Sinh prefab trưng bày thú. Dùng riêng với đối tượng chiến đấu có điều khiển và vật lý.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`GenerateMissingOnProjectOpen`](../Assets/Editor/PetPrefabGenerator.cs#L8) | Kiểm tra prefab còn thiếu khi mở Editor. |
| [`Generate`](../Assets/Editor/PetPrefabGenerator.cs#L21) | Tạo prefab thú từ dữ liệu đầu vào. |

### [BeamEffect.cs](../Assets/Scripts/Core/BeamEffect.cs)

Điều khiển hiệu ứng dạng tia theo hướng tung chiêu. Trong BattleSession, script trên bản sao hiệu ứng bị tắt khi tái sử dụng hình ảnh.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Start`](../Assets/Scripts/Core/BeamEffect.cs#L21) | Khởi tạo tia khi hiệu ứng xuất hiện. |
| [`LateUpdate`](../Assets/Scripts/Core/BeamEffect.cs#L38) | Cập nhật tia sau chuyển động trong frame. |

### [PlayerSkills.cs](../Assets/Scripts/Core/PlayerSkills.cs)

Bộ Skill cũ chứa effectPrefab, spawnPoint, Animator và hồi chiêu. Khi sửa phím H J K L của bản build, xem SkillManager và BattleHud.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Awake`](../Assets/Scripts/Core/PlayerSkills.cs#L24) | Lấy các component để thi triển chiêu. |
| [`Update`](../Assets/Scripts/Core/PlayerSkills.cs#L30) | Đọc thao tác dùng kỹ năng của bộ điều khiển này. |
| [`UseSkill`](../Assets/Scripts/Core/PlayerSkills.cs#L47) | Chọn kỹ năng và sinh hiệu ứng. |
| [`GetAimDirection`](../Assets/Scripts/Core/PlayerSkills.cs#L86) | Tính hướng ngắm theo mục tiêu hoặc hướng mặc định. |
| [`FindNearestEnemy`](../Assets/Scripts/Core/PlayerSkills.cs#L97) | Duyệt ứng viên để tìm mục tiêu gần nhất. |

### [SkillEffect.cs](../Assets/Scripts/Core/SkillEffect.cs)

Hành vi gốc của prefab kỹ năng. BattleSession.Release tự xử lý trúng đòn, tránh tính sát thương lần thứ hai ở prefab.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Launch`](../Assets/Scripts/Core/SkillEffect.cs#L15) | Gán hướng và dữ liệu khi phóng hiệu ứng. |
| [`Start`](../Assets/Scripts/Core/SkillEffect.cs#L20) | Khởi tạo vòng đời hiệu ứng. |
| [`Update`](../Assets/Scripts/Core/SkillEffect.cs#L22) | Cập nhật chuyển động theo thời gian. |
| [`OnTriggerEnter2D`](../Assets/Scripts/Core/SkillEffect.cs#L27) | Nhận trigger 2D để xử lý mục tiêu chạm hiệu ứng. |

### [EnemySpawner.cs](../Assets/Scripts/Gameplay/EnemySpawner.cs)

Bộ sinh địch độc lập. BattleSession.Awake vô hiệu hóa bộ này để tránh sinh trùng với Waves.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Start`](../Assets/Scripts/Gameplay/EnemySpawner.cs#L23) | Khởi động spawner độc lập. |
| [`Run`](../Assets/Scripts/Gameplay/EnemySpawner.cs#L29) | Lặp các lượt sinh theo cấu hình. |
| [`SpawnOne`](../Assets/Scripts/Gameplay/EnemySpawner.cs#L39) | Tạo một quái tại điểm sinh. |
| [`OnDrawGizmosSelected`](../Assets/Scripts/Gameplay/EnemySpawner.cs#L59) | Hiện mốc sinh trong Editor. |

### [GameManager.cs](../Assets/Scripts/Gameplay/GameManager.cs)

Luồng quản lý thắng thua cũ. Trong trận dùng BattleSession, component này bị vô hiệu hóa khi khởi tạo.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Start`](../Assets/Scripts/Gameplay/GameManager.cs#L15) | Khởi tạo bộ quản lý lượt cũ. |
| [`OnDisable`](../Assets/Scripts/Gameplay/GameManager.cs#L23) | Dọn khi component bị tắt. |
| [`Update`](../Assets/Scripts/Gameplay/GameManager.cs#L29) | Theo dõi điều kiện kết thúc. |
| [`GameOver`](../Assets/Scripts/Gameplay/GameManager.cs#L41) | Hiện thua. |
| [`Win`](../Assets/Scripts/Gameplay/GameManager.cs#L42) | Hiện thắng. |
| [`Restart`](../Assets/Scripts/Gameplay/GameManager.cs#L44) | Tải lại màn. |
| [`ReturnToHub`](../Assets/Scripts/Gameplay/GameManager.cs#L50) | Trở về menu. |

### [GameplayDoctor.cs](../Assets/Scripts/Gameplay/GameplayDoctor.cs)

Tiện ích chẩn đoán trong debug build. Kiểm tra tag Player, collider và ghi trạng thái ra Console.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Start`](../Assets/Scripts/Gameplay/GameplayDoctor.cs#L10) | Bắt đầu kiểm tra cấu hình scene. |
| [`Check`](../Assets/Scripts/Gameplay/GameplayDoctor.cs#L18) | Rà các thành phần cần cho gameplay. |
| [`SkillManagerUsesMana`](../Assets/Scripts/Gameplay/GameplayDoctor.cs#L52) | Kiểm tra bộ kỹ năng có dùng mana. |
| [`Report`](../Assets/Scripts/Gameplay/GameplayDoctor.cs#L54) | Xuất kết quả chẩn đoán. |

### [ForestPlayerController.cs](../Assets/Scripts/Player/ForestPlayerController.cs)

Điều khiển nhân vật thử nghiệm trong rừng. Phân biệt với PlayerController2D trên Player của trận chính.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Awake`](../Assets/Scripts/Player/ForestPlayerController.cs#L35) | Lấy component của nhân vật rừng. |
| [`Start`](../Assets/Scripts/Player/ForestPlayerController.cs#L46) | Thiết lập trạng thái đầu. |
| [`Update`](../Assets/Scripts/Player/ForestPlayerController.cs#L52) | Đọc thao tác theo frame. |
| [`FixedUpdate`](../Assets/Scripts/Player/ForestPlayerController.cs#L88) | Áp chuyển động ở bước vật lý. |
| [`Respawn`](../Assets/Scripts/Player/ForestPlayerController.cs#L119) | Đưa nhân vật về vị trí hồi sinh. |
| [`OnDisable`](../Assets/Scripts/Player/ForestPlayerController.cs#L131) | Dừng xử lý khi bị tắt. |
| [`OnApplicationFocus`](../Assets/Scripts/Player/ForestPlayerController.cs#L138) | Xử lý mất tiêu điểm để tránh giữ lệnh. |

## API nền và khởi tạo dữ liệu

### [app.js](../monster-wars-api/src/app.js)

Lắp middleware, /health và tiền tố các router. Định dạng JSON cho BigInt và đặt handler lỗi ở cuối.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`createApp`](../monster-wars-api/src/app.js#L19) | Tạo Express app, gắn middleware, các router và bộ xử lý lỗi cuối. |

### [server.js](../monster-wars-api/src/server.js)

Tạo HTTP server, lắng nghe port và ngắt Prisma khi nhận tín hiệu dừng.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`shutdown`](../monster-wars-api/src/server.js#L12) | Dừng dịch vụ và giải phóng kết nối database khi tiến trình kết thúc. |

### [config.js](../monster-wars-api/src/config.js)

Chuyển biến môi trường thành cấu hình dùng trong tiến trình. Đọc lại sau khi khởi động lại.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`required`](../monster-wars-api/src/config.js#L3) | Kiểm tra biến môi trường bắt buộc, báo lỗi sớm khi thiếu. |

### [db.js](../monster-wars-api/src/db.js)

Cung cấp Prisma Client dùng chung cho truy vấn và transaction.

### [auth.js](../monster-wars-api/src/middleware/auth.js)

Kiểm tra Bearer token, gắn id và role lên req.user. requireAdmin kiểm tra vai trò.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`requireAuth`](../monster-wars-api/src/middleware/auth.js#L5) | Đọc bearer token và gắn người dùng đã xác thực vào request. |
| [`requireAdmin`](../monster-wars-api/src/middleware/auth.js#L18) | Chặn thao tác cần quyền quản trị khi vai trò không phù hợp. |

### [error.js](../monster-wars-api/src/middleware/error.js)

Chuyển lỗi thành HTTP và JSON. Xem khi Unity báo lỗi kiểm tra đầu vào hoặc đường dẫn.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`notFoundHandler`](../monster-wars-api/src/middleware/error.js#L5) | Trả lỗi cho URL không khớp route. |
| [`errorHandler`](../monster-wars-api/src/middleware/error.js#L9) | Chuẩn hóa ngoại lệ thành mã HTTP và nội dung JSON cho Unity. |

### [validate.js](../monster-wars-api/src/middleware/validate.js)

Chạy schema Zod trên dữ liệu yêu cầu và dùng kết quả đã parse.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`validate`](../monster-wars-api/src/middleware/validate.js#L1) | Kiểm tra cấu trúc dữ liệu theo schema trước khi chạy handler. |

### [asyncHandler.js](../monster-wars-api/src/utils/asyncHandler.js)

Đưa lỗi bất đồng bộ từ router về middleware xử lý lỗi.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`asyncHandler`](../monster-wars-api/src/utils/asyncHandler.js#L1) | Chuyển lỗi promise từ handler bất đồng bộ sang middleware lỗi Express. |

### [httpError.js](../monster-wars-api/src/utils/httpError.js)

Định nghĩa HttpError cùng các hàm tạo lỗi có mã HTTP.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`badRequest`](../monster-wars-api/src/utils/httpError.js#L8) | Tạo lỗi đầu vào không hợp lệ 400. |
| [`unauthorized`](../monster-wars-api/src/utils/httpError.js#L9) | Báo thiếu hoặc sai xác thực 401. |
| [`forbidden`](../monster-wars-api/src/utils/httpError.js#L10) | Báo thiếu quyền 403. |
| [`notFound`](../monster-wars-api/src/utils/httpError.js#L11) | Báo không tìm thấy đối tượng 404. |
| [`conflict`](../monster-wars-api/src/utils/httpError.js#L12) | Báo trạng thái xung đột 409. |

### [ids.js](../monster-wars-api/src/utils/ids.js)

Parse và kiểm tra id kiểu số nguyên hoặc BigInt trước truy vấn.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`parseBigId`](../monster-wars-api/src/utils/ids.js#L4) | Đọc ID kiểu BigInt để truy vấn bản ghi lớn. |
| [`parseIntId`](../monster-wars-api/src/utils/ids.js#L8) | Kiểm tra và chuyển ID số nguyên. |

### [seed.js](../monster-wars-api/prisma/seed.js)

Nạp danh mục ban đầu, nhiệm vụ và thành tựu. Cuối hàm gọi combat và progression, có thể ghi lại giá trị đang dùng.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`main`](../monster-wars-api/prisma/seed.js#L10) | Khởi tạo danh mục gốc và gọi các bước seed phụ thuộc theo thứ tự. |
