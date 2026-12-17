# Monster Wars — chiến đấu trong Unity

## Chạy bản Windows x64

1. Bật MySQL trong XAMPP. Dùng database Monster Wars đã được thiết lập cho API.
2. Trong thư mục `monster-wars-api`, chạy `npm run dev` nếu API chưa chạy. Kiểm tra `http://127.0.0.1:3000/health` trả về `ok`.
3. Giải nén toàn bộ gói Windows và mở `MonsterWars.exe`. Giữ nguyên các tệp DLL và thư mục dữ liệu cạnh tệp thực thi. Mặc định game dùng API trên cùng máy.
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

## Hang Ngọc Bích và Đấu trường Thiên Vân

Chọn **Khai thác** hoặc **Đấu hạng** ở hai bên nút Sổ tay. Dùng WASD hoặc phím mũi tên để di chuyển, W để vượt bậc. J, K, L và H kích hoạt các kỹ năng theo thứ tự trên màn hình.

- **Hang Ngọc Bích** có 3 rương. Hạ Nấm tinh thường cấp 3, Cóc độc hiếm cấp 8 và Cổ thụ sử thi cấp 15 rồi đến gần từng rương. Ba rương lần lượt cho 4 quả hồi phục, 3 tinh thể EXP và 2 đá cường hóa. Đồ được lưu ngay khi mở rương.
- **Đấu trường Thiên Vân** ghép tối đa 6 tài khoản trong 10 giây. Giao chiến 75 giây, hồi sinh sau 3 giây. Hướng di chuyển ngang quyết định hướng đánh. Xếp hạng theo số mạng, sau đó theo sát thương. Có gây sát thương mới nhận điểm. Mỗi mạng cộng 3 điểm (tối đa 12), đứng đầu được thêm 10 điểm và các vị trí sau thêm 2 điểm. Chơi một mình để luyện tập. Xem điểm chung với PvE trong **Sổ tay → Xếp hạng**.
- Tài nguyên xuất hiện ngẫu nhiên theo thời gian và khi hạ đối thủ. Chạm vào để nhặt và chờ bảng kết quả để lưu. Rời đấu trường sớm mất thưởng. Phòng nằm trong bộ nhớ của một tiến trình API, khởi động lại API sẽ hủy các trận chưa lưu.
- **B** mở túi đồ. Chọn quả hồi 30 HP hoặc dùng tinh thể để hồi 40 MP thay vì tăng EXP. Dùng nút trừ và cộng để đổi số lượng, tối đa 10 món mỗi lần. Trong PvP trận vẫn chạy và chỉ dùng được 1 món mỗi 8 giây. Q dùng quả từ rương riêng của ba bản đồ cày cấp.
- **Cây** có thêm 40% HP cơ bản, hồi 1,2% HP mỗi giây và gây 68% sát thương gốc. **Rồng** thêm 22% sát thương và có 20% chí mạng cơ bản. **Sói** thêm 1 tốc độ, 28% chí mạng và có kỹ năng hút máu.
- Đeo trang bị trước khi vào trận. Bùa cho 15 hoặc 35 HP, ngọc cho 30 MP và giày cộng 1 tốc độ. Trang bị cùng ô thay thế nhau.

### Chơi trên hai máy trong LAN

1. Chỉ máy chủ cần chạy MySQL và API. Dùng `ipconfig` trên máy đó để xem IPv4 mạng nội bộ. Kiểm tra từ máy khách bằng trình duyệt, ví dụ `http://192.168.1.10:3000/health`. Thay IP ví dụ bằng IP thật của máy chủ. Chỉ dùng HTTP trên mạng riêng tin cậy.
2. Dùng cùng phiên bản game trên cả hai máy. Trên máy chủ mở game bình thường. Trên máy khách mở PowerShell tại thư mục chứa game và chạy `.\MonsterWars.exe -mwServer http://192.168.1.10:3000`. Truyền tham số này mỗi lần mở game từ máy khách.
3. Đăng nhập hai tài khoản khác nhau. Bấm **Đấu hạng** trong cùng khoảng chờ 10 giây. Khi vào đúng phòng, cả hai người sẽ thấy hai thú trên sân. Nếu đã bắt đầu hoặc phòng đầy, máy chủ sẽ ghép người đến sau vào phòng khác.

## Cửa hàng

Ở menu chính, chọn **SHOP**. Chọn vật phẩm, chỉnh số lượng bằng − hoặc + rồi chọn một mức giá bằng coin hoặc gem. Kiểm tra tổng tiền và nhấn **Xác nhận**. Mỗi lần có thể mua tối đa 99 món trong giới hạn túi. Mỗi trang bị chỉ được sở hữu một bản. Vào **Túi đồ → Trang bị** để đeo sau khi mua.

Giá và số dư lấy từ API. Máy chủ kiểm tra giá, số lượng, số dư và lần mua gần nhất trước khi ghi giao dịch. Nếu mất kết nối khi thanh toán, mở lại SHOP để kiểm tra số dư và số lượng đã có trước khi mua tiếp.
