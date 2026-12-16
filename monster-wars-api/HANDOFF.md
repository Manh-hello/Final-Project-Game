# Bàn giao tích hợp Unity – Monster Wars API

## Đã cập nhật

- `MonsterWarsApiClient` gọi REST bằng `Authorization: Bearer <accessToken>`, đăng nhập/đăng ký và lưu token.
- Màn đăng ký cho chọn Dragon, Wolf hoặc CarnivorousPlant; gửi `starterPetCode`. LoadingScene kiểm tra access token đã lưu qua `/api/me`, xóa token hết hạn và mở đăng nhập/đăng ký. Seed đánh dấu cả ba là thú khởi đầu hợp lệ và backend chỉ cấp thú đã chọn.
- Tài khoản mới được seed một lượng vật phẩm để thử kho đồ. `/api/inventory/use` hỗ trợ `grant_exp`; hồi HP/mana chỉ dùng trong trận theo API.
- Các scene Profile, Player, Quest, Achievement và Inventory tải lần lượt `/api/me`, `/api/pets`, `/api/quests`, `/api/achievements` và `/api/inventory`.
- Bố cục mới không còn vẽ panel IMGUI che game. Profile cập nhật text trong các ô hiện hữu; thú đặt chữ và vùng bấm trên danh sách trong BGPlayer; quest/thành tựu dùng các hàng `AchRow1–5`; vật phẩm dùng ô lưới và vùng chi tiết/dùng đã vẽ trong BGBag. Các nút back, trang, chọn thú, nhận thưởng, lọc loại và dùng XP crystal được nối.
- Các nền được ánh xạ vào scene: BGPlayer, BGProfile, BGAchievement (Quest và Achievement), BGBag, BGMain và BGFlash.
- Nút bánh răng ở MainMenu mở panel cài đặt trong khung trống bên phải của BGMain; panel có bật/tắt âm thanh, đóng panel và đăng xuất. Đăng xuất xóa access/refresh token cùng username cục bộ, gọi `/api/auth/logout` để thu hồi refresh token rồi trở về LoadingScene.
- Thêm xử lý token hết hạn, công cụ Editor `Monster Wars > Clear local API session`, serialize Prisma BigInt thành giá trị JSON an toàn, và ba prefab thú Dragon/Wolf/CarnivorousPlant.

## Chạy cục bộ

Client Unity cấu hình `http://localhost:3000`. Trạng thái lần kiểm tra gần nhất (2026-12-16): cổng 3000 không có tiến trình lắng nghe; người dùng đang tự chạy lại API.

Khởi tạo schema và dữ liệu sau khi MySQL hoạt động:

```powershell
npm run db:push
npm run db:seed
```

## Kiểm tra

- `dotnet build Assembly-CSharp.csproj --no-restore -v:q`: 0 lỗi, 107 cảnh báo cũ về DTO chưa khởi tạo/serialized fields và API Unity obsolete.
- `npm run db:seed`: thành công (`Seed xong.`), sau khi XAMPP MySQL hoạt động trên cổng 3306.
- API `GET /health`: `200`, `{ "status": "ok" }`.
- Đăng ký tài khoản thử với `starterPetCode: "Wolf"`, sau đó gọi `/api/me`, `/api/pets`, `/api/quests`, `/api/achievements` và `/api/inventory`: đều thành công. Tài khoản chỉ nhận 1 thú Wolf, kỹ năng Phong Trảm; có 5 nhiệm vụ (nhiệm vụ tinh thể đầu tiên hoàn thành), 6 thành tựu (thành tựu thú đầu tiên mở khóa), và 5 loại vật phẩm khởi đầu gồm bùa trang bị. Hồ sơ trả rank Đồng III, level 1 và đủ các trường thống kê cho ProfileScene.
- Tài khoản kiểm thử `seedcheck_006f1ea5` còn trong database để tiện đăng nhập kiểm tra UI.
- API đăng xuất: `/api/auth/logout` trả `204`; dùng lại refresh token sau đăng xuất trả `401`.
- Unity Play Mode: bánh răng mở panel trong khung BGMain; bấm Đăng xuất chuyển sang LoadingScene và hiện form đăng nhập/đăng ký.
- Prisma Client đã generate; `npx prisma validate` và `node --check prisma/seed.js`, `src/routes/me.js`, `src/services/player.js` đều qua.

## Cần làm tiếp

