# Từ điển dữ liệu MySQL

[← Mục lục](README.md)

[Schema Prisma](../monster-wars-api/prisma/schema.prisma) · [Cách dữ liệu thay đổi](nghiep-vu.md)

Mỗi dòng giữ tên trường Prisma, kiểu và thuộc tính. Dấu ? cho phép null, [] là tập quan hệ. @map đổi tên cột vật lý. @@id và @@unique có thể dùng nhiều trường làm một khóa. Trường quan hệ không nhất thiết là cột lưu trong SQL.

## User

Tài khoản, email, mật khẩu đã băm, vai trò và trạng thái cấm.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `id` | `Int` | `@id @default(autoincrement()) @db.UnsignedInt` |
| `username` | `String` | `@unique @db.VarChar(30)` |
| `email` | `String` | `@unique @db.VarChar(255)` |
| `passwordHash` | `String` | `@map("password_hash") @db.VarChar(255)` |
| `role` | `UserRole` | `@default(player)` |
| `isBanned` | `Boolean` | `@default(false) @map("is_banned")` |
| `createdAt` | `DateTime` | `@default(now()) @map("created_at") @db.DateTime(0)` |
| `lastLoginAt` | `DateTime?` | `@map("last_login_at") @db.DateTime(0)` |
| `refreshTokens` | `RefreshToken[]` | — |
| `profile` | `PlayerProfile?` | — |
| `pets` | `UserPet[]` | — |
| `items` | `UserItem[]` | — |
| `maps` | `UserMap[]` | — |
| `sessions` | `GameSession[]` | — |
| `quests` | `UserQuest[]` | — |
| `achievements` | `UserAchievement[]` | — |
| `monsterKills` | `UserMonsterKill[]` | — |
| `ledger` | `CurrencyLedger[]` | — |
| `receipts` | `RewardReceipt[]` | — |

`@@map("users")`

## RefreshToken

Phiên làm mới gắn tài khoản, theo dõi hạn dùng và thu hồi.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `id` | `BigInt` | `@id @default(autoincrement()) @db.UnsignedBigInt` |
| `userId` | `Int` | `@map("user_id") @db.UnsignedInt` |
| `tokenHash` | `String` | `@unique @map("token_hash") @db.Char(64)` |
| `expiresAt` | `DateTime` | `@map("expires_at") @db.DateTime(0)` |
| `revoked` | `Boolean` | `@default(false)` |
| `createdAt` | `DateTime` | `@default(now()) @map("created_at") @db.DateTime(0)` |
| `user` | `User` | `@relation(fields: [userId], references: [id], onDelete: Cascade)` |

`@@index([userId], map: "idx_rt_user")` · `@@map("refresh_tokens")`

## PlayerProfile

Ví, tên hiển thị, thú đang chọn, map cuối, điểm hạng và tổng chỉ số.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `skin` | `Int` | `@default(0) @db.UnsignedTinyInt` |
| `auraStyle` | `Int` | `@default(0) @map("aura_style") @db.UnsignedTinyInt` |
| `titleStyle` | `Int` | `@default(0) @map("title_style") @db.UnsignedTinyInt` |
| `userId` | `Int` | `@id @map("user_id") @db.UnsignedInt` |
| `displayName` | `String` | `@map("display_name") @db.VarChar(30)` |
| `gold` | `BigInt` | `@default(0) @db.UnsignedBigInt` |
| `gems` | `Int` | `@default(0) @db.UnsignedInt` |
| `totalExp` | `BigInt` | `@default(0) @map("total_exp") @db.UnsignedBigInt` |
| `rankPoints` | `Int` | `@default(0) @map("rank_points") @db.UnsignedInt` |
| `totalMatches` | `Int` | `@default(0) @map("total_matches") @db.UnsignedInt` |
| `totalWins` | `Int` | `@default(0) @map("total_wins") @db.UnsignedInt` |
| `totalKills` | `Int` | `@default(0) @map("total_kills") @db.UnsignedInt` |
| `totalPlaytimeSec` | `Int` | `@default(0) @map("total_playtime_sec") @db.UnsignedInt` |
| `selectedUserPetId` | `BigInt?` | `@map("selected_user_pet_id") @db.UnsignedBigInt` |
| `lastMapId` | `Int?` | `@map("last_map_id") @db.UnsignedInt` |
| `musicVolume` | `Int` | `@default(80) @map("music_volume") @db.UnsignedTinyInt` |
| `sfxVolume` | `Int` | `@default(80) @map("sfx_volume") @db.UnsignedTinyInt` |
| `updatedAt` | `DateTime` | `@default(now()) @updatedAt @map("updated_at") @db.DateTime(0)` |
| `user` | `User` | `@relation(fields: [userId], references: [id], onDelete: Cascade)` |
| `selectedUserPet` | `UserPet?` | `@relation("SelectedPet", fields: [selectedUserPetId], references: [id], onDelete: SetNull)` |
| `lastMap` | `GameMap?` | `@relation("LastMap", fields: [lastMapId], references: [id], onDelete: SetNull)` |

