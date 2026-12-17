# HTTP và từng file JavaScript

[← Mục lục](README.md)

Các đường dẫn dưới đây tính từ địa chỉ API. GET /health là phép thử ngoài router. Dấu hai chấm trong đường dẫn biểu thị tham số phải thay bằng giá trị thật.

## Đăng ký và quản lý phiên

[auth.js](../monster-wars-api/src/routes/auth.js) · Không áp dụng requireAuth toàn router

| HTTP | Đường dẫn | Tác dụng |
| --- | --- | --- |
| POST | `/api/auth/register` | Tạo tài khoản và dữ liệu khởi đầu |
| POST | `/api/auth/login` | Xác thực login và password, cấp cặp token |
| POST | `/api/auth/refresh` | Đổi refreshToken lấy phiên mới |
| POST | `/api/auth/logout` | Thu hồi refresh token |

## Danh mục chung của game

[catalog.js](../monster-wars-api/src/routes/catalog.js) · Không áp dụng requireAuth toàn router

| HTTP | Đường dẫn | Tác dụng |
| --- | --- | --- |
| GET | `/api/catalog/pets` | Danh mục thú |
| GET | `/api/catalog/items` | Danh mục vật phẩm |
| GET | `/api/catalog/skills` | Danh mục kỹ năng |
| GET | `/api/catalog/monsters` | Danh mục quái |

## Hồ sơ người đang đăng nhập

[me.js](../monster-wars-api/src/routes/me.js) · Yêu cầu Bearer token

| HTTP | Đường dẫn | Tác dụng |
| --- | --- | --- |
| GET | `/api/me` | Ví, hồ sơ và thống kê |
| PATCH | `/api/me` | Đổi thông tin hiển thị |
| GET | `/api/me/ledger` | Lịch sử thay đổi tiền |

## Thành tựu dài hạn

[achievements.js](../monster-wars-api/src/routes/achievements.js) · Yêu cầu Bearer token

| HTTP | Đường dẫn | Tác dụng |
| --- | --- | --- |
| GET | `/api/achievements` | Đọc tiến độ và trạng thái nhận |
| POST | `/api/achievements/:id/claim` | Nhận thưởng thành tựu theo id |

## Sổ quái

[bestiary.js](../monster-wars-api/src/routes/bestiary.js) · Yêu cầu Bearer token

| HTTP | Đường dẫn | Tác dụng |
| --- | --- | --- |
| GET | `/api/bestiary` | Các loài, số lần hạ, nơi xuất hiện và vật phẩm |

## Quản lý đồ sở hữu

[inventory.js](../monster-wars-api/src/routes/inventory.js) · Yêu cầu Bearer token

| HTTP | Đường dẫn | Tác dụng |
| --- | --- | --- |
| GET | `/api/inventory` | Túi đồ, có thể lọc category |
| PUT | `/api/inventory/equipment` | Đeo hoặc tháo theo itemCode và equipped |
| POST | `/api/inventory/use` | Dùng vật phẩm cấp EXP cho userPetId |
| POST | `/api/inventory/enhance` | Cường hóa một trang bị đang sở hữu |

## Mở khóa và bảng xếp hạng

[maps.js](../monster-wars-api/src/routes/maps.js) · Yêu cầu Bearer token

| HTTP | Đường dẫn | Tác dụng |
| --- | --- | --- |
| GET | `/api/maps` | Danh sách map cùng progress |
| GET | `/api/maps/pvp` | Top 20 mùa, điểm cá nhân và 100 trận gần nhất của mùa. offset=0 là tháng hiện tại |
| GET | `/api/maps/ranking` | Top điểm hạng tài khoản |
| GET | `/api/maps/:id/leaderboard` | Thành tích theo map |

## Thú sở hữu và kỹ năng

[pets.js](../monster-wars-api/src/routes/pets.js) · Yêu cầu Bearer token

| HTTP | Đường dẫn | Tác dụng |
| --- | --- | --- |
| GET | `/api/pets` | Danh sách thú, chỉ số và selectedUserPetId |
| GET | `/api/pets/:id` | Chi tiết một thú sở hữu |
| PUT | `/api/pets/selected` | Chọn userPetId cho trận sau |
| PATCH | `/api/pets/:id` | Đổi nickname |
| POST | `/api/pets/:id/evolve` | Tiêu vàng và đá tiến hóa để lên bậc |
| POST | `/api/pets/:id/skills/:skillId/upgrade` | Tiêu vàng và đá cường hóa để tăng cấp kỹ năng |
| PUT | `/api/pets/appearance` | Lưu skin, danh hiệu và hào quang |

## Nhiệm vụ theo kỳ

[quests.js](../monster-wars-api/src/routes/quests.js) · Yêu cầu Bearer token

| HTTP | Đường dẫn | Tác dụng |
| --- | --- | --- |
| GET | `/api/quests` | Đọc tiến độ kỳ hiện tại |
| POST | `/api/quests/activity` | Nhận quà điểm danh hoặc boss tuần |
| POST | `/api/quests/:id/claim` | Nhận thưởng nhiệm vụ theo id |

