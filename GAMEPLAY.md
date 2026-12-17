# Monster Wars — chiến đấu trong Unity

## Chạy bản Windows x64

1. Bật MySQL trong XAMPP. Dùng database Monster Wars đã được thiết lập cho API.
2. Trong thư mục `monster-wars-api`, chạy `npm run dev` nếu API chưa chạy. Kiểm tra `http://127.0.0.1:3000/health` trả về `ok`.
3. Giải nén toàn bộ gói Windows và mở `MonsterWars.exe`. Giữ nguyên các tệp DLL và thư mục dữ liệu cạnh tệp thực thi. Bản này dùng API cục bộ trên cùng máy.
4. Để chạy ở chế độ cửa sổ, dùng `./MonsterWars.exe -screen-fullscreen 0 -screen-width 1280 -screen-height 720` trong PowerShell.

Để build lại, mở project trong Unity 6000.5.9f1, chờ biên dịch xong, thoát Play Mode và chọn **Monster Wars → Build → Windows x64**. Kết quả ở `Builds/Windows`, nhật ký ở `Logs/WindowsRelease.txt`. Build chỉ chứa client Unity. Không đưa tệp cấu hình bí mật của API vào thư mục phát hành.

Khi lưu trận, nếu API đã ghi kết quả nhưng kết nối bị gián đoạn, game đối chiếu mã trận với lịch sử. Nếu chưa xác nhận được, hãy giữ màn hình kết quả và chọn **Thử lại** sau khi kết nối phục hồi. Đóng game hoặc về menu lúc chưa lưu có thể làm mất kết quả.

## Sổ tay ở MainMenu

- **Sổ quái** hiển thị thông tin sau khi trận đấu đã được lưu. Chọn loài đã khám phá để xem chỉ số, bản đồ và tỉ lệ rơi đồ.
- **Trang bị** có ba ô dùng chung cho các thú trong tài khoản. Mặc bùa mới sẽ thay bùa cũ. Có thể đổi từ Kho đồ. Sau khi chuyển từ bản cũ, hãy đeo lại Bùa hộ mệnh một lần để lưu trên máy chủ.
- **Xếp hạng** có top 20 theo điểm và top 20 thời gian hoàn thành cho từng bản đồ.
- **Hằng ngày** hiển thị nhiệm vụ và cho nhận thưởng khi đủ điều kiện.

| Ô | Vật phẩm | Nguồn | Hiệu lực |
|---|---|---|---|
| Bùa | Bùa hộ mệnh | Khởi đầu | +15 HP |
| Bùa | Bùa băng | Khổng lồ băng | +35 HP |
| Ngọc | Ngọc cổ thụ | Cổ thụ | +30 MP |
| Giày | Giày cát | Hoàng đế cát | +1 tốc độ |

Mỗi trang bị boss được cấp khi hạ boss và lưu trận nếu tài khoản chưa sở hữu món đó.

## Tiến hóa

Trong **Thú của tôi**, chọn thú rồi nhấn **Tiến hóa** để xem trước. Bậc 2 cần cấp 10, 1.000 vàng và 3 đá tiến hóa. Bậc 3 cần cấp 25, 5.000 vàng và 10 đá. Mỗi lần tiến hóa cộng thêm 5 điểm phần trăm chí mạng cho Rồng, 5% hút máu cho Sói hoặc 2 MP mỗi đòn trúng cho Hoa ăn thịt. Chân dung và tư thế đứng thay đổi theo bậc. Di chuyển và tung chiêu dùng bộ hoạt ảnh gốc.

## Cập nhật máy chủ đã có dữ liệu

Với database đã có dữ liệu chiến đấu, dừng API rồi chạy `npx prisma generate` và `node prisma/progression.js` trong thư mục `monster-wars-api`. Khởi động lại bằng `npm run dev`. Script cập nhật thêm cột trạng thái trang bị nếu còn thiếu và thiết lập trang bị, tên tiến hóa, vật phẩm rơi của boss. Máy hiện tại đã được cập nhật.

## Điều khiển

Mở `LoadingScene`, đăng nhập rồi chọn bản đồ ở MainMenu. MySQL và Monster Wars API cần chạy trước khi vào trận.

| Điều khiển | Tác dụng |
|---|---|
| WASD hoặc phím mũi tên | Di chuyển. Giữ W hoặc ↑ để tránh bẫy trên mặt đất. |
| J, K, L, H | Dùng kỹ năng tương ứng với bốn ô bên phải. |
| Q hoặc nhấn biểu tượng trái cây | Dùng một trái, hồi tối đa 35% HP. Khi đầy máu sẽ không mất trái. |
| Esc hoặc nút II | Tạm dừng. Dùng Esc hoặc Tiếp tục để trở lại trận. |

Mỗi bản đồ gồm tiền tuyến, khu tinh anh và boss. Dọn hết quái trong khu vực để mở đường. Khi máu boss còn một nửa, tốc độ tấn công tăng. Vùng đỏ báo trước nơi đòn đánh hoặc bẫy sẽ trúng.

## Rương và hồi sinh

- Hai rương tự mở khi nhân vật đi qua. Mỗi rương hồi tối đa 25% HP và 40 MP, đồng thời cấp một trái dùng trong trận. Trái này tách biệt với vật phẩm trong túi đồ tài khoản.
- Rương đầu mở một lượt hồi sinh. Rương thứ hai cập nhật vị trí, không cộng thêm lượt. Khi vào khu giao tranh, điểm hồi sinh chuyển đến lối vào bên trong khu vực.
- Hồi sinh giữ số quái đã hạ, hồi đầy HP/MP, đặt lại hồi chiêu và miễn sát thương 3 giây. Chọn Kết thúc để ghi nhận trận thua. Khi hết lượt, trận tự kết thúc nếu HP về 0.
- Điểm hồi sinh, số trái và chuỗi hạ quái chỉ tồn tại trong trận hiện tại. Chuỗi hạ quái là chỉ báo trên màn hình, không cộng thêm vàng.

## Kết quả và âm thanh

Game gửi kết quả qua `/api/sessions/:id/finish`. Vàng, EXP, vật phẩm, thời gian trận và bản đồ được mở khóa lấy từ máy chủ. Thời gian do máy chủ đo nên gồm cả thời gian tạm dừng. Chọn Màn tiếp khi bản đồ kế tiếp đã mở khóa. Chơi lại bắt đầu một phiên mới.

Cài đặt âm thanh trong MainMenu áp dụng cho nhạc vùng, nhạc boss và hiệu ứng. Các bản nhạc và âm báo mới nằm ở `Assets/Resources/BattleAudio`. Thông số âm thanh nằm trong `audio-pack.json`.