1. Kiểm tra màn hình ở độ phân giải build thực tế; Unity Game View trong phiên này đang thu về 0.53x.
2. Xem lại độ tách biệt của nút kỹ năng ở góc dưới phải khi hiệu ứng chiến đấu chạy; không thêm khung nền mới.
3. Có thể chạy lại đăng ký mới trực tiếp từ Unity để xác nhận trọn luồng chọn thú; phiên này xác nhận đăng nhập, tải dữ liệu và thao tác túi đồ bằng tài khoản hiện có.

## Rà soát Play và API — 2026-12-16

- API đã có tiến trình lắng nghe cổng 3000. Thử mở thêm `npm run dev` trả `EADDRINUSE`; health check ngoài sandbox trả `200 {"status":"ok"}`. Không cần chạy seed lại trong lượt này.
- Đăng nhập từ LoadingScene trong Unity thành công với tài khoản test `scenecheck_f36629`. MainMenu nhận đúng tên, ví/thú Sói; Profile nhận các trường thống kê từ `/api/me`.
- Sửa `ApiSceneController.RenderPetList()` để cập nhật trực tiếp các `NameText`, `LevelText`, `AvatarImage` và nút của prefab `PetRow`. API trả một thú Sói thì chỉ hàng đó có ảnh/chữ; bốn slot còn lại giữ nguyên khung đã vẽ trong BGPlayer nhưng không còn nội dung thú mẫu. Ảnh kỹ năng và thú trên Profile cũng khớp với Sói đang chọn.
- Kiểm thử trong Unity: mở Profile, Player, Inventory, Quest và Achievement; trang thành tựu chuyển được 1/2 → 2/2. Nhiệm vụ/thành tựu đã nhận hiển thị trạng thái tương ứng. Dùng tinh thể kinh nghiệm làm API giảm tồn kho và nạp lại lưới; sửa render để nút Dùng bị vô hiệu hóa và bỏ listener cũ trước khi chọn vật phẩm tiếp theo.
- MainMenu Settings/logout đã được xác nhận ở phiên Play trước; phiên này cũng xác nhận token hết hạn dẫn trở lại LoadingScene. Form đăng nhập/đăng ký đặt chữ trên khoảng trời của BGFlash, không phủ nền bằng panel mới.
- `dotnet build Assembly-CSharp.csproj --no-restore -v:q`: 0 lỗi, 107 cảnh báo serialization/API obsolete hiện có. `git diff --check` sạch (còn cảnh báo chuyển LF/CRLF).
- Unity Console có cảnh báo `Account API did not become accessible within 30 seconds`; chuỗi này không nằm trong `Assets/Scripts`/`Assets/Editor`. API game localhost vẫn đăng nhập và trả dữ liệu được trong Play, nên ghi nhận đây là cảnh báo dịch vụ Account của Editor, không phải phản hồi lỗi từ Monster Wars API.
- Tài khoản kiểm thử còn trong database; trong phiên Play đã dùng hết các tinh thể kinh nghiệm còn lại của tài khoản đó. Không lưu mật khẩu trong ghi chú này.

## Sửa ví và chọn map — 2026-12-16

- Thêm ba `Button` trong suốt `MapCardHitArea1–3` dưới `MainCanvas` của MainMenu. Chúng được lưu trong scene; `MainMenuMapSelector` chỉ bind sự kiện khi Play, không tạo hit area lúc chạy. Bấm từng thẻ trong Game view cập nhật `NameMap`/`InfomationMap` và lưu lựa chọn để nút Khám Phá dùng đúng map.
- MainMenu hiển thị số ví từ `/api/me`, dùng cache giữa các scene và làm mới cache sau khi nhận thưởng nhiệm vụ/thành tựu hoặc tiến hóa thú. Đăng xuất xóa cache coin/gem; khi không có access token, ví hiện `--` thay cho số mẫu trong scene.
- `/api/me` trả `gold` và `totalExp` thành chuỗi thập phân; `ApiSceneController` parse `gold` 64-bit và lưu cache dưới dạng chuỗi để tránh mất độ chính xác.
- MainMenu thử tải lại `/api/me` mỗi 10 giây khi request thất bại; LoadingScene chỉ xóa token/cache khi API trả 401/403, còn lỗi kết nối giữ phiên đã lưu để dùng tiếp khi backend tạm dừng.
- Unity Play Mode: đã bấm thẻ Rừng nguyên sinh, Sa mạc tử địa và Băng nguyên; tên, mô tả và lựa chọn thay đổi đúng. Game view hiện đang ở Play mode.
- Play Mode từ LoadingScene khi API tắt: phiên đã lưu được giữ lại và tự vào MainMenu; ví hiện `--` khi chưa có cache, thay vì hiện số mẫu `1250/35`.
- `node --check src/routes/me.js` qua. `npm test` không có script trong `package.json`. Cổng 3000 không lắng nghe nên chưa xác nhận được health check hoặc cập nhật số coin/gem trực tiếp từ API trong lượt này.
- Khi API được bật lại, MainMenu đang mở sẽ thử lại `/api/me` mỗi 10 giây; sau đó kiểm tra claim reward và chuyển scene với tài khoản đang dùng.