`@@map("player_profiles")`

## Item

Định nghĩa vật phẩm, công dụng, độ hiếm và giới hạn xếp chồng. Giá bán trong SHOP do routes/shop.js định nghĩa.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `id` | `Int` | `@id @default(autoincrement()) @db.UnsignedInt` |
| `code` | `String` | `@unique @db.VarChar(50)` |
| `nameVi` | `String` | `@map("name_vi") @db.VarChar(100)` |
| `description` | `String?` | `@db.VarChar(255)` |
| `category` | `ItemCategory` | — |
| `effectType` | `ItemEffect` | `@default(none) @map("effect_type")` |
| `effectValue` | `Int` | `@default(0) @map("effect_value")` |
| `rarity` | `Rarity` | `@default(common)` |
| `maxStack` | `Int` | `@default(999) @map("max_stack") @db.UnsignedInt` |
| `sellPrice` | `Int` | `@default(0) @map("sell_price") @db.UnsignedInt` |
| `isActive` | `Boolean` | `@default(true) @map("is_active")` |
| `evolutionsUsing` | `PetEvolution[]` | — |
| `drops` | `MonsterDrop[]` | — |
| `userItems` | `UserItem[]` | — |
| `sessionDrops` | `GameSessionDrop[]` | — |
| `questRewards` | `Quest[]` | — |
| `achRewards` | `Achievement[]` | — |

`@@map("items")`

## Pet

Loài thú với chỉ số cơ bản và hệ số theo cấp.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `id` | `Int` | `@id @default(autoincrement()) @db.UnsignedInt` |
| `code` | `String` | `@unique @db.VarChar(50)` |
| `nameVi` | `String` | `@map("name_vi") @db.VarChar(100)` |
| `element` | `String?` | `@db.VarChar(20)` |
| `rarity` | `Rarity` | `@default(common)` |
| `baseHp` | `Int` | `@default(100) @map("base_hp") @db.UnsignedInt` |
| `baseMana` | `Int` | `@default(100) @map("base_mana") @db.UnsignedInt` |
| `manaRegen` | `Decimal` | `@default(5.00) @map("mana_regen") @db.Decimal(5, 2)` |
| `moveSpeed` | `Decimal` | `@default(6.00) @map("move_speed") @db.Decimal(5, 2)` |
| `hpPerLevel` | `Int` | `@default(10) @map("hp_per_level") @db.UnsignedInt` |
| `manaPerLevel` | `Int` | `@default(5) @map("mana_per_level") @db.UnsignedInt` |
| `maxEvolution` | `Int` | `@default(3) @map("max_evolution") @db.UnsignedTinyInt` |
| `isStarter` | `Boolean` | `@default(false) @map("is_starter")` |
| `isActive` | `Boolean` | `@default(true) @map("is_active")` |
| `evolutions` | `PetEvolution[]` | — |
| `skills` | `PetSkill[]` | — |
| `userPets` | `UserPet[]` | — |

`@@map("pets")`

## PetEvolution

Điều kiện lên bậc, chi phí và hệ số chỉ số theo từng loài.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `petId` | `Int` | `@map("pet_id") @db.UnsignedInt` |
| `stage` | `Int` | `@db.UnsignedTinyInt` |
| `nameVi` | `String?` | `@map("name_vi") @db.VarChar(100)` |
| `statMultiplier` | `Decimal` | `@default(1.00) @map("stat_multiplier") @db.Decimal(4, 2)` |
| `requiredLevel` | `Int` | `@default(1) @map("required_level") @db.UnsignedSmallInt` |
| `goldCost` | `Int` | `@default(0) @map("gold_cost") @db.UnsignedInt` |
| `stoneItemId` | `Int?` | `@map("stone_item_id") @db.UnsignedInt` |
| `stoneQty` | `Int` | `@default(0) @map("stone_qty") @db.UnsignedInt` |
| `pet` | `Pet` | `@relation(fields: [petId], references: [id], onDelete: Cascade)` |
| `stone` | `Item?` | `@relation(fields: [stoneItemId], references: [id])` |

