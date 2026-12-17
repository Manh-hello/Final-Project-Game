# Giai đoạn 3 · Phát triển nhân vật

[Mục lục](README.md) · [API](api.md) · [Cơ sở dữ liệu](database.md)

## Thú và kỹ năng

Mở **Thú của tôi**, chọn một trong bốn biểu tượng để xem chiêu. Bảng bên phải tính theo PvE và trang bị hiện tại. DMG là sát thương đánh thường lên mục tiêu trung tính trước chí mạng. Chọn **Nâng cấp** để so sánh chỉ số trước khi trả coin và đá cường hóa. Lượng hồi máu của Hoa hồi phục tăng 2 điểm phần trăm mỗi cấp. Các đòn tấn công tăng thêm 12% sát thương cơ sở mỗi cấp chiêu. Tốc độ đạn, MP và hồi chiêu giữ nguyên.

Thắng Băng nguyên ở bất kỳ độ khó nào để nhận **Bạch Hổ Băng**. Ba bậc dùng ba tư thế từ bộ hình Cub. Chiêu gồm Vuốt tuyết, Nanh băng, Sóng lạnh và Bão tuyết. Nanh và Sóng làm chậm, Bão gây choáng. Mỗi lần tiến hóa cộng 2 MP hồi mỗi giây. Biểu tượng, hiệu ứng và âm thanh dùng lại bộ Sói.

[PetDetails.cs](../Assets/Scripts/Data/PetDetails.cs) dựng giao diện. [BattleCatalog.cs](../Assets/Scripts/Gameplay/BattleCatalog.cs) lấy khung hình. [depth.js](../monster-wars-api/prisma/depth.js) tạo danh mục và cấp thú cho tài khoản cũ đủ điều kiện.

## Trang bị

Mở **Sổ tay → Trang bị → Cường hóa**. Lên mức +n tốn 150 × n coin và n đá cường hóa. Tối đa +5. Mức cường hóa đi theo món đồ khi tháo ra hoặc đổi thú.

| Món | Độ hiếm | Cơ bản | Mỗi cấp |
| --- | --- | --- | --- |
| Bùa hộ mệnh | Thường | 15 HP | 5 HP |
| Ngọc cổ thụ | Hiếm | 30 MP | 6 MP |
| Giày cát | Sử thi | 1 tốc độ | 0,2 tốc độ |
| Bùa băng | Huyền thoại | 35 HP | 5 HP |

Mặc ba món cuối kích hoạt **Bộ tam cảnh** cộng 50 HP và 5 điểm phần trăm chí mạng. Tháo một món sẽ mất thưởng bộ. Xem [gear.js](../monster-wars-api/src/services/gear.js). Đấu trường bỏ chỉ số trang bị.

## Độ khó và nguyên tố

Nút **Độ khó** phía trên ba thẻ bản đồ áp dụng trong phiên chơi cho ba map PvE và Hang Ngọc Bích. Hệ số thưởng áp dụng cho EXP và coin cơ bản, hoặc số món trong rương hang sau làm tròn. Thưởng EXP vượt map lần đầu cộng riêng. Kỷ lục thời gian dùng chung cho ba mức.

| Mức | HP địch | Công địch | Thưởng |
| --- | ---: | ---: | ---: |
| Thường | ×1 | ×1 | ×1 |
| Khó | ×1,5 | ×1,3 | ×1,5 |
| Ác mộng | ×2,2 | ×1,7 | ×2,25 |

Hỏa (Rồng) → Mộc (Hoa) → Phong (Sói) → Băng (Hổ) → Hỏa. Theo chiều mũi tên, sát thương trực tiếp tăng 25%. Đánh ngược chiều giảm 15%. Các cặp khác giữ nguyên. Tính cho thú đánh quái và người chơi đánh nhau. Xem [luật máy chủ](../monster-wars-api/src/services/depth.js).

## Ngoại hình

Tại **Thú của tôi → Ngoại hình**, chọn riêng màu skin, danh hiệu và hào quang. Hai mốc mở khóa là 1 và 10 trận thắng PvE. Bấm **Lưu ngoại hình** để lưu chung trên tài khoản. Màu và hiệu ứng chỉ thay đổi hiển thị.

## Cài trên máy khác

Dừng API và sao lưu MySQL trước khi nâng cấp. Trong monster-wars-api, đối chiếu schema rồi chạy npm run db:push, npm run db:generate, node prisma/retention.js và node prisma/depth.js cho cơ sở dữ liệu cũ. Với cơ sở dữ liệu trống đã tạo schema, npm run db:seed gọi cả hai bước. Bật lại npm run dev. Hướng dẫn chạy [kiểm thử tích hợp](hoat-dong.md) áp dụng cho cả giai đoạn này.
