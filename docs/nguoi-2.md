# Người 2 · Khai thác, kinh tế game và đấu trường trực tuyến

[Phân công chung](phan-cong-hoc.md) · [Tài liệu người 1](nguoi-1.md) · [Vấn đáp](#luyện-vấn-đáp) · [Demo](#kịch-bản-demo-10-phút) · [Tra cứu từng hàm](#tra-cứu-mã-nguồn)

**Câu mở đầu khi bảo vệ**

> Em sẽ theo một vật phẩm từ lúc hạ vệ binh đến khi nó xuất hiện trong kho. Tiếp theo, em mở hai máy vào cùng phòng để minh họa cách server xử lý một đòn đánh và gửi máu, mana mới cho hai người chơi. Hai ví dụ này cho thấy thời điểm game lưu dữ liệu và phần trạng thái chỉ tồn tại trong trận.

## Buổi 1 · Hang Ngọc Bích và rương thưởng

1. Mở [CrystalMine](scenes/CrystalMine.md). **CrystalField.Start** chuyển sang GamePlayMap1 và giữ tên chế độ. **TakeMode** đọc rồi xóa giá trị. Vì thế Hierarchy hiện GamePlayMap1 là đúng. **BattleSession.Start** chọn Vaults theo chế độ đã lấy, dùng lại điều khiển, camera và HUD.
2. Unity gửi `POST /api/zones/join` với `rank=false`. Server lấy thú đang chọn, tính chỉ số và tạo phiên hang có room, danh sách vệ binh và chỉ số chốt đang mở. Phiên hang có hạn một giờ. Tag và Track đưa nhãn lên đầu quái khi camera di chuyển.
3. **Vaults → Approach → EnemyAI.Setup**. Rương ban đầu bị làm tối. Khi hạ vệ binh, nhân vật còn phải tới cách rương tối đa 1,4 đơn vị theo trục X. Unity gửi room, index và defeated tới `POST /api/zones/chest`.
4. **session** tìm phiên của tài khoản, xác nhận room và thời hạn. Route chest kiểm tra thứ tự, mã quái, khoảng chờ tối thiểu một giây cho lần nhận mới. **deposit** gọi addItem và cập nhật nhiệm vụ theo số thực nhận. Chỉ sau thành công mới tăng chỉ số chốt. **VaultResult** tổng hợp các rương đã nhận.

| index | Vệ binh | Độ hiếm và cấp | Phần thưởng cấu hình |
| ---: | --- | --- | --- |
| 0 | Mushroom | Thường, cấp 3 | 4 health_fruit |
| 1 | Toad | Hiếm, cấp 8 | 3 xp_crystal |
| 2 | Treant | Sử thi, cấp 15 | 2 upgrade_stone |

**Tính thử.** Gọi H và A là máu và công lấy từ cấu hình quái. Vệ binh có HP bằng `ceil(H × (1,65 + 0,04 × cấp))` và công bằng `ceil(A × (1,35 + 0,025 × cấp))`. Giả sử H = 100, A = 20, cấp = 8 thì HP thành 197 và công thành 31. Ba cấp trong bảng được khai báo sẵn theo từng chốt.

**Điểm dễ nhầm.** Nếu mạng chậm và client gửi lại rương 0, claims[0] giữ promise của lần xử lý đầu. Hai yêu cầu dùng cùng kết quả. Khi ghi lỗi, catch xóa promise để thử lại. Biện pháp này phụ thuộc bộ nhớ tiến trình. Máy chủ chưa tự mô phỏng trận đánh vệ binh nên mã quái và thời gian chỉ kiểm tra được một phần tính hợp lệ.

## Buổi 2 · Từ kho tới trang bị

Mở [schema.prisma](../monster-wars-api/prisma/schema.prisma). **Item** định nghĩa loại đồ. **UserItem** cho biết ai có bao nhiêu, có đang đeo và cường hóa đến đâu. **PlayerProfile** giữ số dư. **CurrencyLedger** lưu từng biến động tiền. **RewardReceipt** dùng để truy vết các lần nhận và kết quả theo loại, khóa và người dùng.

| Hành động | Đường đi | Điều cần kiểm tra |
| --- | --- | --- |
| Xem túi | LoadItems → RenderInventory → SelectItem | Xem tab tất cả trước khi kết luận mất đồ |
| Dùng đồ EXP | UseItemAt → POST /api/inventory/use → addPetExp | Đúng userPetId, số lượng giảm và EXP thay đổi |
| Dùng tiếp tế trong trận | ToggleBag → LoadBag → Change → Consume → POST /api/zones/consume | Dùng room cho vùng đặc biệt hoặc sessionId cho trận PvE. Nút cộng trừ chỉ đổi số lượng dự kiến |
| Mặc hoặc tháo | GearPage → EquipItem → PUT /api/inventory/equipment | Trạng thái equipped và ô trang bị |
| Cường hóa | EnhancePreview → Enhance → POST /api/inventory/enhance | So sánh cấp, chi phí và chỉ số sau khi tải lại |
| Đổi ngoại hình | Customize → SaveLook → PUT /api/pets/appearance | Server xét mốc chiến thắng và lưu lựa chọn |

### Theo một lần mua

1. **Shop.OpenShop** đọc `GET /api/shop`. API ghép danh mục bán, giá theo ngày, số dư và version. **ShopPage** vẽ lựa chọn. **Buy** gửi code, currency, quantity, unitPrice và version.
2. **POST /api/shop/buy** nhận số lượng nguyên từ 1 đến 99 rồi kiểm tra giới hạn từng loại. Server tự tính giá bằng offerToday. Nếu báo giá cũ, trả PRICE_CHANGED. Giá client gửi dùng để đối chiếu.
3. Trong transaction, server khóa dòng tài khoản bằng FOR UPDATE và kiểm tra lại version theo bản ghi CurrencyLedger có reason là shop. Hai lần mua cùng dùng một phiên bản thì lượt sau khi lấy khóa thấy phiên bản đã đổi và nhận STALE_ORDER nếu lượt đầu đã ghi thành công.
4. **changeCurrency** ghi số dư và nhật ký. **addItem** ghi kho. Khi giao dịch thất bại, các thay đổi trong cùng transaction được hoàn tác. Khi mất phản hồi sau thanh toán, nên đọc lại ví, kho và version trước khi quyết định mua lại.

### Tự kiểm tra hiệu ứng đủ bộ

- frost_charm cấp cường hóa 2 cho `35 + 2 × 5 = 45 HP`. forest_gem cấp 1 cho `30 + 6 = 36 MP`. sand_boots cấp 3 cho `1 + 3 × 0,2 = 1,6` tốc độ.
- **bonuses** chỉ tính các món đang mặc, còn số lượng và còn hoạt động. Set theo slot ngăn cộng trùng. Mặc đủ ba mã trên thêm 50 HP và 5 điểm phần trăm chí mạng. Tổng phần cộng của ví dụ là 95 HP, 36 MP, 1,6 tốc độ và 5 điểm phần trăm chí mạng.
- Tháo giày làm mất cả tốc độ của giày và hiệu ứng đủ bộ. Thay bùa bằng starter_charm cũng mất bộ dù vẫn lấp đủ ba ô. Khi vào đấu trường, fighter bỏ phần cộng từ đồ.

## Buổi 3 · Hai máy nhìn thấy cùng trận đấu

Mở [CrystalArena](scenes/CrystalArena.md) và [luật phòng](dau-truong.md). Chuẩn bị hai tài khoản riêng cùng URL API. Dùng phòng riêng để kiểm soát người tham gia.

1. **ArenaMenu → InvitePage hoặc JoinArena → EnterArena**. Gọi `POST /api/zones/join` với rank=true. mode là ranked, private hoặc coop. **roomFor** tìm hoặc tạo phòng. Mã mời sáu chữ số giúp người thứ hai tìm phòng. room là định danh phiên dùng khi đồng bộ. Không dùng mã mời thay token.
2. Phòng chờ tối đa 120 giây. Đủ hai người thì **countdown** đếm ngược 10 giây. Tối đa sáu người, thời gian đánh 75 giây. Phần chuẩn hóa đưa cấp thú, bậc và cấp chiêu về 1, bỏ thưởng đồ, giữ khác biệt loài và hệ.
3. **Duel** dùng **ArenaConnection** kết nối `/api/zones/ws` có bearer token. **attachArena** xác thực và ghép socket vào phiên qua lệnh hợp lệ. Unity gửi hướng dx, dy và cast. Giá trị −1 là không tung chiêu, 0 đến 3 ứng với H, J, K, L. Nhịp gửi khoảng 35 ms hoặc khi có chiêu cần gửi.
4. **Ví dụ A nhấn J.** BattleSession.Cast ghi pendingCast = 1. Server nhận qua arenaInput. **strike** kiểm tra thời điểm bắt đầu, HP, choáng, khóa hành động, hồi chiêu và MP. **hitTargets** xét hướng, tầm, mục tiêu đã trúng và hệ. Trong PvP có hệ số sát thương 0,52. Nếu B đứng ngoài tầm, A vẫn có thể tốn MP cho lần ra chiêu hợp lệ.
5. **arenaFrame → advance → snapshot**. Server gửi trạng thái khoảng mỗi 40 ms, tương đương tối đa khoảng 25 bản cập nhật mỗi giây theo lịch gửi. HP, maxHp, MP, maxMp, vị trí và thông tin chiêu nằm trong dữ liệu nhân vật. Đây là nhịp mạng riêng với tốc độ vẽ của Unity.
6. **Receive → Take → ShowRound → RivalBars.Refresh**. Interlocked.Exchange thay gói chờ bằng bản mới nhất. Unity lấy gói trong vòng lặp trận, cập nhật vị trí và tỷ lệ hai thanh. Ví dụ 45/120 HP cho chiều dài 37,5%. seq giúp nhận biết đòn mới, castAge giúp phát hiệu ứng theo thời điểm. DuelFx thể hiện kết quả server đã xử lý.

### Chẩn đoán khi demo

| Dấu hiệu | Thứ tự kiểm tra |
| --- | --- |
| Không thấy người thứ hai | Cùng URL, hai tài khoản, cùng mode, đúng mã, kiểm tra có nối lại phòng cũ hay không |
| Di chuyển được mà không gây sát thương | Kiểm tra đếm ngược, MP, choáng, hồi chiêu, hướng và khiên sau hồi sinh |
| Có nhân vật nhưng thiếu thanh MP | Kiểm tra mp và maxMp trong snapshot, sau đó ShowRound, AttachBars và RivalBars.Refresh |
| Mất mạng giữa trận | Xem ping, thời điểm nhận snapshot cuối, retry trong Duel và trạng thái room trên server |

## Buổi 4 · Mất kết nối, co-op và mùa giải

- **Mất mạng.** Server giới hạn quãng thời gian tiếp tục đi theo lệnh cũ tới 400 ms. Sau khoảng 3 giây thiếu cập nhật, người chơi không còn được xử lý như đang trực tuyến. Client phát hiện chờ quá khoảng 4 giây và có đường thử nối lại. Socket cũ có thể bị thay khi mở phiên mới. Phân biệt mất mạng với chủ động **SendLeave** qua HTTP.
- **Tài nguyên và hồi sinh.** spawnDrop xét chế độ ranked, số người hoạt động và giới hạn vật rơi. Đồ nhặt tạm nằm trong bag của trận và được chốt cuối trận. Khi hồi sinh, HP và MP về mức tối đa, vị trí về điểm gốc và có khiên 1,6 giây.
- **Co-op.** Hai người tạo boss 1.300 HP theo mức 650 HP mỗi người. **hitTargets** chuyển sang **attackBoss**. **bossTurn** xử lý đòn diện rộng có cảnh báo và tăng nhịp khi còn nửa máu. Hạ boss cần ít nhất hai người gây sát thương để có thưởng đồng đội. Người tham chiến đủ điều kiện có thể nhận 2 đá cường hóa tùy chỗ trống.
- **Đấu hạng.** Trận ranked cần ít nhất hai người gây sát thương và có hạ gục. Xếp theo số hạ rồi sát thương. Người không rời và có mạng nhận `min(12, số mạng × 3) + thưởng vị trí`. Hạng nhất thêm 10, hạng khác thêm 2. Ví dụ 5 mạng đứng nhất được 22 điểm, 2 mạng đứng thứ hai được 8. Không có mạng được 0. Phòng riêng và co-op không tính điểm.
- **Lưu kết quả.** settle dùng lại p.paid khi đã bắt đầu ghi. deposit ghi RewardReceipt cùng vật phẩm thực cộng. **GET /api/maps/pvp** đọc mùa theo offset, trả top 20, điểm cá nhân và tối đa 100 trận gần đây của mùa. Mùa tính theo tháng kết thúc trận. Đổi tháng vẫn xem được mùa cũ.
- **Triển khai.** Xem [cấu hình Render và TiDB](render-tidb.md). Unity gọi API qua HTTPS và dùng WSS cho trận online. Node.js dùng Prisma truy cập TiDB với TLS. Biến DATABASE_URL thuộc máy chủ. API khởi động thành công chưa chứng minh truy vấn database chạy được. Kiểm tra thêm route đọc danh mục và một thao tác cần đăng nhập.

## Luyện vấn đáp

**1. Vì sao hai map đặc biệt cùng hiện GamePlayMap1?**  
CrystalField giữ chế độ trước khi chuyển scene. BattleSession dùng lại hạ tầng gameplay, còn nhánh Vaults hoặc Duel xác định luật chơi và dữ liệu.

**2. Có thể bỏ rương đầu để lấy đá luôn không?**  
Route chest kiểm tra index không vượt chốt hiện tại và defeated khớp cấu hình. Với phiên mới có index 0, yêu cầu cho rương 2 bị từ chối.

**3. Nếu đã mở hai rương rồi chết thì sao?**  
Phần đã ghi thành công bởi từng lần chest vẫn ở kho. VaultResult chỉ tổng kết. Đồ nhặt trong đấu trường có thời điểm chốt khác.

**4. Có thể khẳng định hang chống gian lận hoàn toàn không?**  
Chưa. Máy chủ xác nhận phiên, thứ tự và thời gian nhưng vẫn nhận thông tin diệt quái từ máy chơi. Có thể nâng cấp bằng cách đưa mô phỏng vệ binh lên server.

**5. Vì sao vừa dùng transaction vừa cần version?**  
Transaction đảm bảo tính toàn vẹn cho các thay đổi của một lần mua. Version phát hiện người chơi đang gửi lại báo giá đã dùng. Khóa dòng giúp hai lần kiểm tra trên cùng tài khoản diễn ra tuần tự.

**6. Người chơi sửa giá trên màn hình có mua rẻ được không?**  
Server tính lại giá theo mã và đồng tiền rồi so với unitPrice. Giá khác bị từ chối trước bước ghi. Server còn kiểm tra giới hạn và số dư.

**7. Vì sao bỏ một món mà máu giảm nhiều hơn thông số món đó?**  
Tháo bùa cấp 2 trong ví dụ làm mất 45 HP của bùa và 50 HP của bộ. Tháo giày vẫn có thể mất 50 HP vì phá bộ.

**8. HTTP và WebSocket chia việc ra sao?**  
HTTP dùng cho thao tác có kết quả riêng như mua đồ, vào phòng, lấy lịch sử. WebSocket duy trì kết nối để hai phía gửi lệnh và trạng thái liên tục mà không đợi một vòng HTTP cho mỗi đòn.

**9. Máy A có thể trực tiếp đặt HP máy B về 0 không?**  
Luồng điều khiển gửi hướng và chỉ số chiêu. Server lấy chỉ số riêng, kiểm tra tầm, MP và thời gian rồi tính HP. Máy B vẽ dữ liệu server trả về.

**10. Vì sao chỉ lấy snapshot mới nhất?**  
Để tránh mất thời gian phát lại vị trí cũ khi máy vẽ chậm. Đổi lại có thể bỏ qua hiệu ứng ngắn giữa hai lần đọc. Kết quả quan trọng cần dựa trên trạng thái server và biên nhận.

**11. Ping 100 ms có nghĩa server gửi 10 lần mỗi giây không?**  
Ping đo thời gian một vòng đi và về. Chu kỳ phát khoảng 40 ms là lịch riêng. Có thể có nhiều gói đang trên đường truyền cùng lúc.

**12. Vì sao hai tài khoản cần cùng server?**  
Danh sách phòng và các phiên đang chạy ở RAM của tiến trình. Hai API độc lập dù cùng đọc một database vẫn có thể có hai danh sách phòng khác nhau.

**13. Khi Render khởi động lại thì còn gì?**  
Dữ liệu đã commit như ví, kho và RewardReceipt vẫn trong TiDB. Phòng, các lệnh đang chờ và phần thưởng chưa chốt có nguy cơ mất. Nối lại socket không tự dựng lại phòng đã biến mất.

**14. Nếu tăng lên nhiều máy chủ thì thay đổi gì?**  
Cần cơ chế định tuyến để các thành viên cùng phòng về cùng tiến trình, cùng nơi tra cứu phòng và phương án phục hồi khi một tiến trình mất. Đây là hướng phát triển, chưa phải khả năng hiện tại.

**15. Vì sao thắng phòng riêng mà bảng mùa không tăng?**  
rank=true chọn nhánh đấu trường. mode mới xác định loại phòng. Chỉ ranked đủ điều kiện mới phát điểm. Bảng mùa đọc từ kết quả đã chốt.

**16. Có nên dùng tài khoản mạnh nhất để demo đánh boss?**  
Đấu trường đã chuẩn hóa cấp và trang bị. Nên chọn hai loài có lối đánh khác nhau, để cả hai cùng gây sát thương và chỉ cách né vùng báo đòn.

## Kịch bản demo 10 phút

- **Phút 0 đến 3** — Ghi số quả trước khi vào hang, hạ vệ binh đầu, mở rương rồi kiểm tra số mới. Chỉ ra index và claims trong zones.js.
- **Phút 3 đến 5** — Mở trang bị, diễn giải số cộng khi đủ bộ và khi tháo giày. Chỉ thao tác mua trên tài khoản thử.
- **Phút 5 đến 8** — Tạo phòng riêng, người 1 nhập mã. Khi hết đếm ngược, đứng trong tầm, nhấn J, quan sát MP bên tung chiêu và HP bên nhận trên cả hai máy.
- **Phút 8 đến 10** — Dùng lịch sử một trận ranked đã có để tính điểm. Nếu chưa có dữ liệu, trình bày ví dụ 5 mạng ở trên và nói rõ đó là phép tính minh họa.

## Tra cứu mã nguồn

Có **53 file** và **345 mục** gồm phương thức, hàm và route. Bấm tên file để mở mã nguồn hoặc bấm tên hàm để đến dòng định nghĩa trên GitHub. Hai dòng trùng tên có thể là hai phiên bản khác tham số. Callback viết trực tiếp trong hàm được giải thích cùng luồng cha. Mốc dòng có thể đổi sau khi sửa code.

**01 · Vào hang và dùng vật phẩm trong trận**  
[CrystalField.cs](#crystalfieldcs) · [BattleSession.cs](#battlesessioncs) · [BattleZones.cs](#battlezonescs) · [BattleRoute.cs](#battleroutecs) · [BattleBag.cs](#battlebagcs) · [BattleSupplies.cs](#battlesuppliescs) · [zones.js](#zonesjs) · [fighter.js](#fighterjs) · [depth.js](#depthjs)

**02 · Kho, shop và trang bị**  
[ApiSceneController.cs](#apiscenecontrollercs) · [FieldGuide.cs](#fieldguidecs) · [ProgressionPanel.cs](#progressionpanelcs) · [Shop.cs](#shopcs) · [inventory.js](#inventoryjs) · [shop.js](#shopjs) · [currency.js](#currencyjs) · [gear.js](#gearjs) · [inventory.js](#inventoryjs) · [me.js](#mejs) · [pets.js](#petsjs) · [catalog.js](#catalogjs) · [activities.js](#activitiesjs) · [quests.js](#questsjs) · [pets.js](#petsjs) · [depth.js](#depthjs)

**03 · Phòng, giao tranh và bảng mùa**  
[ArenaPanel.cs](#arenapanelcs) · [ArenaConnection.cs](#arenaconnectioncs) · [arenaSocket.js](#arenasocketjs) · [arena.js](#arenajs) · [BattleHud.cs](#battlehudcs) · [BattleSkin.cs](#battleskincs) · [SkillManager.cs](#skillmanagercs) · [DragonCast.cs](#dragoncastcs) · [BattleCatalog.cs](#battlecatalogcs) · [maps.js](#mapsjs) · [period.js](#periodjs)

**04 · Kết nối và phát hành**  
[LoadingScreen.cs](#loadingscreencs) · [MonsterWarsApiClient.cs](#monsterwarsapiclientcs) · [SceneLoader.cs](#sceneloadercs) · [auth.js](#authjs) · [auth.js](#authjs) · [WindowsRelease.cs](#windowsreleasecs)

**API nền và khởi tạo dữ liệu**  
[app.js](#appjs) · [server.js](#serverjs) · [config.js](#configjs) · [db.js](#dbjs) · [auth.js](#authjs) · [error.js](#errorjs) · [validate.js](#validatejs) · [asyncHandler.js](#asynchandlerjs) · [httpError.js](#httperrorjs) · [ids.js](#idsjs) · [seed.js](#seedjs)

## 01 · Vào hang và dùng vật phẩm trong trận

### [CrystalField.cs](../Assets/Scripts/Gameplay/CrystalField.cs)

Ghi tên chế độ rồi chuyển sang GamePlayMap1. TakeMode lấy tên đúng một lần để tránh áp dụng sang trận thường.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Start`](../Assets/Scripts/Gameplay/CrystalField.cs#L8) | Ghi nhớ chế độ của scene trung gian rồi tải GamePlayMap1. |
| [`TakeMode`](../Assets/Scripts/Gameplay/CrystalField.cs#L13) | Lấy và xóa chế độ để lượt sau không dùng nhầm. |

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

### [BattleZones.cs](../Assets/Scripts/Gameplay/BattleZones.cs)

Phần BattleSession xử lý rương có quái canh và PvP. Duel gửi lệnh, ShowRound dựng trạng thái trả về, DuelFx hiển thị chiêu.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`ItemName`](../Assets/Scripts/Gameplay/BattleZones.cs#L17) | Đổi mã phần thưởng thành tên dễ đọc. |
| [`Backdrop`](../Assets/Scripts/Gameplay/BattleZones.cs#L21) | Lấy nền ZoneFields và đặt theo camera. |
| [`Vaults`](../Assets/Scripts/Gameplay/BattleZones.cs#L43) | Đi qua các chốt, sinh vệ binh rồi yêu cầu nhận rương. |
| [`VaultResult`](../Assets/Scripts/Gameplay/BattleZones.cs#L97) | Tổng hợp kết quả khai thác. |
| [`ShowBoss`](../Assets/Scripts/Gameplay/BattleZones.cs#L137) | Đưa HP và trạng thái boss lên màn hình. |
| [`CloseArena`](../Assets/Scripts/Gameplay/BattleZones.cs#L157) | Dọn kết nối khi đóng đấu trường. |
| [`SendLeave`](../Assets/Scripts/Gameplay/BattleZones.cs#L163) | Gửi yêu cầu rời qua HTTP. |
| [`Duel`](../Assets/Scripts/Gameplay/BattleZones.cs#L167) | Chạy vòng gửi lệnh, nhận snapshot, thử kết nối lại và kết thúc. |
| [`SeparateTag`](../Assets/Scripts/Gameplay/BattleZones.cs#L249) | Dịch nhãn để giảm đè chữ khi nhân vật đứng gần. |
| [`ShowRound`](../Assets/Scripts/Gameplay/BattleZones.cs#L260) | Áp trạng thái server lên nhân vật, máu, mana, nhãn và phần thưởng. |
| [`FallPrize`](../Assets/Scripts/Gameplay/BattleZones.cs#L337) | Diễn hoạt tài nguyên rơi xuống vị trí đã nhận. |
| [`DuelFx`](../Assets/Scripts/Gameplay/BattleZones.cs#L346) | Phát hình chiêu theo vị trí và thời điểm server ghi nhận. |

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

### [BattleBag.cs](../Assets/Scripts/Gameplay/BattleBag.cs)

Phần BattleHud tải túi, chọn loại và số lượng, trừ vật phẩm qua zones/consume. PvE dừng thời gian khi mở, PvP vẫn chạy.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Tag`](../Assets/Scripts/Gameplay/BattleBag.cs#L21) | Tạo nhãn có viền, tắt rich text với tên người chơi. |
| [`Track`](../Assets/Scripts/Gameplay/BattleBag.cs#L28) | Chiếu tọa độ thế giới lên Canvas để nhãn bám nhân vật. |
| [`ZoneResult`](../Assets/Scripts/Gameplay/BattleBag.cs#L34) | Ẩn túi và trình bày kết quả tùy loại vùng. |
| [`BuildBag`](../Assets/Scripts/Gameplay/BattleBag.cs#L44) | Dựng nút túi cùng khung vật phẩm trong trận. |
| [`ToggleBag`](../Assets/Scripts/Gameplay/BattleBag.cs#L67) | Đổi trạng thái mở và đóng túi. |
| [`LoadBag`](../Assets/Scripts/Gameplay/BattleBag.cs#L76) | Lấy vật phẩm có thể sử dụng từ kho. |
| [`SelectSupply`](../Assets/Scripts/Gameplay/BattleBag.cs#L87) | Chọn loại tiếp tế để hiện thông tin. |
| [`Change`](../Assets/Scripts/Gameplay/BattleBag.cs#L94) | Điều chỉnh số lượng trong giới hạn hiện có. |
| [`Consume`](../Assets/Scripts/Gameplay/BattleBag.cs#L103) | Gửi yêu cầu sử dụng theo phiên rồi áp dụng kết quả. |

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

### [zones.js](../monster-wars-api/src/routes/zones.js)

Hang và đấu trường.

Gốc API dùng trong bảng là `/api/zones`.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`deposit`](../monster-wars-api/src/routes/zones.js#L24) | Ghi vật phẩm cùng kết quả đấu nếu có trong giao dịch, trả phần đã cộng. |
| [`spawnDrop`](../monster-wars-api/src/routes/zones.js#L42) | Tạo tài nguyên rơi trong phòng. |
| [`clamp`](../monster-wars-api/src/routes/zones.js#L47) | Giữ giá trị trong giới hạn. |
| [`advance`](../monster-wars-api/src/routes/zones.js#L48) | Tiến mô phỏng theo đồng hồ server, cập nhật người chơi và thời hạn. |
| [`strike`](../monster-wars-api/src/routes/zones.js#L120) | Xét trạng thái, hồi chiêu và MP trước khi ra đòn. |
| [`hitTargets`](../monster-wars-api/src/routes/zones.js#L150) | Xét tầm và hướng với từng đối thủ hoặc chuyển sang nhánh boss. |
| [`settle`](../monster-wars-api/src/routes/zones.js#L171) | Chốt phần được hưởng của người chơi và dùng lại promise khi gọi lặp. |
| [`snapshot`](../monster-wars-api/src/routes/zones.js#L181) | Đóng gói trạng thái trận theo người nhận. |
| [`POST /join`](../monster-wars-api/src/routes/zones.js#L193) | Tạo hoặc nối lại phiên hang hay phòng đấu theo rank và mode. |
| [`session`](../monster-wars-api/src/routes/zones.js#L236) | Kiểm tra phòng gắn với tài khoản, thời hạn và trạng thái đã rời. |
| [`POST /chest`](../monster-wars-api/src/routes/zones.js#L242) | Kiểm tra chốt, số quái và thời gian rồi xử lý phần thưởng rương. |
| [`arenaInput`](../monster-wars-api/src/routes/zones.js#L255) | Xử lý lệnh điều khiển của người chơi thuộc phòng. |
| [`arenaFrame`](../monster-wars-api/src/routes/zones.js#L277) | Cập nhật mô phỏng rồi tạo snapshot. |
| [`POST /sync`](../monster-wars-api/src/routes/zones.js#L283) | Đồng bộ tương thích HTTP hoặc báo rời phòng. |
| [`POST /consume`](../monster-wars-api/src/routes/zones.js#L289) | Xác minh room hoặc sessionId và loại vật phẩm trước khi trừ kho. |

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

## 02 · Kho, shop và trang bị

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

### [Shop.cs](../Assets/Scripts/Data/Shop.cs)

Phần của ApiSceneController dựng lưới hàng, chọn số lượng, xem tổng tiền, gửi đơn và cập nhật ví. Giá thực do API trả về.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`OpenShop`](../Assets/Scripts/Data/Shop.cs#L29) | Bắt đầu đọc danh mục và ví khi mở cửa hàng. |
| [`ShopPage`](../Assets/Scripts/Data/Shop.cs#L43) | Vẽ mặt hàng cùng giá và thao tác mua. |
| [`Buy`](../Assets/Scripts/Data/Shop.cs#L107) | Gửi mã hàng, số lượng và thông tin báo giá để server kiểm tra. |

### [inventory.js](../monster-wars-api/src/routes/inventory.js)

Quản lý đồ sở hữu.

Gốc API dùng trong bảng là `/api/inventory`.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`GET /`](../monster-wars-api/src/routes/inventory.js#L19) | Đọc UserItem theo tài khoản và bộ lọc category. |
| [`PUT /equipment`](../monster-wars-api/src/routes/inventory.js#L39) | Kiểm tra quyền sở hữu rồi thay đổi trạng thái mặc theo ô. |
| [`POST /use`](../monster-wars-api/src/routes/inventory.js#L63) | Tiêu vật phẩm cấp EXP cho thú thuộc người dùng. |
| [`POST /enhance`](../monster-wars-api/src/routes/inventory.js#L89) | Kiểm tra điều kiện, thu phí và tăng cấp trang bị. |

### [shop.js](../monster-wars-api/src/routes/shop.js)

Cửa hàng.

Gốc API dùng trong bảng là `/api/shop`.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`version`](../monster-wars-api/src/routes/shop.js#L26) | Lấy mốc giao dịch shop gần nhất làm phiên bản báo giá. |
| [`catalog`](../monster-wars-api/src/routes/shop.js#L31) | Ghép hàng bán và ưu đãi ngày thành danh sách giá. |
| [`GET /`](../monster-wars-api/src/routes/shop.js#L46) | Trả danh mục kèm thông tin mua hiện tại. |
| [`POST /buy`](../monster-wars-api/src/routes/shop.js#L56) | Khóa theo người mua, kiểm tra phiên bản, giá và số lượng rồi trừ tiền và cộng đồ. |

### [currency.js](../monster-wars-api/src/services/currency.js)

Đổi số dư có điều kiện và ghi CurrencyLedger trong cùng giao dịch.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`changeCurrency`](../monster-wars-api/src/services/currency.js#L8) | Ghi thay đổi số dư và nhật ký CurrencyLedger trong giao dịch của bên gọi. |

### [gear.js](../monster-wars-api/src/services/gear.js)

Bảng mã trang bị, ô và hiệu ứng. bonuses cộng một món hợp lệ mỗi ô.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`enhanced`](../monster-wars-api/src/services/gear.js#L8) | Tính thuộc tính món đồ sau số lần cường hóa. |
| [`bonuses`](../monster-wars-api/src/services/gear.js#L16) | Cộng các món đang mặc và kiểm tra điều kiện đủ bộ. |

### [inventory.js](../monster-wars-api/src/services/inventory.js)

Cộng có giới hạn maxStack, trừ khi đủ hàng và xóa dòng về 0.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`addItem`](../monster-wars-api/src/services/inventory.js#L4) | Thêm hoặc tăng số lượng vật phẩm của người dùng. |
| [`removeItem`](../monster-wars-api/src/services/inventory.js#L15) | Kiểm tra và trừ số lượng sở hữu trước khi hoàn tất thao tác. |

### [me.js](../monster-wars-api/src/routes/me.js)

Hồ sơ người đang đăng nhập.

Gốc API dùng trong bảng là `/api/me`.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`GET /`](../monster-wars-api/src/routes/me.js#L14) | Lấy hồ sơ, ví và thống kê người gọi. |
| [`PATCH /`](../monster-wars-api/src/routes/me.js#L73) | Cập nhật trường hồ sơ được phép như lựa chọn map. |
| [`GET /ledger`](../monster-wars-api/src/routes/me.js#L92) | Đọc lịch sử biến động số dư của tài khoản. |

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

### [catalog.js](../monster-wars-api/src/routes/catalog.js)

Danh mục chung của game.

Gốc API dùng trong bảng là `/api/catalog`.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`GET /pets`](../monster-wars-api/src/routes/catalog.js#L8) | Trả danh mục loài để xem các lựa chọn thú. |
| [`GET /items`](../monster-wars-api/src/routes/catalog.js#L18) | Trả định nghĩa vật phẩm dùng chung. |
| [`GET /skills`](../monster-wars-api/src/routes/catalog.js#L22) | Trả danh mục kỹ năng gốc. |
| [`GET /monsters`](../monster-wars-api/src/routes/catalog.js#L26) | Trả danh mục quái gốc. |

### [activities.js](../monster-wars-api/src/services/activities.js)

Điểm danh, boss tuần, luân phiên nhiệm vụ và giảm giá.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`rotation`](../monster-wars-api/src/services/activities.js#L15) | Băm khóa ngày để có lựa chọn ổn định trong ngày. |
| [`visibleQuest`](../monster-wars-api/src/services/activities.js#L18) | Xét mã nhiệm vụ có được hiển thị trong kỳ. |
| [`offerToday`](../monster-wars-api/src/services/activities.js#L21) | Chọn ưu đãi ứng với ngày hiện tại. |
| [`activities`](../monster-wars-api/src/services/activities.js#L25) | Tổng hợp trạng thái điểm danh và boss tuần. |
| [`claimActivity`](../monster-wars-api/src/services/activities.js#L44) | Xác minh kỳ, ghi nhận lần nhận và cấp thưởng. |

### [quests.js](../monster-wars-api/src/services/quests.js)

Ghi tiến độ theo objective, refId và kỳ. grantReward xử lý tiền và vật phẩm.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`trackQuest`](../monster-wars-api/src/services/quests.js#L12) | Cộng tiến độ theo sự kiện và kỳ nhiệm vụ. |
| [`grantReward`](../monster-wars-api/src/services/quests.js#L38) | Cấp tiền hoặc vật phẩm từ cấu hình thưởng. |

### [pets.js](../monster-wars-api/src/services/pets.js)

Cấp thú, khởi tạo kỹ năng và áp EXP qua nhiều mốc.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`grantPet`](../monster-wars-api/src/services/pets.js#L8) | Thêm thú cho tài khoản cùng dữ liệu ban đầu. |
| [`addPetExp`](../monster-wars-api/src/services/pets.js#L23) | Cộng EXP và xử lý vượt nhiều mốc lên cấp. |

### [depth.js](../monster-wars-api/prisma/depth.js)

Đồng bộ thú băng, bốn kỹ năng, độ hiếm và mở khóa cho tài khoản đã thắng map 3.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`depth`](../monster-wars-api/prisma/depth.js#L6) | Tạo hoặc cập nhật Bạch Hổ Băng cùng dữ liệu mở rộng phát triển thú. |

## 03 · Phòng, giao tranh và bảng mùa

### [ArenaPanel.cs](../Assets/Scripts/Data/ArenaPanel.cs)

Cho phép tạo phòng hoặc nhập mã, ghép trận và xem lịch sử cùng bảng xếp hạng theo tháng.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`ArenaMenu`](../Assets/Scripts/Data/ArenaPanel.cs#L25) | Dựng các lựa chọn đấu hạng, phòng riêng và co-op. |
| [`Mode`](../Assets/Scripts/Data/ArenaPanel.cs#L30) | Dựng một nút chế độ cùng mô tả và hành động khi nhấn. |
| [`InvitePage`](../Assets/Scripts/Data/ArenaPanel.cs#L46) | Hiện vùng nhập mã mời. |
| [`JoinArena`](../Assets/Scripts/Data/ArenaPanel.cs#L66) | Nhận lựa chọn chế độ và mã tham gia. |
| [`EnterArena`](../Assets/Scripts/Data/ArenaPanel.cs#L72) | Chuẩn bị phiên đấu rồi chuyển sang scene. |
| [`SeasonPage`](../Assets/Scripts/Data/ArenaPanel.cs#L91) | Yêu cầu dữ liệu mùa và lịch sử. |
| [`RenderSeason`](../Assets/Scripts/Data/ArenaPanel.cs#L96) | Vẽ thứ hạng và các trận đã ghi nhận. |

### [ArenaConnection.cs](../Assets/Scripts/Gameplay/ArenaConnection.cs)

Kết nối WebSocket có xác thực, gửi thao tác, đọc trạng thái mới nhất và đo độ trễ.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Take`](../Assets/Scripts/Gameplay/ArenaConnection.cs#L20) | Lấy snapshot gần nhất và xóa ô chờ một cách nguyên tử. |
| [`ArenaConnection`](../Assets/Scripts/Gameplay/ArenaConnection.cs#L23) | Khởi tạo kết nối có token đến địa chỉ WebSocket. |
| [`Receive`](../Assets/Scripts/Gameplay/ArenaConnection.cs#L30) | Đọc gói từ server và thay snapshot đang chờ. |
| [`Send`](../Assets/Scripts/Gameplay/ArenaConnection.cs#L56) | Gửi hướng, mã chiêu và thông tin đo độ trễ. |
| [`Dispose`](../Assets/Scripts/Gameplay/ArenaConnection.cs#L66) | Hủy công việc mạng và giải phóng socket khi rời phòng. |

### [arenaSocket.js](../monster-wars-api/src/arenaSocket.js)

Xác thực WebSocket và gửi trạng thái trận đấu mỗi 40 ms.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`attachArena`](../monster-wars-api/src/arenaSocket.js#L5) | Nhận nâng cấp kết nối tại /api/zones/ws, kiểm tra token, gắn người với phòng, nhận input và phát snapshot định kỳ. |

### [arena.js](../monster-wars-api/src/services/arena.js)

Xác định mùa, tạo mã phòng, đếm ngược và điều khiển boss co-op.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`season`](../monster-wars-api/src/services/arena.js#L5) | Tính khóa mùa theo tháng và độ lệch mùa. |
| [`roomFor`](../monster-wars-api/src/services/arena.js#L14) | Ghép hoặc tạo phòng theo chế độ và mã mời. |
| [`countdown`](../monster-wars-api/src/services/arena.js#L36) | Chuyển phòng đủ người sang đếm ngược. |
| [`attackBoss`](../monster-wars-api/src/services/arena.js#L50) | Kiểm tra đòn người chơi đánh trúng boss. |
| [`bossTurn`](../monster-wars-api/src/services/arena.js#L60) | Cập nhật lượt tấn công của boss theo thời gian. |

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

### [SkillManager.cs](../Assets/Scripts/Core/SkillManager.cs)

Đọc hotkey từng SkillSlot. Trong GamePlayMap, Awake thêm BattleSession, thao tác cast chuyển sang BattleSession.Cast.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Awake`](../Assets/Scripts/Core/SkillManager.cs#L51) | Tìm hoặc gắn BattleSession trong scene gameplay để chọn nhánh chiến đấu. |
| [`Update`](../Assets/Scripts/Core/SkillManager.cs#L67) | Đọc bàn phím theo danh sách slot đã bind. |
| [`UseById`](../Assets/Scripts/Core/SkillManager.cs#L84) | Tìm slot bằng định danh chiêu. |
| [`UseByIndex`](../Assets/Scripts/Core/SkillManager.cs#L90) | Nhận chỉ số slot từ UI hoặc phím, chuyển cho bộ xử lý. |
| [`Cast`](../Assets/Scripts/Core/SkillManager.cs#L95) | Thi triển theo cấu hình SkillManager khi dùng đường xử lý riêng. |

### [DragonCast.cs](../Assets/Scripts/Gameplay/DragonCast.cs)

Đồng bộ khung hình, hướng đòn, âm thanh và thời điểm gây sát thương cho bốn chiêu Rồng.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`DragonPose`](../Assets/Scripts/Gameplay/DragonCast.cs#L13) | Đổi tư thế Rồng theo tiến độ động tác. |
| [`MeteorFrame`](../Assets/Scripts/Gameplay/DragonCast.cs#L33) | Chọn hình cầu lửa theo pha. |
| [`FireCore`](../Assets/Scripts/Gameplay/DragonCast.cs#L44) | Tạo và lưu phần lõi lửa từ ảnh tụ năng lượng. |
| [`ClearDragonArt`](../Assets/Scripts/Gameplay/DragonCast.cs#L56) | Dọn sprite tạo riêng cho Rồng. |
| [`DragonEffect`](../Assets/Scripts/Gameplay/DragonCast.cs#L63) | Đồng bộ tư thế, hướng, âm thanh và thời điểm xét trúng. |

### [BattleCatalog.cs](../Assets/Scripts/Gameplay/BattleCatalog.cs)

ScriptableObject cung cấp bộ sprite, icon, âm thanh, hiệu ứng và prefab địch. Mã của kit phải khớp API.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Icon`](../Assets/Scripts/Gameplay/BattleCatalog.cs#L15) | Tra biểu tượng theo mã vật phẩm. |
| [`Get`](../Assets/Scripts/Gameplay/BattleCatalog.cs#L37) | Tra bộ hình, animation và hiệu ứng theo loài. |
| [`Frame`](../Assets/Scripts/Gameplay/BattleCatalog.cs#L46) | Cắt một phần texture theo tọa độ và chiều rộng. |

### [maps.js](../monster-wars-api/src/routes/maps.js)

Mở khóa và bảng xếp hạng.

Gốc API dùng trong bảng là `/api/maps`.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`GET /`](../monster-wars-api/src/routes/maps.js#L13) | Ghép danh sách bản đồ với tiến trình tài khoản. |
| [`GET /pvp`](../monster-wars-api/src/routes/maps.js#L43) | Chọn mùa qua offset, trả top 20, điểm cá nhân và tối đa 100 trận gần đây. |
| [`GET /ranking`](../monster-wars-api/src/routes/maps.js#L58) | Trả bảng xếp hạng chung của tài khoản. |
| [`GET /:id/leaderboard`](../monster-wars-api/src/routes/maps.js#L67) | Lọc thành tích theo ID bản đồ. |

### [period.js](../monster-wars-api/src/utils/period.js)

Tạo khóa kỳ nhiệm vụ theo mốc ngày hoặc tuần và độ lệch múi giờ.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`shifted`](../monster-wars-api/src/utils/period.js#L3) | Dịch thời điểm theo múi giờ cấu hình. |
| [`dailyKey`](../monster-wars-api/src/utils/period.js#L5) | Tạo khóa ngày để xác định kỳ nhận. |
| [`weeklyKey`](../monster-wars-api/src/utils/period.js#L10) | Tạo khóa tuần cho hoạt động tuần. |
| [`periodKey`](../monster-wars-api/src/utils/period.js#L20) | Chọn kiểu khóa theo chu kỳ của nhiệm vụ. |

## 04 · Kết nối và phát hành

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

### [SceneLoader.cs](../Assets/Scripts/UI/SceneLoader.cs)

Giữ TargetScene trong lúc chuyển qua scene loading. ConsumeTargetScene lấy rồi xóa đích, dùng fallback nếu trống.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`ConsumeTargetScene`](../Assets/Scripts/UI/SceneLoader.cs#L7) | Lấy rồi xóa scene đích đã lưu. |
| [`Load`](../Assets/Scripts/UI/SceneLoader.cs#L15) | Chọn LoadingScene mặc định. |
| [`Load`](../Assets/Scripts/UI/SceneLoader.cs#L18) | Lưu tên đích rồi mở màn tải chỉ định. |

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

### [WindowsRelease.cs](../Assets/Editor/WindowsRelease.cs)

Lấy scene bật trong Build Settings, kiểm tra scene mở đầu rồi build Windows x64. Đọc Logs/WindowsRelease.txt nếu lỗi.

| Hàm hoặc route | Xử lý trong file |
| --- | --- |
| [`Build`](../Assets/Editor/WindowsRelease.cs#L11) | Gọi quy trình build bản Windows trong Editor. |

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