`@@id([petId, stage])` · `@@map("pet_evolutions")`

## GameMap

Danh mục PvE, mã scene, phần thưởng và quan hệ mở khóa.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `id` | `Int` | `@id @default(autoincrement()) @db.UnsignedInt` |
| `code` | `String` | `@unique @db.VarChar(50)` |
| `loadingScene` | `String?` | `@map("loading_scene") @db.VarChar(50)` |
| `nameVi` | `String` | `@map("name_vi") @db.VarChar(100)` |
| `biome` | `String` | `@db.VarChar(30)` |
| `description` | `String?` | `@db.VarChar(255)` |
| `dangerLevel` | `Int` | `@default(1) @map("danger_level") @db.UnsignedTinyInt` |
| `recommendedLevel` | `Int` | `@default(1) @map("recommended_level") @db.UnsignedSmallInt` |
| `unlockMapId` | `Int?` | `@map("unlock_map_id") @db.UnsignedInt` |
| `rewardGold` | `Int` | `@default(0) @map("reward_gold") @db.UnsignedInt` |
| `rewardExp` | `Int` | `@default(0) @map("reward_exp") @db.UnsignedInt` |
| `sortOrder` | `Int` | `@default(0) @map("sort_order")` |
| `isActive` | `Boolean` | `@default(true) @map("is_active")` |
| `unlockMap` | `GameMap?` | `@relation("MapUnlock", fields: [unlockMapId], references: [id])` |
| `unlocks` | `GameMap[]` | `@relation("MapUnlock")` |
| `mapMonsters` | `MapMonster[]` | — |
| `userMaps` | `UserMap[]` | — |
| `sessions` | `GameSession[]` | — |
| `lastMapOf` | `PlayerProfile[]` | `@relation("LastMap")` |

`@@map("maps")`

## Monster

Dữ liệu gốc của quái. Máu và sát thương canh rương được tính thêm ở zones.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `id` | `Int` | `@id @default(autoincrement()) @db.UnsignedInt` |
| `code` | `String` | `@unique @db.VarChar(50)` |
| `nameVi` | `String` | `@map("name_vi") @db.VarChar(100)` |
| `maxHp` | `Int` | `@default(100) @map("max_hp") @db.UnsignedInt` |
| `attackDamage` | `Int` | `@default(10) @map("attack_damage") @db.UnsignedInt` |
| `attackCooldown` | `Decimal` | `@default(1.00) @map("attack_cooldown") @db.Decimal(5, 2)` |
| `patrolSpeed` | `Decimal` | `@default(1.50) @map("patrol_speed") @db.Decimal(5, 2)` |
| `chaseSpeed` | `Decimal` | `@default(3.00) @map("chase_speed") @db.Decimal(5, 2)` |
| `detectRange` | `Decimal` | `@default(6.00) @map("detect_range") @db.Decimal(5, 2)` |
| `expReward` | `Int` | `@default(5) @map("exp_reward") @db.UnsignedInt` |
| `goldReward` | `Int` | `@default(2) @map("gold_reward") @db.UnsignedInt` |
| `isActive` | `Boolean` | `@default(true) @map("is_active")` |
| `mapMonsters` | `MapMonster[]` | — |
| `drops` | `MonsterDrop[]` | — |
| `kills` | `UserMonsterKill[]` | — |

`@@map("monsters")`

## MapMonster

Liên kết map với loài, số lượng và nhịp sinh.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `mapId` | `Int` | `@map("map_id") @db.UnsignedInt` |
| `monsterId` | `Int` | `@map("monster_id") @db.UnsignedInt` |
| `totalToSpawn` | `Int` | `@default(10) @map("total_to_spawn") @db.UnsignedSmallInt` |
| `maxAlive` | `Int` | `@default(4) @map("max_alive") @db.UnsignedSmallInt` |
| `spawnInterval` | `Decimal` | `@default(2.00) @map("spawn_interval") @db.Decimal(5, 2)` |
| `map` | `GameMap` | `@relation(fields: [mapId], references: [id], onDelete: Cascade)` |
| `monster` | `Monster` | `@relation(fields: [monsterId], references: [id], onDelete: Cascade)` |

