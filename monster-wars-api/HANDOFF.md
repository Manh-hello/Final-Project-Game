# Bàn giao tích hợp Unity – Monster Wars API

## Đã cập nhật

- `MonsterWarsApiClient` gọi REST bằng `Authorization: Bearer <accessToken>`, đăng nhập/đăng ký và lưu token.
- Màn đăng ký cho chọn Dragon, Wolf hoặc CarnivorousPlant; gửi `starterPetCode`. LoadingScene kiểm tra access token đã lưu qua `/api/me`, xóa token hết hạn và mở đăng nhập/đăng ký. Seed đánh dấu cả ba là thú khởi đầu hợp lệ và backend chỉ cấp thú đã chọn.
- Tài khoản mới được seed một lượng vật phẩm để thử kho đồ. `/api/inventory/use` hỗ trợ `grant_exp`; hồi HP/mana chỉ dùng trong trận theo API.
- Các scene Profile, Player, Quest, Achievement và Inventory tải lần lượt `/api/me`, `/api/pets`, `/api/quests`, `/api/achievements` và `/api/inventory`.
- Bố cục mới không còn vẽ panel IMGUI che game. Profile cập nhật text trong các ô hiện hữu; thú đặt chữ và vùng bấm trên danh sách trong BGPlayer; quest/thành tựu dùng các hàng `AchRow1–5`; vật phẩm dùng ô lưới và vùng chi tiết/dùng đã vẽ trong BGBag. Các nút back, trang, chọn thú, nhận thưởng, lọc loại và dùng XP crystal được nối.
- Các nền được ánh xạ vào scene: BGPlayer, BGProfile, BGAchievement (Quest và Achievement), BGBag, BGMain và BGFlash.
- Nút bánh răng ở MainMenu mở panel cài đặt trong khung trống bên phải của BGMain; panel có bật/tắt âm thanh, đóng panel và đăng xuất. Đăng xuất xóa access/refresh token cùng username cục bộ, gọi `/api/auth/logout` để thu hồi refresh token rồi trở về LoadingScene.
- Thêm xử lý token hết hạn, công cụ Editor `Monster Wars > Clear local API session`, JSON replacer chuyển Prisma BigInt thành chuỗi, và ba prefab thú Dragon/Wolf/CarnivorousPlant.

## Chạy cục bộ

API đã được khởi động lại bằng `npm run dev` tại `http://localhost:3000`. Client Unity cũng cấu hình cổng 3000.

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

1. Đăng nhập lại từ LoadingScene để kiểm tra dữ liệu trên BGProfile/BGPlayer/BGAchievement/BGBag.
2. Kiểm tra thao tác claim nhiệm vụ/thành tựu và dùng XP crystal trong Unity; API GET đã xác nhận seed và payload.
3. Kiểm tra lại UI ở độ phân giải thực tế, đặc biệt vị trí các text slot Player/Inventory trên BGPlayer và BGBag.
