# Prefab và thành phần

[← Mục lục](README.md)

Mỗi hàng là một prefab gốc. Số node chỉ tính GameObject lưu trực tiếp. Cột cuối liệt kê các prefab con nhận diện qua m_SourcePrefab. Một loại component chỉ được liệt kê một lần trên mỗi hàng.

| Tệp | Node | Component | Prefab con |
| --- | --- | --- | --- |
| [Assets/Art/Sprites/Effects/CarnivorousPlant/Prefabs/PlantBite.prefab](../Assets/Art/Sprites/Effects/CarnivorousPlant/Prefabs/PlantBite.prefab) | 1 | SpriteRenderer, Animator, CircleCollider2D, Rigidbody2D, SkillEffect | — |
| [Assets/Art/Sprites/Effects/CarnivorousPlant/Prefabs/PlantHeal.prefab](../Assets/Art/Sprites/Effects/CarnivorousPlant/Prefabs/PlantHeal.prefab) | 1 | SpriteRenderer, Animator, CircleCollider2D (tắt), Rigidbody2D, SkillEffect | — |
| [Assets/Art/Sprites/Effects/CarnivorousPlant/Prefabs/PlantThornWhip.prefab](../Assets/Art/Sprites/Effects/CarnivorousPlant/Prefabs/PlantThornWhip.prefab) | 1 | SpriteRenderer, Animator, CircleCollider2D, Rigidbody2D, SkillEffect | — |
| [Assets/Art/Sprites/Effects/CarnivorousPlant/Prefabs/PlantVenom.prefab](../Assets/Art/Sprites/Effects/CarnivorousPlant/Prefabs/PlantVenom.prefab) | 1 | SpriteRenderer, Animator, CircleCollider2D, Rigidbody2D, SkillEffect | — |
| [Assets/Art/Sprites/Effects/Dragon/Prefabs/dragon_echo.prefab](../Assets/Art/Sprites/Effects/Dragon/Prefabs/dragon_echo.prefab) | 1 | SpriteRenderer, Animator, CircleCollider2D, Rigidbody2D, SkillEffect | — |
| [Assets/Art/Sprites/Effects/Dragon/Prefabs/dragon_meteor.prefab](../Assets/Art/Sprites/Effects/Dragon/Prefabs/dragon_meteor.prefab) | 1 | SpriteRenderer, CircleCollider2D, Rigidbody2D, SkillEffect, Animator | — |
| [Assets/Art/Sprites/Effects/Dragon/Prefabs/dragon_nor.prefab](../Assets/Art/Sprites/Effects/Dragon/Prefabs/dragon_nor.prefab) | 1 | SpriteRenderer, Animator, CircleCollider2D, Rigidbody2D, SkillEffect | — |
| [Assets/Art/Sprites/Effects/Dragon/Prefabs/fire-breath.prefab](../Assets/Art/Sprites/Effects/Dragon/Prefabs/fire-breath.prefab) | 1 | SpriteRenderer, Animator, BoxCollider2D, Rigidbody2D, SkillEffect, BeamEffect | — |
| [Assets/Art/Sprites/Effects/Wolf/Prefabs/WolfClaw.prefab](../Assets/Art/Sprites/Effects/Wolf/Prefabs/WolfClaw.prefab) | 1 | SpriteRenderer, Animator, CircleCollider2D, Rigidbody2D, SkillEffect | — |
| [Assets/Art/Sprites/Effects/Wolf/Prefabs/WolfDash.prefab](../Assets/Art/Sprites/Effects/Wolf/Prefabs/WolfDash.prefab) | 1 | SpriteRenderer, Animator, CircleCollider2D, Rigidbody2D, SkillEffect | — |
| [Assets/Art/Sprites/Effects/Wolf/Prefabs/WolfFang.prefab](../Assets/Art/Sprites/Effects/Wolf/Prefabs/WolfFang.prefab) | 1 | SpriteRenderer, Animator, CircleCollider2D, Rigidbody2D, SkillEffect | — |
| [Assets/Art/Sprites/Effects/Wolf/Prefabs/WolfHowl.prefab](../Assets/Art/Sprites/Effects/Wolf/Prefabs/WolfHowl.prefab) | 1 | SpriteRenderer, Animator, CircleCollider2D, Rigidbody2D, SkillEffect | — |
| [Assets/Prefabs/Enemies/Enemy_Slime.prefab](../Assets/Prefabs/Enemies/Enemy_Slime.prefab) | 1 | Rigidbody2D, BoxCollider2D, SpriteRenderer, Health, EnemyAI, WorldBar | — |
| [Assets/Prefabs/Environment/Desert/Arch_Sandstone.prefab](../Assets/Prefabs/Environment/Desert/Arch_Sandstone.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Desert/Boulder.prefab](../Assets/Prefabs/Environment/Desert/Boulder.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Desert/Cactus_Round.prefab](../Assets/Prefabs/Environment/Desert/Cactus_Round.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Desert/Cactus_Tall.prefab](../Assets/Prefabs/Environment/Desert/Cactus_Tall.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Desert/Crystal_Large.prefab](../Assets/Prefabs/Environment/Desert/Crystal_Large.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Desert/Crystal_Small.prefab](../Assets/Prefabs/Environment/Desert/Crystal_Small.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Desert/Fossil_Ribs.prefab](../Assets/Prefabs/Environment/Desert/Fossil_Ribs.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Desert/Fossil_Skull.prefab](../Assets/Prefabs/Environment/Desert/Fossil_Skull.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Desert/Ground_Bank.prefab](../Assets/Prefabs/Environment/Desert/Ground_Bank.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Desert/Ground_Center.prefab](../Assets/Prefabs/Environment/Desert/Ground_Center.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Desert/Ground_Ledge.prefab](../Assets/Prefabs/Environment/Desert/Ground_Ledge.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Desert/Ground_Left.prefab](../Assets/Prefabs/Environment/Desert/Ground_Left.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Desert/Ground_Long.prefab](../Assets/Prefabs/Environment/Desert/Ground_Long.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Desert/Ground_Pillar.prefab](../Assets/Prefabs/Environment/Desert/Ground_Pillar.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Desert/Ground_RampDown.prefab](../Assets/Prefabs/Environment/Desert/Ground_RampDown.prefab) | 1 | SpriteRenderer, PolygonCollider2D | — |
| [Assets/Prefabs/Environment/Desert/Ground_RampUp.prefab](../Assets/Prefabs/Environment/Desert/Ground_RampUp.prefab) | 1 | SpriteRenderer, PolygonCollider2D | — |
| [Assets/Prefabs/Environment/Desert/Ground_Right.prefab](../Assets/Prefabs/Environment/Desert/Ground_Right.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Desert/Ground_Short.prefab](../Assets/Prefabs/Environment/Desert/Ground_Short.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Desert/Ground_Special.prefab](../Assets/Prefabs/Environment/Desert/Ground_Special.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Desert/Ground_TallPillar.prefab](../Assets/Prefabs/Environment/Desert/Ground_TallPillar.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Desert/Mineral_Salt.prefab](../Assets/Prefabs/Environment/Desert/Mineral_Salt.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Desert/Oasis_Pool.prefab](../Assets/Prefabs/Environment/Desert/Oasis_Pool.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Desert/Ore_Amber.prefab](../Assets/Prefabs/Environment/Desert/Ore_Amber.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Desert/Palm_Dry.prefab](../Assets/Prefabs/Environment/Desert/Palm_Dry.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Desert/Pebbles.prefab](../Assets/Prefabs/Environment/Desert/Pebbles.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Desert/Rock_Spire.prefab](../Assets/Prefabs/Environment/Desert/Rock_Spire.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Desert/Sand_Wisp.prefab](../Assets/Prefabs/Environment/Desert/Sand_Wisp.prefab) | 1 | SpriteRenderer, ForestAmbient | — |
| [Assets/Prefabs/Environment/Desert/Shrub_Dry.prefab](../Assets/Prefabs/Environment/Desert/Shrub_Dry.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Desert/Succulent.prefab](../Assets/Prefabs/Environment/Desert/Succulent.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Desert/Tumbleweed.prefab](../Assets/Prefabs/Environment/Desert/Tumbleweed.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/DesertMap_Designed.prefab](../Assets/Prefabs/Environment/DesertMap_Designed.prefab) | 14 | SpriteRenderer, BiomeBackdrop | Shrub_Dry ×6, Crystal_Small ×10, Sand_Wisp ×12, Ground_Center ×29, Tumbleweed ×6, Mineral_Salt ×10, Fossil_Skull ×1, Succulent ×5, Boulder ×5, Rock_Spire ×3, Pebbles ×6, Cactus_Tall ×5, Arch_Sandstone ×1, Ground_Pillar ×1, Palm_Dry ×2, Ground_Short ×7, Cactus_Round ×4, Oasis_Pool ×2, Ground_Long ×3, Ground_RampUp ×1, Crystal_Large ×1, Fossil_Ribs ×1, Ground_RampDown ×1, Ore_Amber ×1 |
| [Assets/Prefabs/Environment/Forest/Decorations/Bush_Large.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Bush_Large.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Bush_Moss.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Bush_Moss.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Bush_RockMoss.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Bush_RockMoss.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Bush_Round.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Bush_Round.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Bush_Small.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Bush_Small.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Bush_Wide.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Bush_Wide.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Canopy_Hanging.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Canopy_Hanging.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Crystal_CyanA.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Crystal_CyanA.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Crystal_CyanB.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Crystal_CyanB.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Crystal_Pink.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Crystal_Pink.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Fern_Large.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Fern_Large.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Flower_Blue.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Flower_Blue.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Flower_MagicBush.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Flower_MagicBush.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Flower_MagicSmall.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Flower_MagicSmall.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Flower_MagicTall.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Flower_MagicTall.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Flower_OrangeTall.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Flower_OrangeTall.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Flower_Pink.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Flower_Pink.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Flower_Purple.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Flower_Purple.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Flower_RedTall.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Flower_RedTall.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Flower_Yellow.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Flower_Yellow.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Grass_Low.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Grass_Low.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Grass_Sprout.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Grass_Sprout.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Grass_Tall.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Grass_Tall.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Grass_Tuft.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Grass_Tuft.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Leaves_Broad.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Leaves_Broad.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Leaves_Cluster.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Leaves_Cluster.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Log_Fallen.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Log_Fallen.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Lotus_Large.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Lotus_Large.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Mushroom_BlueLarge.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Mushroom_BlueLarge.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Mushroom_BlueSmall.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Mushroom_BlueSmall.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Mushroom_Orange.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Mushroom_Orange.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Mushroom_OrangeSmall.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Mushroom_OrangeSmall.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Mushroom_PurpleCluster.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Mushroom_PurpleCluster.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Mushroom_PurpleSmall.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Mushroom_PurpleSmall.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Mushroom_PurpleTall.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Mushroom_PurpleTall.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Plant_Moss.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Plant_Moss.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Rock_Large.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Rock_Large.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Rock_Pointed.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Rock_Pointed.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Rock_RoundA.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Rock_RoundA.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Rock_RoundB.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Rock_RoundB.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Rock_RoundC.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Rock_RoundC.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Rock_Small.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Rock_Small.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Rock_Tall.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Rock_Tall.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Rock_Tower.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Rock_Tower.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Shrub_Large.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Shrub_Large.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Stump_Old.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Stump_Old.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Tree_Ancient.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Tree_Ancient.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Tree_Round.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Tree_Round.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Tree_Tall.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Tree_Tall.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Tree_Young.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Tree_Young.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Vine_Arch.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Vine_Arch.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Vine_Long.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Vine_Long.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Vine_Loop.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Vine_Loop.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Decorations/Vine_Short.prefab](../Assets/Prefabs/Environment/Forest/Decorations/Vine_Short.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Effects/Pond_Forest.prefab](../Assets/Prefabs/Environment/Forest/Effects/Pond_Forest.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Effects/Sparkle_BlueA.prefab](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_BlueA.prefab) | 1 | SpriteRenderer, ForestAmbient | — |
| [Assets/Prefabs/Environment/Forest/Effects/Sparkle_BlueB.prefab](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_BlueB.prefab) | 1 | SpriteRenderer, ForestAmbient | — |
| [Assets/Prefabs/Environment/Forest/Effects/Sparkle_BlueSmall.prefab](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_BlueSmall.prefab) | 1 | SpriteRenderer, ForestAmbient | — |
| [Assets/Prefabs/Environment/Forest/Effects/Sparkle_BlueTiny.prefab](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_BlueTiny.prefab) | 1 | SpriteRenderer, ForestAmbient | — |
| [Assets/Prefabs/Environment/Forest/Effects/Sparkle_CyanA.prefab](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_CyanA.prefab) | 1 | SpriteRenderer, ForestAmbient | — |
| [Assets/Prefabs/Environment/Forest/Effects/Sparkle_CyanB.prefab](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_CyanB.prefab) | 1 | SpriteRenderer, ForestAmbient | — |
| [Assets/Prefabs/Environment/Forest/Effects/Sparkle_CyanSmall.prefab](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_CyanSmall.prefab) | 1 | SpriteRenderer, ForestAmbient | — |
| [Assets/Prefabs/Environment/Forest/Effects/Sparkle_CyanTiny.prefab](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_CyanTiny.prefab) | 1 | SpriteRenderer, ForestAmbient | — |
| [Assets/Prefabs/Environment/Forest/Effects/Sparkle_PinkA.prefab](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_PinkA.prefab) | 1 | SpriteRenderer, ForestAmbient | — |
| [Assets/Prefabs/Environment/Forest/Effects/Sparkle_PinkB.prefab](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_PinkB.prefab) | 1 | SpriteRenderer, ForestAmbient | — |
| [Assets/Prefabs/Environment/Forest/Effects/Sparkle_PinkC.prefab](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_PinkC.prefab) | 1 | SpriteRenderer, ForestAmbient | — |
| [Assets/Prefabs/Environment/Forest/Effects/Sparkle_PinkSmall.prefab](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_PinkSmall.prefab) | 1 | SpriteRenderer, ForestAmbient | — |
| [Assets/Prefabs/Environment/Forest/Effects/Sparkle_Purple.prefab](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_Purple.prefab) | 1 | SpriteRenderer, ForestAmbient | — |
| [Assets/Prefabs/Environment/Forest/Effects/Sparkle_TinyCyan.prefab](../Assets/Prefabs/Environment/Forest/Effects/Sparkle_TinyCyan.prefab) | 1 | SpriteRenderer, ForestAmbient | — |
| [Assets/Prefabs/Environment/Forest/Effects/Water_Ripple.prefab](../Assets/Prefabs/Environment/Forest/Effects/Water_Ripple.prefab) | 1 | SpriteRenderer, ForestAmbient | — |
| [Assets/Prefabs/Environment/Forest/Effects/Water_Splash.prefab](../Assets/Prefabs/Environment/Forest/Effects/Water_Splash.prefab) | 1 | SpriteRenderer, ForestAmbient | — |
| [Assets/Prefabs/Environment/Forest/Effects/Waterfall_Rocks.prefab](../Assets/Prefabs/Environment/Forest/Effects/Waterfall_Rocks.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Effects/Waterfall_Stream.prefab](../Assets/Prefabs/Environment/Forest/Effects/Waterfall_Stream.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Forest/Ground/Ground_Long.prefab](../Assets/Prefabs/Environment/Forest/Ground/Ground_Long.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Forest/Ground/Ground_Pillar.prefab](../Assets/Prefabs/Environment/Forest/Ground/Ground_Pillar.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Forest/Ground/Ground_Short.prefab](../Assets/Prefabs/Environment/Forest/Ground/Ground_Short.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Forest/Ground/Ground_SlopeDown.prefab](../Assets/Prefabs/Environment/Forest/Ground/Ground_SlopeDown.prefab) | 1 | SpriteRenderer, PolygonCollider2D | — |
| [Assets/Prefabs/Environment/Forest/Ground/Ground_SlopeUp.prefab](../Assets/Prefabs/Environment/Forest/Ground/Ground_SlopeUp.prefab) | 1 | SpriteRenderer, PolygonCollider2D | — |
| [Assets/Prefabs/Environment/ForestMap_Designed.prefab](../Assets/Prefabs/Environment/ForestMap_Designed.prefab) | 11 | — | Sparkle_PinkA ×13, Sparkle_CyanA ×13, Bush_Large ×9, Waterfall_Rocks ×1, Mushroom_PurpleSmall ×6, Mushroom_OrangeSmall ×12, Tree_Ancient ×15, Tree_Tall ×22, Ground_SlopeUp ×4, Rock_RoundA ×10, Ground_Short ×10, Flower_Pink ×12, Grass_Tuft ×11, Log_Fallen ×1, Water_Splash ×1, Canopy_Hanging ×14, Tree_Young ×12, Sparkle_CyanTiny ×1, Sparkle_CyanB ×1, Sparkle_BlueA ×13, Sparkle_CyanSmall ×13, Flower_Yellow ×11, Bush_Small ×12, Ground_Long ×19, Fern_Large ×11, Grass_Low ×12, Crystal_CyanB ×5, Mushroom_BlueLarge ×8, Flower_Blue ×18, Crystal_CyanA ×10, Tree_Round ×19, Water_Ripple ×1, Vine_Arch ×7, Rock_Large ×1, Sparkle_TinyCyan ×1, Sparkle_BlueSmall ×1, Mushroom_PurpleCluster ×7, Flower_MagicSmall ×1, Bush_RockMoss ×1, Rock_RoundB ×1, Crystal_Pink ×6, Rock_Tower ×1, Mushroom_PurpleTall ×1, Plant_Moss ×1, Grass_Sprout ×10, Leaves_Broad ×1, Lotus_Large ×1, Vine_Short ×1, Bush_Moss ×1, Sparkle_PinkSmall ×1, Sparkle_BlueB ×1, Mushroom_BlueSmall ×1, Flower_OrangeTall ×1, Flower_MagicTall ×1, Sparkle_Purple ×1, Flower_MagicBush ×1, Bush_Round ×1, Mushroom_Orange ×1, Ground_Pillar ×1, Flower_Purple ×1, Sparkle_BlueTiny ×1, Rock_Tall ×1, Ground_SlopeDown ×1, Shrub_Large ×1, Flower_RedTall ×1, Sparkle_PinkC ×1, Waterfall_Stream ×1, Bush_Wide ×1, Rock_Small ×1, Vine_Loop ×1, Rock_Pointed ×1, Sparkle_PinkB ×1, Pond_Forest ×1, Leaves_Cluster ×1, Rock_RoundC ×1, Stump_Old ×1, Vine_Long ×1, Grass_Tall ×1 |
| [Assets/Prefabs/Environment/Snow/Berry_Bush.prefab](../Assets/Prefabs/Environment/Snow/Berry_Bush.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Snow/Boulder_Snow.prefab](../Assets/Prefabs/Environment/Snow/Boulder_Snow.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Snow/Branch_Frozen.prefab](../Assets/Prefabs/Environment/Snow/Branch_Frozen.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Snow/Crystal_Large.prefab](../Assets/Prefabs/Environment/Snow/Crystal_Large.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Snow/Crystal_Small.prefab](../Assets/Prefabs/Environment/Snow/Crystal_Small.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Snow/Frost_Flower.prefab](../Assets/Prefabs/Environment/Snow/Frost_Flower.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Snow/Ground_Bank.prefab](../Assets/Prefabs/Environment/Snow/Ground_Bank.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Snow/Ground_Center.prefab](../Assets/Prefabs/Environment/Snow/Ground_Center.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Snow/Ground_Ledge.prefab](../Assets/Prefabs/Environment/Snow/Ground_Ledge.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Snow/Ground_Left.prefab](../Assets/Prefabs/Environment/Snow/Ground_Left.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Snow/Ground_Long.prefab](../Assets/Prefabs/Environment/Snow/Ground_Long.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Snow/Ground_Pillar.prefab](../Assets/Prefabs/Environment/Snow/Ground_Pillar.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Snow/Ground_RampDown.prefab](../Assets/Prefabs/Environment/Snow/Ground_RampDown.prefab) | 1 | SpriteRenderer, PolygonCollider2D | — |
| [Assets/Prefabs/Environment/Snow/Ground_RampUp.prefab](../Assets/Prefabs/Environment/Snow/Ground_RampUp.prefab) | 1 | SpriteRenderer, PolygonCollider2D | — |
| [Assets/Prefabs/Environment/Snow/Ground_Right.prefab](../Assets/Prefabs/Environment/Snow/Ground_Right.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Snow/Ground_Short.prefab](../Assets/Prefabs/Environment/Snow/Ground_Short.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Snow/Ground_Special.prefab](../Assets/Prefabs/Environment/Snow/Ground_Special.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Snow/Ground_TallPillar.prefab](../Assets/Prefabs/Environment/Snow/Ground_TallPillar.prefab) | 1 | SpriteRenderer, BoxCollider2D | — |
| [Assets/Prefabs/Environment/Snow/Ice_Spikes.prefab](../Assets/Prefabs/Environment/Snow/Ice_Spikes.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Snow/Icicles.prefab](../Assets/Prefabs/Environment/Snow/Icicles.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Snow/Ore_Sapphire.prefab](../Assets/Prefabs/Environment/Snow/Ore_Sapphire.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Snow/Pine_Medium.prefab](../Assets/Prefabs/Environment/Snow/Pine_Medium.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Snow/Pine_Small.prefab](../Assets/Prefabs/Environment/Snow/Pine_Small.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Snow/Pine_Tall.prefab](../Assets/Prefabs/Environment/Snow/Pine_Tall.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Snow/Pond_Frozen.prefab](../Assets/Prefabs/Environment/Snow/Pond_Frozen.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Snow/Rock_Icy.prefab](../Assets/Prefabs/Environment/Snow/Rock_Icy.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Snow/Rock_Jagged.prefab](../Assets/Prefabs/Environment/Snow/Rock_Jagged.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Snow/Snow_Sparkles.prefab](../Assets/Prefabs/Environment/Snow/Snow_Sparkles.prefab) | 1 | SpriteRenderer, ForestAmbient | — |
| [Assets/Prefabs/Environment/Snow/Snowdrift.prefab](../Assets/Prefabs/Environment/Snow/Snowdrift.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/Snow/Waterfall_Frozen.prefab](../Assets/Prefabs/Environment/Snow/Waterfall_Frozen.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Environment/SnowMap_Designed.prefab](../Assets/Prefabs/Environment/SnowMap_Designed.prefab) | 14 | SpriteRenderer, BiomeBackdrop | Pine_Medium ×12, Snow_Sparkles ×46, Ground_Long ×9, Ground_Special ×20, Rock_Icy ×10, Ice_Spikes ×10, Crystal_Small ×7, Pine_Tall ×8, Snowdrift ×8, Frost_Flower ×16, Ground_Center ×19, Crystal_Large ×8, Ore_Sapphire ×8, Berry_Bush ×10, Pine_Small ×8, Boulder_Snow ×10, Ground_RampDown ×1, Waterfall_Frozen ×1, Icicles ×5, Rock_Jagged ×1, Branch_Frozen ×2, Pond_Frozen ×2, Ground_Short ×1, Ground_RampUp ×1 |
| [Assets/Prefabs/Items/Item_EvolutionStone.prefab](../Assets/Prefabs/Items/Item_EvolutionStone.prefab) | 2 | SpriteRenderer, CircleCollider2D | — |
| [Assets/Prefabs/Items/Item_HealthFruit.prefab](../Assets/Prefabs/Items/Item_HealthFruit.prefab) | 2 | SpriteRenderer, CircleCollider2D | — |
| [Assets/Prefabs/Items/Item_UpgradeStone.prefab](../Assets/Prefabs/Items/Item_UpgradeStone.prefab) | 2 | CircleCollider2D, SpriteRenderer | — |
| [Assets/Prefabs/Items/Item_XPCrystal.prefab](../Assets/Prefabs/Items/Item_XPCrystal.prefab) | 2 | CircleCollider2D, SpriteRenderer | — |
| [Assets/Prefabs/Players/CarnivorousPlant_Pet.prefab](../Assets/Prefabs/Players/CarnivorousPlant_Pet.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Players/Dragon_Pet.prefab](../Assets/Prefabs/Players/Dragon_Pet.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Players/Wolf_Pet.prefab](../Assets/Prefabs/Players/Wolf_Pet.prefab) | 1 | SpriteRenderer | — |
| [Assets/Prefabs/Players/Wolf_TestPlayer.prefab](../Assets/Prefabs/Players/Wolf_TestPlayer.prefab) | 2 | SpriteRenderer, Animator, Rigidbody2D, CapsuleCollider2D, ForestPlayerController | — |
| [Assets/Prefabs/UI/PetRow.prefab](../Assets/Prefabs/UI/PetRow.prefab) | 5 | CanvasRenderer, TextMeshProUGUI, Image, Mask, Button | — |
