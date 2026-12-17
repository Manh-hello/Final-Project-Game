# Rà soát logic và trải nghiệm quay lại chơi

[Mục lục](README.md) · [Luật chiến đấu](chien-dau.md) · [Dữ liệu](database.md)

Phạm vi là mã tại `8bc18cd`, danh mục MySQL cục bộ và mô phỏng hàm Node với dữ liệu giả. Các con số dưới đây mô tả luật game, chưa phải thống kê hành vi của người chơi thật. Chưa chạy lại Play Mode hoặc thử ngắt mạng giữa hai máy trong đợt rà soát này.

## Cập nhật ngày 17/12/2026

Các phân tích bên dưới ghi lại phiên bản trước cập nhật. Xem [luật mới và cách kiểm thử](hoat-dong.md) để đối chiếu với mã hiện tại.

## 1. Những việc cần sửa trước khi mở rộng nội dung

### 1.1. Thưởng PvP phụ thuộc lần đồng bộ cuối

**Rủi ro cao, xác định qua mã.** [zones.js](../monster-wars-api/src/routes/zones.js) tính kết quả cho cả phòng trong advance nhưng snapshot chỉ gọi deposit cho người đang gửi yêu cầu. Trạng thái paid, bag và phòng nằm trong RAM. Nhánh join chỉ nối lại phòng trước giờ hết trận. Nếu mất mạng ngay trước khi nhận kết quả rồi vào lại qua menu, người chơi có thể vào phòng mới, không có cách lấy lại thưởng cũ qua giao diện. [Duel](../Assets/Scripts/Gameplay/BattleZones.cs) cũng kết thúc sau 5 lần đồng bộ thất bại. Nếu server đã ghi thành công mà chỉ mất phản hồi, ví có thể đã tăng.

- Chốt từng người đủ điều kiện ở máy chủ, phân biệt bấm rời trận và rớt mạng. Lưu kết quả bền vững với khóa duy nhất theo trận và tài khoản. Ghi ví, vật phẩm và trạng thái đã nhận trong cùng giao dịch. Cho phép đọc lại biên nhận.
- Thử A mất kết nối ở giây 74, B vẫn kết nối. Khi A đăng nhập lại, cả hai xem được kết quả, mỗi người chỉ được phát thưởng một lần. Thử thêm mất phản hồi sau khi giao dịch đã ghi.

### 1.2. Có thể mất vật phẩm hoặc nhận thông báo nhiều hơn số thực nhận

**Đã mô phỏng phần tính toán.** [inventory.js](../monster-wars-api/src/routes/inventory.js) trừ tinh thể trước khi gọi [addPetExp](../monster-wars-api/src/services/pets.js). Hàm này đưa EXP về 0 khi đã cấp 100. Thử cộng 50 EXP cho thú cấp 100 cho kết quả không tăng cấp và EXP vẫn bằng 0. Client vẫn cho dùng tinh thể ngoài trận.

**Túi gần đầy.** [addItem](../monster-wars-api/src/services/inventory.js) giới hạn số lượng ở maxStack. Thử 998 quả cộng 4 được 999. [Vaults](../Assets/Scripts/Gameplay/BattleZones.cs) hiện số cấu hình của rương, còn deposit theo dõi nhiệm vụ bằng số dự kiến. Trong trường hợp này UI báo 4 nhưng chỉ nhận 1. Luồng rơi đồ PvE cũng ghi số lượng trước khi xét dung lượng còn trống.

- Chặn dùng EXP ngoài trận ở cấp tối đa, vẫn cho đổi lấy MP trong trận. Trả về lượng thực nhận và phần dư từ dịch vụ cộng đồ. Hiển thị đúng số ghi vào kho, dùng cùng số này cho tiến độ và lịch sử.
- Thử kho 998/999, 999/999, thú cấp 99 sát mốc và cấp 100. Kiểm tra cả nhận rương, kết thúc PvE và dùng từ túi.

### 1.3. Thành tựu và nhiệm vụ không thể hoàn tất

**Đã đối chiếu DB.** [pets_5](../monster-wars-api/prisma/seed.js) cần 5 loài nhưng danh mục chỉ có 3. [grantPet](../monster-wars-api/src/services/pets.js) không cấp trùng. Mỗi thú có ba bậc nên một tài khoản hiện có tối đa 6 lần tiến hóa. Sau lần cuối, nhiệm vụ tuần weekly_evolve_1 vẫn có thể hiện dù không còn thú để tiến hóa.