## Trận cày cấp

[sessions.js](../monster-wars-api/src/routes/sessions.js) · Yêu cầu Bearer token

| HTTP | Đường dẫn | Tác dụng |
| --- | --- | --- |
| POST | `/api/sessions/start` | Mở trận với mapId và userPetId tùy chọn |
| POST | `/api/sessions/:id/finish` | Chốt result và kills, tính thưởng, mở khóa |
| GET | `/api/sessions` | Lịch sử trận |

## Cửa hàng

[shop.js](../monster-wars-api/src/routes/shop.js) · Yêu cầu Bearer token

| HTTP | Đường dẫn | Tác dụng |
| --- | --- | --- |
| GET | `/api/shop` | Lấy profile, offers và version |
| POST | `/api/shop/buy` | Mua bằng gold hoặc gems, kiểm tra đơn và ghi sổ |

## Hang và đấu trường

[zones.js](../monster-wars-api/src/routes/zones.js) · Yêu cầu Bearer token

| HTTP | Đường dẫn | Tác dụng |
| --- | --- | --- |
| POST | `/api/zones/join` | Chọn chế độ, ghép phòng công khai, tạo hoặc nhập mã phòng riêng |
| POST | `/api/zones/chest` | Nhận rương theo room, index và defeated |
| POST | `/api/zones/sync` | Chủ động rời phòng hoặc đồng bộ HTTP cho game cũ |
| POST | `/api/zones/consume` | Tiêu vật phẩm trong room hoặc sessionId |

## Mã nguồn máy chủ

