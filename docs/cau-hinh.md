# Cài đặt, cấu hình và vận hành

[← Mục lục](README.md) · [Cấu hình từng file](files.md) · [Cách chơi](../GAMEPLAY.md)

## Chạy với dữ liệu đã có

1. Mở thư mục gốc bằng Unity Hub, chọn **6000.5.9f1** theo [ProjectVersion.txt](../ProjectSettings/ProjectVersion.txt). Chờ import package. Mở mã từ thư mục gốc để thấy cả Assets và monster-wars-api.
2. Khởi động MySQL trong XAMPP nếu dùng database trên máy. [Docker Compose](../monster-wars-api/docker-compose.yml) cũng khai báo MySQL 8 trên cổng 3306. Tránh chạy cả hai dịch vụ cùng cổng.
3. Trong [thư mục API](../monster-wars-api/package.json), dùng Node **từ 18.18** theo engines. Kiểm tra file .env cục bộ trỏ đúng DB. Khi đã có node_modules và Prisma Client phù hợp, chạy `npm run dev`. Nếu API đã chạy, dùng lại tiến trình đó.
4. Từ PowerShell khác chạy `Invoke-RestMethod http://127.0.0.1:3000/health`. Phản hồi mong đợi là status ok. Route này không truy vấn DB. Kiểm tra thêm `Invoke-RestMethod http://127.0.0.1:3000/api/catalog/items` để kiểm tra dữ liệu.
5. Mở [LoadingScene](../Assets/Scenes/LoadingScene.unity) trong Unity, bấm Play, đăng nhập và kiểm tra ba thẻ map, tên thú, ví và nút SHOP.

## Chuẩn bị máy mới

Chạy tại thư mục gốc. Lệnh tạo .env chỉ chạy khi chưa có file.

```powershell
Set-Location monster-wars-api
npm ci
if (!(Test-Path .env)) { Copy-Item .env.example .env }
```

Điền DATABASE_URL và JWT_SECRET cho môi trường của bạn. Ví dụ dạng kết nối là `mysql://USER:PASSWORD@127.0.0.1:3306/DATABASE`. Dùng thông tin thật trong .env cục bộ, tránh chép bí mật vào tài liệu hay Git. Xem [mẫu](../monster-wars-api/.env.example) và [config.js](../monster-wars-api/src/config.js).

**Chỉ với database mới dành cho phát triển** và sau khi đã xác minh DB đích, tạo client, đồng bộ schema rồi nạp dữ liệu mẫu.

```powershell
npm run db:generate
npm run db:push
npm run db:seed
npm run dev
```

Với DB đang chơi, sao lưu và dừng API trước khi cập nhật schema hoặc seed. Kiểm tra thay đổi, sinh lại Prisma Client nếu cần rồi khởi động lại API và thử đăng nhập. Seed có upsert và gọi cả combat, progression, vì vậy có thể thay đổi dữ liệu cân bằng đã chỉnh. Repo hiện có schema nhưng không chứa lịch sử prisma/migrations trong Git. Không coi db:deploy là cách tự tạo toàn bộ schema khi chưa có migration.

## Biến môi trường

| Biến | Mặc định trong mã | Tác động |
| --- | --- | --- |
| DATABASE_URL | Do máy chạy đặt | Kết nối Prisma tới MySQL |
| PORT | 3000 | Cổng Express lắng nghe |
| NODE_ENV | production bật isProd | Chế độ production yêu cầu JWT_SECRET |
| JWT_SECRET | Có dự phòng cho dev | Khóa ký và kiểm tra token. Tự đặt khóa riêng khi triển khai |
| ACCESS_TOKEN_TTL | 15m | Hạn access token |
| REFRESH_TOKEN_TTL_DAYS | 30 | Số ngày hiệu lực của refresh token |
| BCRYPT_ROUNDS | 10 | Chi phí băm mật khẩu |
| CORS_ORIGIN | * | Nguồn web được phép, hỗ trợ danh sách phân tách bằng dấu phẩy |
| TZ_OFFSET_MINUTES | 420 | Độ lệch UTC+7 dùng tính kỳ nhiệm vụ |
| REQUIRE_FULL_CLEAR | true | Yêu cầu đủ số quái để chấp nhận thắng PvE |
| RANK_POINTS_WIN | 20 | Điểm cho trận PvE thắng. PvP tính riêng trong zones.js |

## Lệnh cần phân biệt

| Lệnh trong monster-wars-api | Tác dụng |
| --- | --- |
| npm run dev / npm start | nodemon tự chạy lại khi sửa mã / chạy server bằng Node |
| npm run db:generate | Sinh Prisma Client từ schema |
| npm run db:studio | Xem và có thể chỉnh bản ghi bằng Prisma Studio |
| npm run db:push | Đồng bộ schema trực tiếp. Đọc cảnh báo mất dữ liệu trước khi tiếp tục |
| npm run db:migrate / npm run db:deploy | Tạo và áp dụng migration khi phát triển / áp dụng migration đã có |
| npm run db:seed | Nạp danh mục, quái, kỹ năng và tiến trình |
| npm run db:reset | Có thể xóa dữ liệu. Tránh dùng để xử lý lỗi đăng nhập hoặc XAMPP |

## Unity, package và bản Windows

- [manifest.json](../Packages/manifest.json) khai báo Input System 1.20.1, URP 17.6.0 và uGUI 2.5.0. Unity MCP dùng URL Git. Xem [packages-lock.json](../Packages/packages-lock.json) khi hai máy resolve khác nhau. DOTween nằm trong Assets/Plugins.
- [ProjectSettings.asset](../ProjectSettings/ProjectSettings.asset) chứa Player Settings. Game đọc Keyboard.current của Input System. [Physics2DSettings](../ProjectSettings/Physics2DSettings.asset) điều khiển ma trận va chạm. [TagManager](../ProjectSettings/TagManager.asset) quản lý tag và sorting layer.
- [EditorBuildSettings](../ProjectSettings/EditorBuildSettings.asset) bật 15 scene, bắt đầu bằng LoadingScene. Thoát Play Mode, chọn **Monster Wars → Build → Windows x64**. [WindowsRelease.cs](../Assets/Editor/WindowsRelease.cs) ghi Builds/Windows/MonsterWars.exe và Logs/WindowsRelease.txt. Giữ thư mục dữ liệu và DLL cùng file exe. API và DB chạy riêng.
- Đăng xuất để đổi máy chủ. Ở màn hình đăng nhập, nhập địa chỉ API và bấm **Kiểm tra**. Kết quả thành công từ /health có status ok và arena ws-v1. Game lưu địa chỉ sau khi kiểm tra hoặc đăng nhập thành công. Khóa đăng nhập và dữ liệu cache phân theo địa chỉ. Tham số -mwServer được ưu tiên và khóa ô địa chỉ cho lần chạy đó.
- Chơi trong LAN bằng hai tài khoản. Máy khách có thể chạy `.\MonsterWars.exe -mwServer http://192.168.1.10:3000` với IP thực của máy chủ. Kiểm tra /health từ máy khách trước. Chỉ dùng HTTP trên mạng riêng tin cậy. Không cần mở MySQL cho máy chơi.
- Library và Temp do Unity tạo. Logs chứa chẩn đoán, Builds chứa kết quả đóng gói. UserSettings và .vscode phụ thuộc máy. node_modules được khôi phục bằng npm ci. Không lấy các thư mục này làm nguồn thay thế Assets, Packages, ProjectSettings hay mã API.