`@@id([mapId, monsterId])` · `@@map("map_monsters")`

## MonsterDrop

Xác suất và số lượng rơi theo loài và vật phẩm.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `id` | `Int` | `@id @default(autoincrement()) @db.UnsignedInt` |
| `monsterId` | `Int` | `@map("monster_id") @db.UnsignedInt` |
| `itemId` | `Int` | `@map("item_id") @db.UnsignedInt` |
| `dropRate` | `Decimal` | `@map("drop_rate") @db.Decimal(5, 4)` |
| `minQty` | `Int` | `@default(1) @map("min_qty") @db.UnsignedSmallInt` |
| `maxQty` | `Int` | `@default(1) @map("max_qty") @db.UnsignedSmallInt` |
| `monster` | `Monster` | `@relation(fields: [monsterId], references: [id], onDelete: Cascade)` |
| `item` | `Item` | `@relation(fields: [itemId], references: [id])` |

`@@unique([monsterId, itemId], map: "uq_drop")` · `@@map("monster_drops")`

## Skill

Thông số kỹ năng, mana, thời gian hồi và thông tin hiệu ứng.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `id` | `Int` | `@id @default(autoincrement()) @db.UnsignedInt` |
| `code` | `String` | `@unique @db.VarChar(50)` |
| `nameVi` | `String` | `@map("name_vi") @db.VarChar(100)` |
| `description` | `String?` | `@db.VarChar(255)` |
| `damage` | `Int` | `@default(10) @db.UnsignedInt` |
| `manaCost` | `Int` | `@default(10) @map("mana_cost") @db.UnsignedInt` |
| `cooldown` | `Decimal` | `@default(2.00) @db.Decimal(5, 2)` |
| `speed` | `Decimal` | `@default(8.00) @db.Decimal(5, 2)` |
| `lifeTime` | `Decimal` | `@default(1.00) @map("life_time") @db.Decimal(5, 2)` |
| `pierceEnemy` | `Boolean` | `@default(false) @map("pierce_enemy")` |
| `effectPrefab` | `String?` | `@map("effect_prefab") @db.VarChar(100)` |
| `petSkills` | `PetSkill[]` | — |
| `userPetSkills` | `UserPetSkill[]` | — |

`@@map("skills")`

## PetSkill

Gắn kỹ năng vào loài theo vị trí và bậc mở.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `petId` | `Int` | `@map("pet_id") @db.UnsignedInt` |
| `skillId` | `Int` | `@map("skill_id") @db.UnsignedInt` |
| `slotIndex` | `Int` | `@map("slot_index") @db.UnsignedTinyInt` |
| `unlockStage` | `Int` | `@default(1) @map("unlock_stage") @db.UnsignedTinyInt` |
| `pet` | `Pet` | `@relation(fields: [petId], references: [id], onDelete: Cascade)` |
| `skill` | `Skill` | `@relation(fields: [skillId], references: [id])` |

`@@id([petId, skillId])` · `@@unique([petId, slotIndex], map: "uq_pet_slot")` · `@@map("pet_skills")`

## UserPet

Một cá thể thuộc tài khoản, có cấp, EXP và bậc riêng.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `id` | `BigInt` | `@id @default(autoincrement()) @db.UnsignedBigInt` |
| `userId` | `Int` | `@map("user_id") @db.UnsignedInt` |
| `petId` | `Int` | `@map("pet_id") @db.UnsignedInt` |
| `nickname` | `String?` | `@db.VarChar(30)` |
| `level` | `Int` | `@default(1) @db.UnsignedSmallInt` |
| `exp` | `Int` | `@default(0) @db.UnsignedInt` |
| `evolutionStage` | `Int` | `@default(1) @map("evolution_stage") @db.UnsignedTinyInt` |
| `acquiredAt` | `DateTime` | `@default(now()) @map("acquired_at") @db.DateTime(0)` |
| `user` | `User` | `@relation(fields: [userId], references: [id], onDelete: Cascade)` |
| `pet` | `Pet` | `@relation(fields: [petId], references: [id])` |
| `skills` | `UserPetSkill[]` | — |
| `sessions` | `GameSession[]` | — |
| `selectedBy` | `PlayerProfile[]` | `@relation("SelectedPet")` |

