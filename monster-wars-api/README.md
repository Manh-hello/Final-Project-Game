# Quái Thú Đại Chiến – API (Node + Express + Prisma + MySQL 8)

Backend cho game Unity, bám đúng thiết kế DB đã chốt:

- **Không sở hữu trùng thú**: `user_pets` có `UNIQUE(user_id, pet_id)`; cấp thú trùng → `409 DUPLICATE_PET`.
- **Vật phẩm xếp chồng**: `user_items` khóa chính `(user_id, item_id)` + `quantity`, tự cắt theo `items.max_stack`.

## Chạy nhanh

```bash
docker compose up -d            # MySQL 8 (hoặc dùng MySQL có sẵn, sửa DATABASE_URL)
cp .env.example .env            # đổi JWT_SECRET
npm install
npx prisma migrate dev --name init   # tạo bảng (hoặc: npm run db:push)
npm run db:seed                 # dữ liệu mẫu: thú, map, quái, vật phẩm, nhiệm vụ, thành tựu
npm run dev                     # http://localhost:3000
```

Production: `npm run db:deploy && npm start` (nhớ commit thư mục `prisma/migrations` sinh ra ở bước `migrate dev`).

## Cấu trúc

```
prisma/schema.prisma   toàn bộ 26 bảng (Phase 1-3) + enum
prisma/seed.js         seed idempotent
src/routes/*           auth, me, catalog, maps, pets, inventory, sessions, quests, achievements, bestiary
src/services/*         currency (sổ cái), inventory (xếp chồng), pets, quests, achievements, auth, player
```

## API (JWT `Authorization: Bearer <accessToken>`, trừ auth & catalog)

| Method | Endpoint | Mô tả |
|---|---|---|
| POST | `/api/auth/register` | Tạo tài khoản + hồ sơ + tặng thú khởi đầu (`is_starter`) + mở map đầu |
| POST | `/api/auth/login` | `{login, password}` (username hoặc email) |
| POST | `/api/auth/refresh` · `/logout` | Xoay vòng refresh token |
| GET/PATCH | `/api/me` | Hồ sơ, hạng, vàng/đá; sửa tên, âm lượng, map cuối |
| GET | `/api/me/ledger` | Lịch sử thu/chi vàng-đá |
| GET | `/api/catalog/{pets,items,skills,monsters}` | Dữ liệu tĩnh (công khai) |
| GET | `/api/maps` | Map + khóa/mở, kỷ lục, quái xuất hiện |
| GET | `/api/maps/:id/leaderboard` | Top 20 thắng nhanh nhất |
| GET | `/api/pets` · `/api/pets/:id` | Thú sở hữu, chỉ số, kỹ năng, chi phí tiến hóa |
| PUT | `/api/pets/selected` | `{userPetId}` chọn thú |
| POST | `/api/pets/:id/evolve` | Tiến hóa (trừ vàng + đá tiến hóa) |
| POST | `/api/pets/:id/skills/:skillId/upgrade` | Nâng skill (đá cường hóa + vàng) |
| GET | `/api/inventory?category=` | Kho đồ theo 4 tab |
| POST | `/api/inventory/use` | Dùng vật phẩm `grant_exp` ngoài trận |
| POST | `/api/sessions/start` | `{mapId, userPetId?}` → `sessionId` + cấu hình spawn |
| POST | `/api/sessions/:id/finish` | `{result:"win"\|"lose", kills:{"Slime":10}}` → thưởng, drop, mở map |
| GET | `/api/quests` · POST `/:id/claim` | Nhiệm vụ ngày/tuần, nhận thưởng |
| GET | `/api/achievements` · POST `/:id/claim` | Thành tựu "8 / 40" |
| GET | `/api/bestiary` | Sổ quái |

Lỗi trả về dạng `{ "error": { "code": "...", "message": "..." } }`.

## Quyết định cần biết

- **Thưởng tính ở server**: client chỉ gửi kết quả + số quái hạ theo loại; server kiểm tra với `map_monsters.total_to_spawn`, tự roll drop, lấy thời gian theo đồng hồ server. `REQUIRE_FULL_CLEAR=true` bắt buộc hạ đủ quái mới được "win" — nếu Unity có điều kiện thắng khác (hết giờ…), đặt `false`.
- **Mọi thay đổi tiền** đi qua `changeCurrency()` (trừ nguyên tử, không âm) và ghi `currency_ledger`.
- **Nhiệm vụ ngày/tuần** reset bằng `period_key` (`2026-12-15`, `2026-W51`) theo `TZ_OFFSET_MINUTES`.
- `heal_hp` / `restore_mana` chỉ dùng trong trận (Unity xử lý), server từ chối dùng ngoài trận.
- Công thức cấp độ/hạng/chi phí nâng skill nằm ở `src/utils/leveling.js` và `src/routes/pets.js` — chỉnh theo cân bằng game.
- Hiện thú mới chỉ nhận được qua thú khởi đầu; muốn thêm nguồn (shop, quest) hãy gọi `grantPet()` trong `src/services/pets.js`.