| File | Vai trò | Hàm hoặc biến export |
| --- | --- | --- |
| [prisma/combat.js](../monster-wars-api/prisma/combat.js) | Khai báo bộ kỹ năng theo thứ tự ô, dữ liệu quái và phân bố đợt. Thay đổi file cần áp dụng vào DB mới tác động đến bản ghi cũ. | `combat` |
| [prisma/depth.js](../monster-wars-api/prisma/depth.js) | Đồng bộ thú băng, bốn kỹ năng, độ hiếm và mở khóa cho tài khoản đã thắng map 3. | `depth` |
| [prisma/progression.js](../monster-wars-api/prisma/progression.js) | Thiết lập dữ liệu tiến hóa và trang bị. Đối chiếu gear.js và PetForms khi thêm một bậc hay món đồ. | `progression` |
| [prisma/retention.js](../monster-wars-api/prisma/retention.js) | Đồng bộ nhiệm vụ, thành tựu cho cơ sở dữ liệu hiện có. | `retention` |
| [prisma/seed.js](../monster-wars-api/prisma/seed.js) | Nạp danh mục ban đầu, nhiệm vụ và thành tựu. Cuối hàm gọi combat và progression, có thể ghi lại giá trị đang dùng. | — |
| [src/app.js](../monster-wars-api/src/app.js) | Lắp middleware, /health và tiền tố các router. Định dạng JSON cho BigInt và đặt handler lỗi ở cuối. | `createApp` |
| [src/arenaSocket.js](../monster-wars-api/src/arenaSocket.js) | Xác thực WebSocket và gửi trạng thái trận đấu mỗi 40 ms. | `attachArena` |
| [src/config.js](../monster-wars-api/src/config.js) | Chuyển biến môi trường thành cấu hình dùng trong tiến trình. Đọc lại sau khi khởi động lại. | `config` |
| [src/db.js](../monster-wars-api/src/db.js) | Cung cấp Prisma Client dùng chung cho truy vấn và transaction. | `prisma` |
| [src/middleware/auth.js](../monster-wars-api/src/middleware/auth.js) | Kiểm tra Bearer token, gắn id và role lên req.user. requireAdmin kiểm tra vai trò. | `requireAuth`, `requireAdmin` |
| [src/middleware/error.js](../monster-wars-api/src/middleware/error.js) | Chuyển lỗi thành HTTP và JSON. Xem khi Unity báo lỗi kiểm tra đầu vào hoặc đường dẫn. | `notFoundHandler`, `errorHandler` |
| [src/middleware/validate.js](../monster-wars-api/src/middleware/validate.js) | Chạy schema Zod trên dữ liệu yêu cầu và dùng kết quả đã parse. | `validate` |
| [src/routes/achievements.js](../monster-wars-api/src/routes/achievements.js) | Thành tựu dài hạn | — |
| [src/routes/auth.js](../monster-wars-api/src/routes/auth.js) | Đăng ký và quản lý phiên | — |
| [src/routes/bestiary.js](../monster-wars-api/src/routes/bestiary.js) | Sổ quái | — |
| [src/routes/catalog.js](../monster-wars-api/src/routes/catalog.js) | Danh mục chung của game | — |
| [src/routes/inventory.js](../monster-wars-api/src/routes/inventory.js) | Quản lý đồ sở hữu | — |
| [src/routes/maps.js](../monster-wars-api/src/routes/maps.js) | Mở khóa và bảng xếp hạng | — |
| [src/routes/me.js](../monster-wars-api/src/routes/me.js) | Hồ sơ người đang đăng nhập | — |
| [src/routes/pets.js](../monster-wars-api/src/routes/pets.js) | Thú sở hữu và kỹ năng | — |
| [src/routes/quests.js](../monster-wars-api/src/routes/quests.js) | Nhiệm vụ theo kỳ | — |
| [src/routes/sessions.js](../monster-wars-api/src/routes/sessions.js) | Trận cày cấp | — |
| [src/routes/shop.js](../monster-wars-api/src/routes/shop.js) | Cửa hàng | — |
| [src/routes/zones.js](../monster-wars-api/src/routes/zones.js) | Hang và đấu trường | `input`, `arenaInput`, `arenaFrame` |
| [src/server.js](../monster-wars-api/src/server.js) | Tạo HTTP server, lắng nghe port và ngắt Prisma khi nhận tín hiệu dừng. | — |
| [src/services/achievements.js](../monster-wars-api/src/services/achievements.js) | Đối chiếu chỉ số thực tế với mục tiêu và cập nhật thành tựu người chơi. | `syncAchievements` |
| [src/services/activities.js](../monster-wars-api/src/services/activities.js) | Điểm danh, boss tuần, luân phiên nhiệm vụ và giảm giá. | `cycle`, `rotation`, `visibleQuest`, `offerToday`, `activities`, `claimActivity` |
| [src/services/arena.js](../monster-wars-api/src/services/arena.js) | Xác định mùa, tạo mã phòng, đếm ngược và điều khiển boss co-op. | `season`, `roomFor`, `countdown`, `attackBoss`, `bossTurn` |
| [src/services/auth.js](../monster-wars-api/src/services/auth.js) | Cấp token, tiêu thụ refresh token khi làm mới và thu hồi phiên. | `issueTokens`, `consumeRefreshToken`, `revokeRefreshToken` |
| [src/services/currency.js](../monster-wars-api/src/services/currency.js) | Đổi số dư có điều kiện và ghi CurrencyLedger trong cùng giao dịch. | `changeCurrency` |
| [src/services/depth.js](../monster-wars-api/src/services/depth.js) | Hệ số độ khó, tương khắc và điều kiện đổi ngoại hình. | `modes`, `affinity`, `enemyStats`, `appearance` |
| [src/services/fighter.js](../monster-wars-api/src/services/fighter.js) | Tính stats từ loài, cấp, tiến hóa và trang bị. fighter trả bộ kỹ năng dùng khi mở trận. | `stats`, `fighter` |
| [src/services/gear.js](../monster-wars-api/src/services/gear.js) | Bảng mã trang bị, ô và hiệu ứng. bonuses cộng một món hợp lệ mỗi ô. | `gear`, `enhanced`, `bonuses` |
| [src/services/inventory.js](../monster-wars-api/src/services/inventory.js) | Cộng có giới hạn maxStack, trừ khi đủ hàng và xóa dòng về 0. | `addItem`, `removeItem` |
| [src/services/pets.js](../monster-wars-api/src/services/pets.js) | Cấp thú, khởi tạo kỹ năng và áp EXP qua nhiều mốc. | `grantPet`, `addPetExp` |
| [src/services/player.js](../monster-wars-api/src/services/player.js) | Tạo người chơi gồm hồ sơ, thú khởi đầu, map đầu và vật phẩm ban đầu. | `createPlayer` |
| [src/services/quests.js](../monster-wars-api/src/services/quests.js) | Ghi tiến độ theo objective, refId và kỳ. grantReward xử lý tiền và vật phẩm. | `trackQuest`, `grantReward` |
| [src/utils/asyncHandler.js](../monster-wars-api/src/utils/asyncHandler.js) | Đưa lỗi bất đồng bộ từ router về middleware xử lý lỗi. | `asyncHandler` |
| [src/utils/httpError.js](../monster-wars-api/src/utils/httpError.js) | Định nghĩa HttpError cùng các hàm tạo lỗi có mã HTTP. | `HttpError`, `badRequest`, `unauthorized`, `forbidden`, `notFound`, `conflict` |
| [src/utils/ids.js](../monster-wars-api/src/utils/ids.js) | Parse và kiểm tra id kiểu số nguyên hoặc BigInt trước truy vấn. | `parseBigId`, `parseIntId` |
| [src/utils/leveling.js](../monster-wars-api/src/utils/leveling.js) | Giới hạn cấp thú và kỹ năng, công thức EXP và tên bậc hạng. | `MAX_PET_LEVEL`, `MAX_SKILL_LEVEL`, `expToNext`, `rankLabel` |
| [src/utils/period.js](../monster-wars-api/src/utils/period.js) | Tạo khóa kỳ nhiệm vụ theo mốc ngày hoặc tuần và độ lệch múi giờ. | `dailyKey`, `weeklyKey`, `periodKey` |

## WebSocket

GET /api/zones/ws nâng cấp kết nối cho PvP và co-op. Xem [đồng bộ phòng](dau-truong.md).