`@@unique([userId, petId], map: "uq_user_pet")` · `@@map("user_pets")`

## UserPetSkill

Cấp kỹ năng trên cá thể đã sở hữu.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `userPetId` | `BigInt` | `@map("user_pet_id") @db.UnsignedBigInt` |
| `skillId` | `Int` | `@map("skill_id") @db.UnsignedInt` |
| `level` | `Int` | `@default(1) @db.UnsignedTinyInt` |
| `userPet` | `UserPet` | `@relation(fields: [userPetId], references: [id], onDelete: Cascade)` |
| `skill` | `Skill` | `@relation(fields: [skillId], references: [id])` |

`@@id([userPetId, skillId])` · `@@map("user_pet_skills")`

## UserItem

Số lượng mỗi món trong túi và cờ equipped.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `enhancement` | `Int` | `@default(0) @db.UnsignedTinyInt` |
| `equipped` | `Boolean` | `@default(false)` |
| `userId` | `Int` | `@map("user_id") @db.UnsignedInt` |
| `itemId` | `Int` | `@map("item_id") @db.UnsignedInt` |
| `quantity` | `Int` | `@default(0) @db.UnsignedInt` |
| `user` | `User` | `@relation(fields: [userId], references: [id], onDelete: Cascade)` |
| `item` | `Item` | `@relation(fields: [itemId], references: [id])` |

`@@id([userId, itemId])` · `@@map("user_items")`

## UserMap

Tiến độ mở khóa, số lượt, số thắng và kỷ lục map của người chơi.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `userId` | `Int` | `@map("user_id") @db.UnsignedInt` |
| `mapId` | `Int` | `@map("map_id") @db.UnsignedInt` |
| `isUnlocked` | `Boolean` | `@default(false) @map("is_unlocked")` |
| `bestTimeSec` | `Int?` | `@map("best_time_sec") @db.UnsignedInt` |
| `timesPlayed` | `Int` | `@default(0) @map("times_played") @db.UnsignedInt` |
| `timesWon` | `Int` | `@default(0) @map("times_won") @db.UnsignedInt` |
| `firstClearedAt` | `DateTime?` | `@map("first_cleared_at") @db.DateTime(0)` |
| `user` | `User` | `@relation(fields: [userId], references: [id], onDelete: Cascade)` |
| `map` | `GameMap` | `@relation(fields: [mapId], references: [id])` |

`@@id([userId, mapId])` · `@@map("user_maps")`

## GameSession

Lượt PvE với thời điểm, trạng thái và phần thưởng.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `difficulty` | `Int` | `@default(0) @db.UnsignedTinyInt` |
| `id` | `BigInt` | `@id @default(autoincrement()) @db.UnsignedBigInt` |
| `userId` | `Int` | `@map("user_id") @db.UnsignedInt` |
| `mapId` | `Int` | `@map("map_id") @db.UnsignedInt` |
| `userPetId` | `BigInt` | `@map("user_pet_id") @db.UnsignedBigInt` |
| `status` | `SessionStatus` | `@default(playing)` |
| `kills` | `Int` | `@default(0) @db.UnsignedInt` |
| `expGained` | `Int` | `@default(0) @map("exp_gained") @db.UnsignedInt` |
| `goldGained` | `Int` | `@default(0) @map("gold_gained") @db.UnsignedInt` |
| `durationSec` | `Int` | `@default(0) @map("duration_sec") @db.UnsignedInt` |
| `startedAt` | `DateTime` | `@default(now()) @map("started_at") @db.DateTime(0)` |
| `endedAt` | `DateTime?` | `@map("ended_at") @db.DateTime(0)` |
| `user` | `User` | `@relation(fields: [userId], references: [id], onDelete: Cascade)` |
| `map` | `GameMap` | `@relation(fields: [mapId], references: [id])` |
| `userPet` | `UserPet` | `@relation(fields: [userPetId], references: [id])` |
| `drops` | `GameSessionDrop[]` | — |

`@@index([userId, startedAt], map: "idx_gs_user")` · `@@index([mapId, status, durationSec], map: "idx_gs_speedrun")` · `@@map("game_sessions")`

