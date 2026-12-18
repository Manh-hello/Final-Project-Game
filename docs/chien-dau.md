# Chiến đấu, bản đồ và cân bằng

[← Mục lục](README.md) · [Scene rừng](scenes/GamePlayMap1.md) · [Hang](scenes/CrystalMine.md) · [Đấu trường](scenes/CrystalArena.md)

## Ba đường chạy từ cùng một Player

| Chế độ | Mở trận | Unity chạy | Cách lưu |
| --- | --- | --- | --- |
| Ba map cày cấp | POST /api/sessions/start | Waves và Approach | POST /api/sessions/:id/finish |
| Hang Ngọc Bích | POST /api/zones/join với rank=false | Vaults và Approach | POST /api/zones/chest cho từng rương |
| Thiên Vân | POST /api/zones/join với rank=true | Duel và ShowRound | WebSocket /api/zones/ws đến khi done |

[CrystalField](../Assets/Scripts/Gameplay/CrystalField.cs) chuyển qua GamePlayMap1 và lưu tên chế độ để BattleSession nhận. Vì vậy nhìn thấy GamePlayMap1 trong Editor khi vào PvP là hành vi dự kiến. Cả hai chế độ đặc biệt dùng chuỗi room. Trận cày cấp dùng sessionId.

## Theo một lần nhấn H

1. [SkillManager](../Assets/Scripts/Core/SkillManager.cs) đọc Keyboard.current. [BattleHud.Bind](../Assets/Scripts/Gameplay/BattleHud.cs) đặt phím theo vị trí. Nút HUD cũng gọi BattleSession.Cast với chỉ số ô.
2. [BattleSession.Cast](../Assets/Scripts/Gameplay/BattleSession.cs) kiểm tra Ready, Ended, tạm dừng và hồi chiêu. PvP chuyển sang pendingCast. PvE kiểm tra mana, ghi castTime, phát âm thanh, xử lý lướt hoặc hồi máu nếu có.
3. [DragonCast.cs](../Assets/Scripts/Gameplay/DragonCast.cs) đồng bộ tư thế, âm thanh và hiệu ứng theo thời gian ra đòn trong [fighter.js](../monster-wars-api/src/services/fighter.js). Cào và Phun lửa bắt đầu sau 0,16 giây, Cầu lửa sau 0,22 giây và Thét sau 0,18 giây. Phun lửa bám theo Rồng trong 0,9 giây. Mỗi mục tiêu chỉ nhận sát thương một lần mỗi lượt tung chiêu.
4. [EnemyAI.Strike](../Assets/Scripts/Gameplay/EnemyAI.cs) xử lý trạng thái và gọi Health.TakeDamage. OnDied dẫn đến ẩn địch, CountKill và cập nhật HUD. Địch phun độc hoặc cháy có thể chết sau cú đánh ban đầu.

| Thú | H · Đánh thường | J · Chiêu 1 | K · Chiêu 2 | L · Chiêu 3 |
| --- | --- | --- | --- | --- |
| Dragon | Cào | Phun lửa | Hỏa cầu | Thét |
| Wolf | Vuốt lửa | Nanh lửa | Hú trăng | Lướt lửa |
| CarnivorousPlant | Dây gai | Phun độc | Cắn nghiền | Hoa hồi phục |

Xem thứ tự tại [combat.js](../monster-wars-api/prisma/combat.js). Khung tung chiêu của Dragon đổi hàng 0 và 1 trong LateUpdate. Nếu hình cào và phun lửa bị đảo, đối chiếu thứ tự ảnh trước khi sửa slot kỹ năng trong DB.

## Công thức cần biết

[stats và fighter](../monster-wars-api/src/services/fighter.js) tính HP tối đa bằng cách cộng HP theo cấp vào HP gốc, nhân hệ số bậc và hệ số loài, làm tròn rồi cộng trang bị. MP cũng nhân hệ số bậc. Cấp thú và cấp kỹ năng bắt đầu từ 1.

| Mã | HP loài | Hệ số sát thương | Chí mạng cơ bản | Đặc trưng |
| --- | ---: | ---: | ---: | --- |
| Dragon | ×1 | ×1,22 | 20% | Đòn lửa, hỏa cầu nổ, thét đẩy lùi |
| Wolf | ×1 | ×1 | 28% | +1 tốc độ, lướt, hồi máu khi cắn |
| CarnivorousPlant | ×1,4 | ×0,68 | 8% | Hồi thụ động 1,2% HP tối đa mỗi giây, có chiêu hồi chủ động |