## Kiểm kê lỗi nền — 2026-12-16

- Bắt đầu Play từ LoadingScene: form đăng nhập hiện ở giữa màn hình và đọc được. API health check thất bại (kết nối `127.0.0.1:3000` bị từ chối), nên không thể đăng nhập hoặc tiếp tục luồng runtime qua MainMenu/Profile/Player/Inventory/Quest/Achievement trong lượt audit này. Không thay đổi code.
- Thử khởi động API theo yêu cầu: `npm run dev` in dòng khởi động nhưng tiến trình không còn sau khi lệnh trả quyền điều khiển; lần chạy `node src/server.js` tiếp theo báo `EADDRINUSE`, trong khi `GET /health` vẫn bị từ chối từ workspace. Dừng các lần khởi động tiếp theo theo quy tắc không chạy instance thứ hai khi cổng đã bận.
- Unity Console tại thời điểm mở form không có Error/Exception mới. Log cũ có timeout khi thu hồi refresh token lúc API tắt và lỗi kết nối dịch vụ Account của Unity; phân biệt với lỗi API gameplay chưa chạy.
- Các điểm cần kiểm chứng khi API hoạt động: `/api/me` cho ví và tiến độ cấp tài khoản; `GET /api/maps` cho dữ liệu/khóa map; `/api/pets` cho EXP/cấp thú. Source hiện vẫn hardcode tên/mô tả map, và DTO `ApiSceneController` chưa nhận `expIntoLevel`/`expToNext` của hồ sơ hoặc `expToNext` của thú.
- Giai đoạn 1 chưa nối `GameManager`/`EnemyAI`/`EnemySpawner` với `/api/sessions/start` và `/api/sessions/:id/finish`; phần thắng/thua hiện chỉ đổi panel cục bộ. Chưa kiểm chứng thưởng, session, hồi quy scene hoặc dữ liệu server vì API không hoạt động.
- Bước tiếp theo: bật API, hoàn tất bảng lỗi runtime và duyệt thứ tự ưu tiên trước khi sửa.

## Cache hồ sơ, chọn map và nút nhiệm vụ — 2026-12-16

- `MonsterWarsApiClient` cache JSON của `/api/me`, `/api/pets`, `/api/maps`, `/api/quests`, `/api/achievements`, `/api/inventory` trong `PlayerPrefs`; đăng nhập tài khoản mới và đăng xuất xóa cache cũ. MainMenu nạp hồ sơ/thú/map và prefetch nhiệm vụ, thành tựu, túi đồ; các scene đọc cache trước khi làm mới API. Ví có thể phục hồi từ cache `/api/me`; giá trị vàng parse lỗi có cảnh báo rõ, lỗi request không còn tự logout chỉ vì thông báo chứa chữ `token`.
- `MainMenuMapSelector` tìm `NameMap` và `InfomationMap` bên trong `MapInfoGroup`, hiển thị tên, độ nguy hiểm, quái, thưởng, mở khóa và kỷ lục từ `/api/maps`; lựa chọn map được gửi bằng `PATCH /api/me {lastMapId}` và khôi phục theo hồ sơ. Thẻ map vẫn dùng hit area hiện có.
- Nút nhận thưởng hiện dùng ảnh nền gradient xanh tím sáng `Assets/Resources/ClaimButtonBackground.png`; không thêm panel/khung. Sáu background được gửi đã có sẵn và đang gán đúng: MainMenu, Profile, Player, Inventory, Quest/Achievement và Loading.
- Tái hiện trước sửa trong Unity Play: ví hiện `0/0`, đi qua PlayerScene rồi về MainMenu thành `--`; Console không có lỗi. Chọn thẻ Sa mạc cập nhật tên và thông tin ở phiên hiện tại, nên lỗi không tái hiện ở bước đó. Sau sửa, MainMenu hiển thị trạng thái đăng nhập trong `MapInfoGroup`; qua PlayerScene rồi quay lại vẫn giữ `--` khi chưa có phiên đăng nhập.
- `dotnet restore` và `dotnet build Assembly-CSharp.csproj --no-restore -t:Rebuild -v:q`: thành công, 0 lỗi; 119 cảnh báo tổng thể trên các API obsolete và DTO/UI serialization đang có. Không có cảnh báo mới từ `MainMenuMapSelector` hoặc `MonsterWarsApiClient`. Unity Play từ MainMenu: Console 0 error/0 warning sau khi xóa log cũ; LoadingScene và chuyển MainMenu/PlayerScene chạy được khi API tắt.
- API không chạy theo yêu cầu dừng trước đó: `GET http://127.0.0.1:3000/health` timeout và cổng 3000 đang trống. Vì vậy chưa kiểm chứng login thật, dữ liệu server sau cache, `/api/maps`/PATCH, nút claim trên dữ liệu Quest, và hồi quy các scene có xác thực. Không chạy thêm `npm run dev`. Chưa commit các thay đổi cho tới khi hoàn tất Play test với API hoạt động.