## GameSessionDrop

Vật phẩm đã nhận gắn với một lượt PvE.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `sessionId` | `BigInt` | `@map("session_id") @db.UnsignedBigInt` |
| `itemId` | `Int` | `@map("item_id") @db.UnsignedInt` |
| `quantity` | `Int` | `@default(1) @db.UnsignedInt` |
| `session` | `GameSession` | `@relation(fields: [sessionId], references: [id], onDelete: Cascade)` |
| `item` | `Item` | `@relation(fields: [itemId], references: [id])` |

`@@id([sessionId, itemId])` · `@@map("game_session_drops")`

## Quest

Mục tiêu, chu kỳ và phần thưởng nhiệm vụ.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `id` | `Int` | `@id @default(autoincrement()) @db.UnsignedInt` |
| `code` | `String` | `@unique @db.VarChar(50)` |
| `title` | `String` | `@db.VarChar(150)` |
| `description` | `String?` | `@db.VarChar(255)` |
| `period` | `QuestPeriod` | `@default(daily)` |
| `objective` | `QuestObjective` | — |
| `objectiveRefId` | `Int?` | `@map("objective_ref_id") @db.UnsignedInt` |
| `targetValue` | `Int` | `@map("target_value") @db.UnsignedInt` |
| `rewardGold` | `Int` | `@default(0) @map("reward_gold") @db.UnsignedInt` |
| `rewardGems` | `Int` | `@default(0) @map("reward_gems") @db.UnsignedInt` |
| `rewardExp` | `Int` | `@default(0) @map("reward_exp") @db.UnsignedInt` |
| `rewardItemId` | `Int?` | `@map("reward_item_id") @db.UnsignedInt` |
| `rewardItemQty` | `Int` | `@default(0) @map("reward_item_qty") @db.UnsignedInt` |
| `isActive` | `Boolean` | `@default(true) @map("is_active")` |
| `rewardItem` | `Item?` | `@relation(fields: [rewardItemId], references: [id])` |
| `userQuests` | `UserQuest[]` | — |

`@@map("quests")`

## UserQuest

Tiến độ nhiệm vụ của tài khoản theo periodKey.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `id` | `BigInt` | `@id @default(autoincrement()) @db.UnsignedBigInt` |
| `userId` | `Int` | `@map("user_id") @db.UnsignedInt` |
| `questId` | `Int` | `@map("quest_id") @db.UnsignedInt` |
| `periodKey` | `String` | `@map("period_key") @db.VarChar(12)` |
| `progress` | `Int` | `@default(0) @db.UnsignedInt` |
| `status` | `QuestStatus` | `@default(in_progress)` |
| `claimedAt` | `DateTime?` | `@map("claimed_at") @db.DateTime(0)` |
| `updatedAt` | `DateTime` | `@default(now()) @updatedAt @map("updated_at") @db.DateTime(0)` |
| `user` | `User` | `@relation(fields: [userId], references: [id], onDelete: Cascade)` |
| `quest` | `Quest` | `@relation(fields: [questId], references: [id])` |

`@@unique([userId, questId, periodKey], map: "uq_user_quest")` · `@@map("user_quests")`

## Achievement

Ngưỡng tích lũy và phần thưởng thành tựu.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `id` | `Int` | `@id @default(autoincrement()) @db.UnsignedInt` |
| `code` | `String` | `@unique @db.VarChar(50)` |
| `nameVi` | `String` | `@map("name_vi") @db.VarChar(150)` |
| `description` | `String?` | `@db.VarChar(255)` |
| `metric` | `AchievementMetric` | — |
| `targetValue` | `Int` | `@map("target_value") @db.UnsignedInt` |
| `rewardGold` | `Int` | `@default(0) @map("reward_gold") @db.UnsignedInt` |
| `rewardGems` | `Int` | `@default(0) @map("reward_gems") @db.UnsignedInt` |
| `rewardItemId` | `Int?` | `@map("reward_item_id") @db.UnsignedInt` |
| `rewardItemQty` | `Int` | `@default(0) @map("reward_item_qty") @db.UnsignedInt` |
| `sortOrder` | `Int` | `@default(0) @map("sort_order")` |
| `rewardItem` | `Item?` | `@relation(fields: [rewardItemId], references: [id])` |
| `users` | `UserAchievement[]` | — |

