# Giai đoạn 4 · Đấu trường và co-op

[Mục lục](README.md) · [Chiến đấu](chien-dau.md) · [API](api.md)

## Chơi với bạn bè

1. Cả hai máy cần dùng chung một máy chủ API. Khi chơi LAN, xem [cấu hình địa chỉ máy chủ](cau-hinh.md). Đăng nhập bằng hai tài khoản khác nhau.
2. Từ menu, mở **Đấu trường** rồi chọn **Tạo phòng PvP** hoặc **Tạo phòng boss**.
3. Chủ phòng bấm **Sao chép mã** và gửi mã sáu số cho bạn. Người còn lại mở **Nhập mã phòng**, chọn **Dán mã** hoặc bấm các số, rồi bấm **Vào phòng**.
4. Phòng chờ tối đa hai phút. Khi có hai người, hệ thống đếm ngược 10 giây trước khi trận bắt đầu. Phòng nhận tối đa sáu người. Thời lượng đấu là 75 giây.

**Tìm trận hạng** ghép với phòng công khai cùng chế độ. **Tìm đồng đội** ghép vào trận boss công khai. Phòng riêng chỉ nhận người có mã. Đang trong trận thì vào lại đấu trường sẽ kết nối lại trận cũ. Chủ động rời trận sẽ mất thưởng.

## Mùa và luật chơi

- Mùa tính theo tháng dương lịch, múi giờ API mặc định UTC+7. Trận thuộc tháng kết thúc. Mỗi mùa cộng điểm riêng từ biên nhận đã lưu. Chuyển tháng không xóa lịch sử.
- Đấu trường đưa cấp thú, bậc tiến hóa và kỹ năng về 1, bỏ chỉ số trang bị và giữ đặc tính loài, tương khắc nguyên tố. Người chơi vẫn có thể dùng vật phẩm hồi phục theo giới hạn của đấu trường.
- Trận hạng cần ít nhất hai người gây sát thương và có hạ gục. Người hạ được đối thủ nhận 3 điểm mỗi mạng, tối đa 12 điểm từ mạng, cộng 10 điểm nếu đứng nhất hoặc 2 điểm ở hạng khác. Xếp hạng theo số hạ gục rồi sát thương.
- Co-op có một Cổ thụ chung với 650 HP mỗi người. Tránh vùng đỏ trước khi đòn đánh trúng. Boss tăng tốc ra đòn khi còn nửa máu. Hạ boss với ít nhất hai người gây sát thương để mỗi người tham chiến có sát thương nhận 2 đá cường hóa, tùy chỗ trống. Co-op và PvP riêng không tính điểm.
- **Xếp hạng mùa** hiển thị 20 người dẫn đầu và tổng điểm của bạn. **Lịch sử đấu** hiển thị tối đa 100 trận gần nhất đã chốt của mùa được chọn. Xem tháng khác bằng hai nút chuyển mùa.

## Điều khiển và kỹ năng

Rồng giữ W hoặc Space để bay, S để hạ độ cao. Các thú khác chỉ nhảy khi đứng trên mặt đất hoặc bậc. Bấm W, Space hoặc mũi tên lên để nhảy một lần. Giữ phím sẽ không tự nhảy tiếp. H đánh thường. J, K, L lần lượt dùng chiêu 1, 2, 3.

Cấp kỹ năng hiệu lực ở PvE bằng cấp đã học, giới hạn bởi cấp của thú sở hữu. Không thể mua cấp vượt quá cấp thú hoặc vượt 10. Nếu đã học cao hơn từ bản trước, cấp đã mua vẫn còn và tự có hiệu lực khi thú đủ cấp.

## Đồng bộ WebSocket

Các nhân vật khác có hai thanh trên đầu. HP đỏ và MP xanh hiện số hiện tại/tối đa từ máy chủ (hp, maxHp, mp, maxMp). Thanh ẩn khi nhân vật bị hạ hoặc ngắt kết nối.

Sau khi vào phòng qua POST /api/zones/join, [ArenaConnection.cs](../Assets/Scripts/Gameplay/ArenaConnection.cs) mở /api/zones/ws với Authorization Bearer. [arenaSocket.js](../monster-wars-api/src/arenaSocket.js) xác thực tài khoản và quyền vào phòng. Mỗi lệnh có room, dx, dy, cast (-1 khi không tung chiêu) và stamp tùy chọn để đo ping. Máy chủ gửi trạng thái mỗi 40 ms. Client chỉ hiển thị bản mới nhất. Bản cũ vẫn dùng được POST /api/zones/sync, bản mới dùng đường dẫn này khi chủ động rời.

Khi socket đóng hoặc 4 giây không nhận trạng thái, game thử nối lại tối đa 6 lần. Sau 3 giây không có lệnh, đối thủ tạm ẩn nhân vật. Trận đấu vẫn tiếp diễn, khi trở lại máy chủ gửi lượng máu và kết quả hiện tại. Lúc đưa lên Internet cần HTTPS và chuyển tiếp kết nối WSS tới đúng tiến trình giữ phòng.

## Triển khai và kiểm thử

[ArenaPanel.cs](../Assets/Scripts/Data/ArenaPanel.cs) hiển thị sảnh và lịch sử. [BattleZones.cs](../Assets/Scripts/Gameplay/BattleZones.cs) đồng bộ người chơi, boss và cảnh báo. [arena.js](../monster-wars-api/src/services/arena.js) xử lý phòng và mùa. [zones.js](../monster-wars-api/src/routes/zones.js) tính sát thương và chốt thưởng. [maps.js](../monster-wars-api/src/routes/maps.js) trả bảng xếp hạng và lịch sử.

Dùng một tiến trình API cho các máy chơi cùng nhau. Phòng đang chạy ở RAM, khởi động lại API sẽ ngắt trận. Biên nhận đã chốt lưu trên MySQL. Không cần đổi schema sau giai đoạn 3. Xem [kiểm thử tích hợp](hoat-dong.md) để thử trên database phát triển.
