# Hoạt động và phần thưởng

[Mục lục](README.md) · [API](api.md) · [Database](database.md)

## Sổ tay

- **Hoạt động → Điểm danh** cho nhận một lần mỗi ngày theo múi giờ API. Bảy lần nhận tạo thành một chu kỳ. Nghỉ một ngày vẫn giữ tiến độ. Cách này thay quà tự phát khi đăng nhập bằng mật khẩu.
- **Mỗi ngày** có hai mục tiêu cố định và một nhiệm vụ chọn theo ngày. Shop giảm 20% giá coin cho một vật phẩm. Cùng ngày mọi tài khoản thấy cùng ưu đãi.
- **Mỗi tuần** tính số trận PvE hoàn thành ở các mốc 5, 12, 25. Mục tiêu tiến hóa đổi thành thắng 5 trận, giữ mã cũ để bảo toàn lịch sử.
- **Boss tuần** chọn một trong ba map PvE. Từ thứ Hai, cộng đồng cần thắng tổng cộng 5 lần ở map đó. Người có ít nhất một chiến thắng được nhận 450 coin và 8 gem một lần. Người chơi đóng góp bằng các trận riêng.
- **Xếp hạng → PvP** hiển thị trận gần nhất và tổng điểm mới. Bảng cũ giữ điểm lịch sử và tiếp tục cộng điểm PvE.

## Chiến đấu

- Thắng map lần đầu cộng thêm 150 EXP nhân với thứ tự map. Mốc sưu tập cần đủ ba loài. Thành tựu săn quái gồm 50, 100 và 500.
- PvP dùng cấp thú, kỹ năng và bậc tiến hóa 1. Bỏ chỉ số trang bị nhưng giữ đặc tính loài. Cần hai người gây sát thương và có hạ gục. Chỉ đấu sĩ hạ được đối thủ và không chủ động bỏ trận mới có điểm.
- [Máy chủ đấu trường](../monster-wars-api/src/routes/zones.js) chốt thưởng cả phòng khi hết giờ. Mỗi tài khoản có tối đa một biên nhận cho mỗi phòng. Phòng đang đấu vẫn ở RAM nên khởi động lại API giữa trận có thể làm mất trận chưa chốt.
- [Luật quà](../monster-wars-api/src/services/activities.js) và [mốc nhiệm vụ](../monster-wars-api/prisma/retention.js) nằm ở API. Giao diện nằm trong [FieldGuide.cs](../Assets/Scripts/Data/FieldGuide.cs).

## Cập nhật và kiểm tra

Trên máy khác đã có dữ liệu, sao lưu và dừng API. Trong thư mục monster-wars-api, kiểm tra thay đổi schema rồi chạy npm run db:push và node prisma/retention.js. Máy mới chạy seed đầy đủ đã bao gồm các mốc này.

Chỉ chạy [kiểm thử tích hợp](../monster-wars-api/test/retention.mjs) trên MySQL phát triển cục bộ đã có danh mục chuẩn. Test tạo hai tài khoản tạm, mô phỏng thời gian trong tiến trình Node, rồi xóa tài khoản thử. Từ PowerShell trong monster-wars-api chạy

```powershell
$env:MW_TEST_LOCAL='1'
node test/retention.mjs
Remove-Item Env:MW_TEST_LOCAL
npm run dev
```