- Đổi mục tiêu sưu tầm thành 3 loài, sửa mô tả, cập nhật dữ liệu hiện có và đồng bộ thành tựu cho tài khoản đủ điều kiện. Giữ nguyên lịch sử đã nhận.
- Khi không còn thú tiến hóa, chuyển sang mục tiêu lặp được như mở đủ ba rương trong hai lần đi hang. Kiểm tra tuần mới với tài khoản đã đạt tối đa.

### 1.4. Quà ngày phụ thuộc cách đăng nhập

[auth.js](../monster-wars-api/src/routes/auth.js) trao tinh thể khi đăng nhập bằng mật khẩu. [LoadingScreen](../Assets/Scripts/UI/LoadingScreen.cs) kiểm tra phiên có sẵn bằng /me, làm mới bằng /refresh khi cần. Hai đường này không trao quà. Sổ tay hiện có mô tả điều kiện mật khẩu, vì vậy đây là bất tiện thiết kế.

- Hiển thị một nút nhận quà trong menu, chỉ cho nhận một lần theo tài khoản và ngày UTC+7. Dùng chung quy tắc cho đăng nhập mới và phiên đã lưu.
- Thử mở lại hôm sau khi token còn hiệu lực, đăng nhập lại lần nữa và mở cùng tài khoản trên hai máy. Tổng thưởng ngày vẫn là một.

## 2. Công bằng trong đấu trường

| Quan sát | Tác động | Thay đổi đề xuất |
| --- | --- | --- |
| [PvE](../monster-wars-api/src/routes/sessions.js) cộng 20 điểm thắng theo cấu hình đang dùng. [PvP](../monster-wars-api/src/routes/zones.js) cộng tối đa 22 vào cùng rankPoints. [Bảng hạng](../monster-wars-api/src/routes/maps.js) xét thêm totalWins của PvE | Hai trận thắng rừng được 40 điểm, cao hơn một lần nhất đấu trường | Giữ điểm cũ là danh vọng chung, thêm bảng PvP riêng và lịch sử trận |
| Mô phỏng hai người, một bên gây 16 sát thương, không ai hạ đối thủ. Bên dẫn nhận 10 điểm. Khi có gây sát thương, hạng sau cũng luôn được cộng | Điểm phản ánh số lượt tham gia nhiều hơn khả năng thắng đối thủ | Chỉ tính xếp hạng khi có ít nhất hai người tham chiến thực sự. Xác định rõ điều kiện hòa, bỏ trận và thời lượng tối thiểu |
| Ghép theo thời gian và chỗ trống. [fighter.js](../monster-wars-api/src/services/fighter.js) giữ chỉ số tiến trình | Rồng cấp 1 bậc 1 có 120 HP. Rồng cấp 25 bậc 3 có 576 HP trước trang bị, gấp 4,8 lần | Thử chuẩn hóa cấp và bậc riêng cho đấu hạng, giữ đặc trưng loài. Khi lượng người thấp, ưu tiên một hàng chờ chung |
| Một người luyện tập vẫn có thể nhặt đồ và được lưu khi kết thúc. Mô phỏng một người cho 0 điểm và 1 quả trong bag | Chế độ luyện tập cạnh tranh trực tiếp với mục tiêu đi hang | Công bố rõ thưởng luyện tập, cân nhắc giới hạn hoặc dùng vật phẩm thử chỉ có hiệu lực trong trận |
| PvE tính sát thương theo tọa độ hiệu ứng qua thời gian. PvP kiểm tra ngay trong strike rồi mới hiển thị DuelFx | Đạn có thể gây sát thương trước khi hình ảnh tới đích | Chọn cơ chế trúng ngay hoặc có thời gian bay cho từng chiêu. Đồng bộ dấu hiệu ra đòn, thời điểm trúng và phản hồi HP |

Trước khi mở bảng thi đấu công khai, cần củng cố xác nhận kết quả. PvE kiểm tra số quái và trạng thái phiên, còn hang kiểm tra thứ tự rương, mã quái và thời gian. Cả hai vẫn dựa vào thông tin chiến đấu do client báo. Không dùng trực tiếp kết quả này để xác định thứ hạng PvP.

