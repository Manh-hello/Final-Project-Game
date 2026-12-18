# Monster Wars · Hướng dẫn đọc project

[Phân chia nội dung học và demo cho hai người](phan-cong-hoc.md)

[Đưa API lên Render và tạo database TiDB Cloud](render-tidb.md)

Nếu mới mở project, hãy bắt đầu ở [LoadingScene](scenes/LoadingScene.md). Chạy từ đây để có phiên đăng nhập, sau đó chọn một thao tác trên menu và lần theo nó từ Unity đến API. Ví dụ dễ quan sát nhất là mua một quả hồi phục. Bạn sẽ thấy giá, số dư, số lượng trong túi và bản ghi giao dịch thay đổi cùng nhau.

[Điểm danh, boss tuần, phần thưởng và PvP](hoat-dong.md)

[Giai đoạn 3 · Phát triển nhân vật](phat-trien-nhan-vat.md)

[Giai đoạn 4 · Multiplayer và cạnh tranh](dau-truong.md)

## Chọn theo việc muốn làm

| Câu hỏi | Nơi bắt đầu |
| --- | --- |
| Làm sao chạy trên máy mới, kết nối LAN và build? | [Cấu hình và vận hành](cau-hinh.md) |
| Scene nào chạy trước? Ai tạo HUD và gửi request? | [Kiến trúc và vòng đời](kien-truc.md) |
| Mỗi tính năng đọc, tính và lưu gì? | [Luồng nghiệp vụ từ UI đến DB](nghiep-vu.md) |
| Sát thương, đợt quái, rương và PvP được xử lý ở đâu? | [Chiến đấu và cân bằng](chien-dau.md) |
| Tìm một script, một node hoặc một thông số Inspector? | [22 scene](scenes.md) · [62 file C#](csharp.md) · [Component và tài nguyên](unity.md) |
| Prefab chứa gì, ảnh và âm thanh nào được tham chiếu? | [163 prefab](prefabs.md) · [Chỉ mục file](files.md) |
| API có những đường dẫn nào? | [37 tuyến trong router và 36 file JavaScript](api.md) · [Ví dụ JSON](nghiep-vu.md) |
| Dữ liệu lưu ở bảng nào? | [24 model Prisma và các enum](database.md) |
| Nên sửa ở đâu, làm sao biết sửa đúng? | [Bài thực hành và kiểm thử](kiem-thu.md) |
| Game có vấn đề gì và nên ưu tiên cải tiến gì? | [Rà soát logic và giữ chân người chơi](ra-soat-game.md) |
| Muốn xem luật chơi thay vì mã nguồn? | [GAMEPLAY.md](../GAMEPLAY.md) |

## Lộ trình đọc lần đầu

1. **Mở game.** Đọc [LoadingScreen](../Assets/Scripts/UI/LoadingScreen.cs) và [SceneLoader](../Assets/Scripts/UI/SceneLoader.cs). Đặt breakpoint tại `ConsumeTargetScene` và xem khi nào giá trị trả về là MainMenu.
2. **Tìm UI.** So sánh [MainMenu lúc lưu](scenes/MainMenu.md) với Hierarchy lúc Play. Mở [FieldGuide](../Assets/Scripts/Data/FieldGuide.cs) và tìm `MountBook` để thấy nguồn gốc nút SHOP.
3. **Theo một giao dịch.** Từ [Shop.cs](../Assets/Scripts/Data/Shop.cs) đi tới [shop.js](../monster-wars-api/src/routes/shop.js), rồi [currency.js](../monster-wars-api/src/services/currency.js). Đối chiếu UserItem, PlayerProfile và CurrencyLedger.
4. **Theo một trận.** Đọc [GamePlayMap1](scenes/GamePlayMap1.md), tìm `SkillManager.Awake` rồi chuyển sang `BattleSession.Start`. So sánh với [CrystalArena](scenes/CrystalArena.md) để hiểu vì sao hai chế độ dùng chung scene.
5. **Tự kiểm tra.** Chọn một bài trong [kiểm thử](kiem-thu.md). Dùng tài khoản thử để tránh thay đổi tiến độ thật.

## Phạm vi và cách cập nhật

Tài liệu bắt đầu từ mã trên nhánh main tại `8bc18cd`. Chỉ mục lấy đường dẫn từ Git, đọc nội dung hiện có trong workspace. Các con số trên là ảnh chụp tại thời điểm viết. Danh mục bao gồm nguồn, cấu hình, tài sản, plugin, file .meta, tài liệu cũ và ảnh đã đưa vào Git. Hai tệp kịch bản Word được dẫn đường dẫn để đọc riêng.

Thư mục Library, Temp, Logs, Builds, node_modules, thiết lập cá nhân, .env, ảnh chưa theo dõi và repo công cụ Agent-2D-Assets cài cục bộ nằm ngoài chỉ mục. Xem [cấu hình](cau-hinh.md) để biết vai trò của các thư mục phát sinh. Tài liệu chỉ mô tả trạng thái mã và dữ liệu lưu trong scene, không phải bản xuất dữ liệu tài khoản.

Từ thư mục gốc, dùng Node để tạo lại phần tra cứu và kiểm tra liên kết.

```powershell
node docs/tools/index.mjs
node docs/tools/check.mjs
```

[Trình tạo chỉ mục](tools/index.mjs) ghi lại files.md, csharp.md, scenes.md, các trang scenes/, prefabs.md, api.md và database.md. Sửa mô tả của các trang đó trong script. Khi thêm endpoint, kiểm tra cả thứ tự mô tả trong router. Các bài hướng dẫn còn lại viết tay. Khi đổi tên scene, rà soát trang cũ trong scenes/ và liên kết ở đây. [Trình kiểm tra](tools/check.mjs) đọc tài liệu, không kết nối database hay khởi động Unity.