## Cập nhật smoke test API — 2026-12-16

- Sau khi người dùng dừng API, xác nhận cổng 3000 trống rồi chạy `npm run dev` trên cổng 3000. Tiến trình hiện vẫn hoạt động; `/health` trả `200 {"status":"ok"}`.
- Smoke test bằng tài khoản kiểm thử ngẫu nhiên: đăng ký `201`, đăng nhập `200`, sáu API `/api/me`, `/api/maps`, `/api/pets`, `/api/quests`, `/api/achievements`, `/api/inventory` đều thành công. Hồ sơ mới trả ví `0/0`, 3 map, 1 thú, 5 nhiệm vụ, 6 thành tựu và 5 loại vật phẩm.
- `PATCH /api/me {lastMapId: 1}` và GET `/api/me` tiếp theo xác nhận `lastMapId` vẫn là `1`. Không lưu thông tin đăng nhập hay token; bản ghi kiểm thử nằm trong database.
- Unity compile thành công và Play Mode offline đã kiểm tra chuyển MainMenu → Player → MainMenu. Chưa kiểm tra đăng nhập/cache bằng API thật trong Unity hoặc nút claim với dữ liệu backend; bước đó cần đăng nhập thủ công trong Unity.

## Sửa binding ví khi quay lại MainMenu — 2026-12-16

- Nguyên nhân: `ApiSceneController` nạp dữ liệu ngay trong `sceneLoaded`, cùng lúc `UIScreenManager` còn đang tắt các screen trong `Awake`; `GameObject.Find` không thấy `CoinText`/`GemText`. Callback API trả về thành công nên không thử lại sau khi Hub hiện.
- Sửa `OnScene` để chờ frame kế tiếp trước khi tải/bind dữ liệu, đồng thời bỏ các trace tạm. Không đổi API backend hay thêm panel.
- Build `Assembly-CSharp.csproj` thành công, 0 lỗi và 119 cảnh báo có sẵn về DTO/serialization và API obsolete. `git diff --check` sạch, chỉ còn nhắc chuyển line ending LF/CRLF.
- API đã chạy tại localhost:3000; health check trả `200 {"status":"ok"}`. Play test bắt đầu ở `LoadingScene`, đăng nhập bằng tài khoản kiểm thử được người dùng cung cấp, đi tới MainMenu → PlayerScene → quay lại MainMenu: số coin/gem giữ `0/0`, tên hồ sơ và thú Sói vẫn đúng. Chọn thẻ Sa mạc cập nhật `MapInfoGroup` thành Sa mạc tử địa, trạng thái CHƯA MỞ, Slime ×10 và thưởng 120 EXP/250 vàng.
- Unity Console không có Error/Exception hoặc Warning mới trong lượt Play test. Đã dừng Play Mode; Editor đang ở `LoadingScene`. Chưa kiểm thử luồng session/thắng-thua trong trận hoặc xác minh PATCH map cho lựa chọn Sa mạc trên server.

## Sửa nút Khám Phá và scene loading map — 2026-12-16

- Tái hiện từ LoadingScene: bấm Khám Phá chuyển sang `LoadingMap1Scene` nhưng dừng tại đó; Console báo `NullReferenceException` trong `LoadingScreen.ApplyMode()` vì scene loading map không có `authPanel` và các field của form đăng nhập.
- `LoadingScreen` nay chỉ cấu hình form khi scene có `authPanel`; nếu scene loading map không có phiên hợp lệ thì chuyển sang `LoadingScene` để đăng nhập. `MainMenuMapSelector` định tuyến map 1/2/3 lần lượt qua `LoadingMap1Scene`, `LoadingMap2Scene`, `LoadingMap3Scene`; hai scene mới đã được thêm vào Build Settings.
- Build C#: 0 lỗi, 119 cảnh báo serialization/API obsolete hiện có. API `/health`: 200.
- Play test từ LoadingScene: MainMenu → bấm Khám Phá map 1 → LoadingMap1Scene → GamePlayMap1; thành công. Console sau khi xóa lỗi tái hiện: 0 Error, 0 Warning. Editor đã dừng Play Mode và quay lại LoadingScene.
- Chưa Play test map 2/3 vì chúng đang khóa trên tài khoản test; cần mở khóa qua trận map 1/session API trước. Giai đoạn 1 session start/finish vẫn chưa được nối.