Ví dụ sát thương cơ bản Cào của Rồng trong seed là 32. API nhân 1,22 và làm tròn thành 39. Khi cấp thú 2, kỹ năng 3 và bậc 1, hệ số tăng là 1 + 0,04 + 0,24 = 1,28. Đòn PvE thông thường làm tròn 39 × 1,28 thành 50 trước các hiệu ứng phụ.

- Hệ số chung tăng 4% mỗi cấp thú vượt 1, 12% mỗi cấp kỹ năng vượt 1 và 15% mỗi bậc tiến hóa vượt 1. Chí mạng nhân 1,6. PvP còn nhân 0,52 trong strike.
- PvE có thêm nội tại theo bậc trong ApplySkillHit. Cây hồi theo nhịp 2 giây. PvP dùng luật riêng ở [zones.js](../monster-wars-api/src/routes/zones.js). Khi đổi một hiệu ứng, kiểm tra hai phía, ví dụ bỏng và hất lùi của PvE không tự chuyển sang PvP.

## Đường đi và quái

[BattleRoute](../Assets/Scripts/Gameplay/BattleRoute.cs) lấy Ground từ vị trí ban đầu. Đích cuối bằng mapMax.x của camera trừ 12 nếu có ForestCameraFollow. Với scene rừng đã lưu, mapMax.x là 107 nên ba mốc nằm ở x = 8, 47,5 và 95. Khi tới mốc, hai hàng rào ép vùng đi lại từ goal − 5 tới goal + 10 cho đến khi dọn đợt.

- [PlayerController2D](../Assets/Scripts/PlayerController2D.cs) dùng Rigidbody2D và quét ngang với BoxCast. Va chạm liên tục hỗ trợ lướt nhanh. Kiểm tra tên Ground_, collider có bật, isTrigger, layer và giới hạn Left/Right. Rồng giữ W để bay. Thú khác nhấn W, mũi tên lên hoặc Space để nhảy khi chạm đất.
- [Waves](../Assets/Scripts/Gameplay/BattleSession.cs) chia địch theo mã loài và giới hạn số đang sống. Danh sách từ MapMonster còn có thể gồm Slime. Đọc mã và totalToSpawn trong phản hồi start trước khi kết luận thiếu quái.
- [EnemyPatterns](../Assets/Scripts/Gameplay/EnemyPatterns.cs) chuyển giữa theo dõi, báo trước, hành động và nghỉ. Treant dùng Root, Slam, Summon. Emperor dùng Storm, Blink, Summon. Golem dùng Spike, Freeze, Slam.
- [BattleSupplies](../Assets/Scripts/Gameplay/BattleSupplies.cs) điều khiển hai rương dọc đường. Trái dùng nhanh Q thuộc biến Fruit trong trận. Túi B tiêu vật phẩm từ UserItem. Không lấy số Fruit để suy ra số quả trong kho.

## Lưu kết quả và các giới hạn

**PvE.** [sessions.js](../monster-wars-api/src/routes/sessions.js) mở phiên, bỏ phiên playing cũ rồi trả pet và spawns. Khi finish, API so sánh kills với từng loài trong map, tính EXP, vàng, vật phẩm và tiến độ. Cập nhật có điều kiện status=playing ngăn chốt hai lần. Client có đường kiểm tra lại lịch sử khi mất phản hồi. Server dựa vào số quái client báo, chưa mô phỏng toàn bộ trận PvE.

**Hang.** [BattleZones.Vaults](../Assets/Scripts/Gameplay/BattleZones.cs) chỉ cho mở rương sau khi quái chết và nhân vật đến gần. Máy chủ kiểm tra phòng, thứ tự, mã quái và thời gian. Cấp canh rương lấy từ danh sách vaults chứ không tự suy từ bảng độ hiếm. HP bằng trần của HP gốc × (1,65 + 0,04 × cấp), công dùng (1,35 + 0,025 × cấp).

| Quái | Bậc | Cấp | Phần thưởng |
| --- | --- | ---: | --- |
| Mushroom | Thường | 3 | 4 quả |
| Toad | Hiếm | 8 | 3 tinh thể |
| Treant | Sử thi | 15 | 2 đá cường hóa |

**PvP và co-op.** Xem [luật đấu trường theo mùa](dau-truong.md).

Người chết hồi sinh sau 3 giây. Tài nguyên sinh định kỳ và khi hạ đối thủ. Thứ hạng ưu tiên số mạng, sau đó sát thương. Khi có gây sát thương, điểm bằng min(12, 3 × mạng) cộng 10 nếu hạng nhất, còn lại cộng 2. Giữ client đến phản hồi done để nhận thưởng. Session, phòng và cơ chế chống nhận lại của zones nằm trong bộ nhớ một tiến trình. Tránh khởi động lại server giữa trận.
