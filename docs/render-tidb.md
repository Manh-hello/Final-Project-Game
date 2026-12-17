# Đưa Monster Wars lên Render và TiDB Cloud

[Mục lục](README.md) · [Cấu hình local](cau-hinh.md) · [Đấu trường](dau-truong.md)

Hướng dẫn tạo máy chủ mới, dùng dữ liệu game từ seed. Tài khoản và tiến trình trên XAMPP vẫn ở máy cũ. Muốn giữ dữ liệu người chơi, hãy sao lưu, thử nhập vào database riêng và kiểm tra số bản ghi trước khi chuyển người chơi sang máy chủ mới.

## 1. TiDB Cloud

1. Vào [TiDB Cloud](https://tidbcloud.com/), tạo Starter tương thích **MySQL**. Chọn khu vực gần người chơi và Render, ví dụ Singapore nếu cả hai hỗ trợ.
2. Trong SQL Editor tạo database trống bằng lệnh dưới đây.

```sql
CREATE DATABASE monster_wars CHARACTER SET utf8mb4;
```

3. Mở **Connect**, chọn Public, nhánh main, cấu hình Prisma. Giữ nguyên tiền tố tên người dùng, host và port được cấp. Đổi phần tên database thành `monster_wars`. Mã hóa ký tự đặc biệt của mật khẩu theo URL một lần. Giữ TLS và các tham số chứng chỉ của nhà cung cấp. Xem [kết nối công khai](https://docs.pingcap.com/tidbcloud/connect-via-standard-connection-serverless/) và [ví dụ Prisma](https://docs.pingcap.com/tidbcloud/integrate-tidbcloud-with-netlify/).
4. Trong Networking, giới hạn [firewall của TiDB](https://docs.pingcap.com/tidbcloud/configure-serverless-firewall-rules-for-public-endpoints/) cho IP công khai của máy khởi tạo và [các dải IP đi ra của Render](https://render.com/docs/outbound-ip-addresses/) ở mục Connect → Outbound của service. Gỡ luật cho phép mọi IP sau khi thêm các luật cần thiết. Không cần cho IP của người chơi kết nối SQL.

Ví dụ định dạng, không dùng nguyên văn.

```text
mysql://PREFIX.USER:PASSWORD_ENCODED@HOST:4000/monster_wars?sslaccept=strict
```

## 2. Khởi tạo một lần từ máy phát triển

Dừng API trước khi cập nhật DB. Dùng PowerShell 7 mới, chạy từ gốc repo. Nhập URL quản trị tạm thời khi được hỏi. Các lệnh này không sửa file .env local. Kiểm tra host và tên database in ra trước khi xác nhận. Chỉ dùng với database mới.

```powershell
Set-Location monster-wars-api
npm ci --include=dev
if ($LASTEXITCODE) { throw "npm ci lỗi" }
$env:DATABASE_URL = Read-Host "Dán URL Prisma TiDB" -MaskInput
try {
    $u = [Uri]$env:DATABASE_URL
    if ($u.Scheme -ne "mysql" -or $u.Host -notlike "*.tidbcloud.com" -or $u.AbsolutePath -ne "/monster_wars" -or $u.Query -notmatch "sslaccept=strict") { throw "Kiểm tra lại URL TiDB và TLS" }
    Write-Host $u.Host $u.AbsolutePath
    if ((Read-Host "Gõ YES nếu đây là database mới") -ne "YES") { throw "Đã dừng" }
    npm run db:generate
    if ($LASTEXITCODE) { throw "Lỗi tạo Prisma Client" }
    npm run db:push
    if ($LASTEXITCODE) { throw "Lỗi tạo bảng" }
    npm run db:seed
    if ($LASTEXITCODE) { throw "Lỗi nạp dữ liệu" }
} finally {
    Remove-Item Env:DATABASE_URL
}
```

Đợi thông báo `Seed xong.` rồi kiểm tra bảng qua TiDB. Nếu có cảnh báo mất dữ liệu, dừng lại để kiểm tra đích. Repo dùng [schema Prisma](../monster-wars-api/prisma/schema.prisma) và [seed](../monster-wars-api/prisma/seed.js), chưa có thư mục migrations. Không chạy reset hay seed tự động mỗi lần deploy. Mở lại API local bằng `npm run dev` nếu cần.

## 3. Render

Mở [Render Dashboard](https://dashboard.render.com/), chọn New → Web Service, kết nối GitHub và chọn Manh-hello/Final-Project-Game. Xem [cấu hình Web Service](https://render.com/docs/web-services).

| Mục | Giá trị |
| --- | --- |
| Branch | main |
| Root Directory | monster-wars-api |
| Runtime | Node |
| Build Command | `npm ci --include=dev && npm run db:generate` |
| Start Command | `npm start` |
| Health Check Path | /health |
| Instances | 1 |

Thêm biến ở Environment, nhập giá trị trực tiếp, không kèm dấu nháy.

| Biến | Giá trị |
| --- | --- |
| NODE_ENV | production |
| NODE_VERSION | 22 |
| DATABASE_URL | URL Prisma trỏ tới monster_wars. Nên dùng user riêng chỉ có quyền đọc và ghi dữ liệu game. |
| JWT_SECRET | Khóa ngẫu nhiên riêng, giữ cố định qua các lần deploy. |
| TZ_OFFSET_MINUTES | 420 |

Tạo khóa ở terminal riêng bằng `node -e "console.log(require('node:crypto').randomBytes(48).toString('hex'))"`. Không đưa khóa hoặc URL SQL vào Git, Unity, ảnh chụp hoặc log công khai. Render tự cấp PORT. Bấm Create Web Service, kiểm tra Logs và đợi Live.

## 4. Kiểm tra sau deploy

Thay địa chỉ bên dưới bằng URL thật của service.

```powershell
$server = "https://ten-service.onrender.com"
Invoke-RestMethod "$server/health"
(Invoke-RestMethod "$server/api/catalog/pets").pets | Select-Object code
```

- Health trả status ok và arena ws-v1. Danh sách thú phải có dữ liệu mới xác nhận API đọc được TiDB.
- Đăng xuất ở game, điền URL HTTPS gốc ở màn hình đăng nhập rồi bấm Kiểm tra. Không thêm /api hay :3000. Đăng ký hai tài khoản, tạo phòng và nhập mã sáu số trên máy kia. Xác nhận HP và MP thay đổi khi hai người dùng chiêu.
- [WebSocket trên Render](https://render.com/docs/websocket) dùng chung service với API. Unity tự dùng WSS cho URL HTTPS. Phòng nằm trong RAM, nên giữ một tiến trình và tránh deploy giữa trận. [Gói Free](https://render.com/docs/free) có thể ngủ sau 15 phút không có lưu lượng đến. Nếu lần đầu bị timeout, mở /health đợi dịch vụ thức rồi thử lại.
- Nếu health OK nhưng danh sách thú lỗi, kiểm tra DATABASE_URL, TLS, quyền, luật IP và seed. Nếu kết nối thành công nhưng khác phòng, kiểm tra hai người dùng cùng URL, hai tài khoản riêng và cùng mã phòng.