## Làm rõ định tuyến Khám Phá theo map — 2026-12-16

- `MainMenuMapSelector.ExploreSelectedMap()` dùng `if/else` tường minh: `GamePlayMap1` → `LoadingMap1Scene` → `GamePlayMap1`, `GamePlayMap2` → `LoadingMap2Scene` → `GamePlayMap2`, `GamePlayMap3` → `LoadingMap3Scene` → `GamePlayMap3`. Không phụ thuộc trường `loadingScene` đang để `null` trong seed cho map 2/3.
- Giữ kiểm tra `progress.isUnlocked` trước khi chuyển scene theo quy tắc khóa map; MapInfo báo cách mở map và nút Khám Phá bị vô hiệu hóa khi chưa mở. Bỏ tô màu trực tiếp lên ảnh nút để giữ hình nền của scene.
- Build `Assembly-CSharp.csproj --no-restore -t:Rebuild`: 0 lỗi, 119 cảnh báo cũ (DTO serialization/API obsolete). `git diff --check` sạch, chỉ còn thông báo line ending LF/CRLF.
- Play test sau chỉnh sửa, bắt đầu ở `LoadingScene`: vào MainMenu → Khám Phá Rừng nguyên sinh → `LoadingMap1Scene` → `GamePlayMap1`; Console không có Error/Warning mới. Editor đã dừng Play Mode và trở về `LoadingScene`.
- Không thể xác minh route map 2/3 trong Play vì dữ liệu tiến trình hiện khóa chúng; không bỏ qua khóa để giả lập mở. API `/health` timeout; khi thử `npm run dev`, Node báo `EADDRINUSE` nên dừng nodemon do phiên này mở và không chạy thêm instance. Chưa xác định được tiến trình đang giữ cổng 3000.
- Việc còn lại: khôi phục API cổng 3000, mở khóa map 2/3 qua trận/session thật rồi Play test từng cặp loading/gameplay. Giai đoạn nối session start/finish vẫn chưa hoàn thành.

## Chuyển gameplay vào GamePlayMap1 — 2026-12-16

- Nguyên nhân: `GamePlayMap1` trước đó chỉ có điều khiển và skill; `GameManager`, `EnemySpawner`, `Health`, `Mana`, tag `Player`, HUD máu/mana và màn kết quả nằm ở `GameLogicTest`. Map thật vì thế không có quái hay điều kiện thắng/thua.
- Tạo lệnh Editor `Monster Wars > Gameplay > Set up GamePlayMap1` trong `Assets/Editor/GamePlayMap1GameplaySetup.cs`. Lệnh chép các HUD/màn kết quả hiện có sang `GameCanvas`, gắn `Health`/`Mana` và tag `Player`, cấu hình `GameplaySystems` với `Enemy_Slime` (10 con, tối đa 4 cùng lúc; khớp seed map 1), rồi nối `GameManager` với người chơi, spawner và panel. Giữ `GameLogicTest` nguyên vẹn.
- `GameManager` bỏ đăng ký sự kiện chết khi bị tắt, luôn khôi phục `Time.timeScale` khi rời scene, và có `ReturnToHub()` để nút panel có thể về MainMenu.
- Build `Assembly-CSharp.csproj --no-restore`: 0 lỗi, 119 cảnh báo cũ về serialization/API obsolete. Unity biên dịch Editor utility không còn lỗi.
- Play test từ `LoadingScene`: đăng nhập thành công → MainMenu → LoadingMap1Scene → GamePlayMap1. HUD bắt đầu ở 100/100 HP và mana; Slime spawn, gây sát thương, HP xuống 0 và màn Game Over hiện. Console trong lượt gameplay không có Error/Exception mới. Dừng Play đưa Editor về `LoadingScene`.
- Chưa xác nhận phím `R` bằng automation sau Game Over; server session start/finish, tính thưởng và kết quả win còn chưa nối. Bước tiếp theo là nối `GameManager`/`EnemyAI`/`EnemySpawner` với API session rồi kiểm tra thắng, thua, restart và dữ liệu thưởng trên server.