## 3. Nhịp tiến bộ và lý do quay lại

Tính theo [công thức EXP](../monster-wars-api/src/utils/leveling.js) và dữ liệu MySQL. Giả định thắng, hạ đủ quái, dùng cùng thú, chưa cộng tinh thể, vật phẩm ngẫu nhiên hoặc nhiệm vụ.

| Bản đồ | Cấp đề xuất | EXP mỗi trận | Coin mỗi trận |
| --- | ---: | ---: | ---: |
| Rừng nguyên sinh | 1 | 149 | 171 |
| Sa mạc tử địa | 10 | 219 | 321 |
| Băng nguyên | 20 | 349 | 571 |

Thắng rừng lần đầu đưa thú từ cấp 1 lên cấp 2, dư 49 EXP và mở sa mạc. Nếu thắng tiếp sa mạc thì tổng 368 EXP, đạt cấp 3 và có thể mở băng nguyên. Cấp đề xuất chỉ là gợi ý. Mốc tiến hóa đầu cần 2.700 EXP tích lũy, tương đương 19 lần thắng nếu chỉ chơi rừng và không dùng tinh thể. Mốc cấp 25 cần tổng 16.200 EXP. Đây là phép tính minh họa, chưa đo thời gian thực tế để tiến hóa.

### Ưu tiên theo hành trình

1. **Trận đầu.** Sau chiến thắng, hiện thú mới, thanh EXP tới cấp kế và một hành động tiếp theo như thử Sói, đeo bùa hoặc mở rương. Hiển thị cấp đề xuất ở thẻ map, kèm một đường quay về nếu thấy quá khó. Tránh khóa cứng thêm khi chưa đo tỷ lệ thua.
2. **Lần quay lại.** Đưa mục tiêu gần nhất lên menu, chẳng hạn còn thiếu 1 đá để nâng chiêu và nút đi tới hang. Đổi nhãn “đá” ở nhiệm vụ thành “gem” nếu phần thưởng là gems. Ghi đầy đủ “đá cường hóa” trên nút nâng chiêu.
3. **Sau khi có đủ ba thú.** Tận dụng sổ quái, thử thách boss luân phiên hoặc hoàn thành map bằng loài khác. Thử thưởng ngoại hình, hiệu ứng hoặc danh hiệu để kiểm soát chênh lệch sức mạnh. Tận dụng ba map hiện có trước khi tạo thêm map.
4. **Khi ít người chơi.** Kết thúc lượt chờ với lựa chọn tiếp tục tìm, luyện tập hoặc trở về. Cho phép mời bạn vào phòng riêng không tính hạng. Không buộc người chơi chờ hết một trận solo mới được tìm đối thủ.

## 4. Đo trước khi quyết định mở rộng

Chưa có dữ liệu cohort trong lần rà soát này. Không thể kết luận nguyên nhân người chơi thực sự rời game từ mã nguồn.

- Ghi sự kiện lần đầu mở game, vào trận, kết thúc kèm kết quả và lý do thoát, lần nâng kỹ năng đầu, lần tiến hóa đầu, chờ PvP, số đối thủ thật và xác nhận đã nhận thưởng. Dùng định danh nội bộ, tránh ghi email, mật khẩu và token.
- Tính D1 và D7 bằng số người mới có phiên chơi vào đúng ngày thứ 1 hoặc 7 sau ngày đầu chia cho số người mới của cùng ngày gốc. Dùng cùng múi giờ, chỉ tính nhóm đã đủ thời gian quan sát. Không dùng riêng lastLoginAt vì phiên tự đăng nhập sẽ bị bỏ sót.
- Theo dõi thêm tỷ lệ kết thúc trận đầu, tỷ lệ chơi trận thứ hai, thời gian tới lần nâng đầu, tỷ lệ phòng có đối thủ thật, chênh lệch cấp và số trận xong chưa phát thưởng.
- So sánh từng thay đổi trên cùng phiên bản cân bằng, tách tài khoản thử. Khi mẫu nhỏ, kết hợp quan sát người mới chơi với số đếm tuyệt đối, tránh kết luận từ vài phần trăm biến động.