`@@map("achievements")`

## UserAchievement

Trạng thái thành tựu của từng người.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `userId` | `Int` | `@map("user_id") @db.UnsignedInt` |
| `achievementId` | `Int` | `@map("achievement_id") @db.UnsignedInt` |
| `progress` | `Int` | `@default(0) @db.UnsignedInt` |
| `unlockedAt` | `DateTime?` | `@map("unlocked_at") @db.DateTime(0)` |
| `claimedAt` | `DateTime?` | `@map("claimed_at") @db.DateTime(0)` |
| `user` | `User` | `@relation(fields: [userId], references: [id], onDelete: Cascade)` |
| `achievement` | `Achievement` | `@relation(fields: [achievementId], references: [id])` |

`@@id([userId, achievementId])` · `@@map("user_achievements")`

## UserMonsterKill

Số lần tiêu diệt từng loài cho sổ quái.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `userId` | `Int` | `@map("user_id") @db.UnsignedInt` |
| `monsterId` | `Int` | `@map("monster_id") @db.UnsignedInt` |
| `kills` | `Int` | `@default(0) @db.UnsignedInt` |
| `firstKilledAt` | `DateTime?` | `@map("first_killed_at") @db.DateTime(0)` |
| `user` | `User` | `@relation(fields: [userId], references: [id], onDelete: Cascade)` |
| `monster` | `Monster` | `@relation(fields: [monsterId], references: [id])` |

`@@id([userId, monsterId])` · `@@map("user_monster_kills")`

## CurrencyLedger

Mỗi biến động coin hoặc gem, nguyên nhân, số dư sau giao dịch và mã tham chiếu.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `id` | `BigInt` | `@id @default(autoincrement()) @db.UnsignedBigInt` |
| `userId` | `Int` | `@map("user_id") @db.UnsignedInt` |
| `currency` | `Currency` | — |
| `amount` | `Int` | — |
| `balanceAfter` | `BigInt` | `@map("balance_after") @db.UnsignedBigInt` |
| `reason` | `LedgerReason` | — |
| `refId` | `BigInt?` | `@map("ref_id") @db.UnsignedBigInt` |
| `createdAt` | `DateTime` | `@default(now()) @map("created_at") @db.DateTime(0)` |
| `user` | `User` | `@relation(fields: [userId], references: [id], onDelete: Cascade)` |

`@@index([userId, createdAt], map: "idx_cl_user")` · `@@map("currency_ledger")`

## RewardReceipt

Biên nhận điểm danh, boss tuần và PvP theo tài khoản, loại và kỳ hoặc mã phòng.

| Trường | Kiểu | Ràng buộc và ánh xạ |
| --- | --- | --- |
| `userId` | `Int` | `@map("user_id") @db.UnsignedInt` |
| `kind` | `String` | `@db.VarChar(16)` |
| `key` | `String` | `@db.VarChar(48)` |
| `points` | `Int` | `@default(0)` |
| `payload` | `String` | `@db.Text` |
| `createdAt` | `DateTime` | `@default(now()) @map("created_at") @db.DateTime(0)` |
| `user` | `User` | `@relation(fields: [userId], references: [id], onDelete: Cascade)` |

`@@id([userId, kind, key])` · `@@index([kind, createdAt])` · `@@map("reward_receipts")`

## Enum

| Tên | Giá trị |
| --- | --- |
| UserRole | `player`, `admin` |
| Rarity | `common`, `rare`, `epic`, `legendary` |
| ItemCategory | `consumable`, `equipment`, `evolution_stone`, `material` |
| ItemEffect | `none`, `heal_hp`, `restore_mana`, `grant_exp`, `upgrade`, `evolve` |
| SessionStatus | `playing`, `win`, `lose`, `abandoned` |
| QuestPeriod | `once`, `daily`, `weekly` |
| QuestObjective | `kill_monsters`, `win_matches`, `play_matches`, `collect_item`, `evolve_pet`, `reach_level` |
| AchievementMetric | `total_kills`, `total_wins`, `total_matches`, `pets_owned`, `total_exp`, `playtime_sec`, `maps_cleared` |
| Currency | `gold`, `gems` |
| LedgerReason | `match_reward`, `quest`, `achievement`, `evolve`, `upgrade`, `shop`, `admin` |
| QuestStatus | `in_progress`, `completed`, `claimed` |
