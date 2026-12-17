# GamePlayMap2

[← Mục lục](../README.md)

[Assets/Scenes/GamePlayMap2.unity](../../Assets/Scenes/GamePlayMap2.unity) · **Build 11**

Sa mạc tử địa. Bọ cạp, Hổ mang và Hoàng đế cát. Kiểm tra mở khóa sau khi thắng rừng.

## Script của project gắn trực tiếp

| GameObject | Script | Giá trị cấp đầu trong scene |
| --- | --- | --- |
| `Main Camera` | [ForestCameraFollow](../../Assets/Scripts/Environment/ForestCameraFollow.cs) | `target = Player`<br>`mapMin = {x: -5, y: -3}`<br>`mapMax = {x: 131, y: 13}`<br>`offset = {x: 2, y: 2.3}`<br>`smoothTime = 0.25` |
| `Player` | [PlayerController2D](../../Assets/Scripts/PlayerController2D.cs) | `speed = 6`<br>`verticalSpeed = 5`<br>`acceleration = 30`<br>`sprite = Player`<br>`anim = Player` |
| `Player` | [SkillManager](../../Assets/Scripts/Core/SkillManager.cs) | `skills = xem YAML`<br>`sprite = chưa gán` |


## Prefab tham chiếu

| Nguồn | Số instance |
| --- | --- |
| [Assets/Prefabs/Items/Item_EvolutionStone.prefab](../../Assets/Prefabs/Items/Item_EvolutionStone.prefab) | 2 |
| [Assets/Prefabs/Items/Item_XPCrystal.prefab](../../Assets/Prefabs/Items/Item_XPCrystal.prefab) | 3 |
| [Assets/Prefabs/Items/Item_UpgradeStone.prefab](../../Assets/Prefabs/Items/Item_UpgradeStone.prefab) | 3 |
| [Assets/Prefabs/Items/Item_HealthFruit.prefab](../../Assets/Prefabs/Items/Item_HealthFruit.prefab) | 2 |
| [Assets/Prefabs/Environment/DesertMap_Designed.prefab](../../Assets/Prefabs/Environment/DesertMap_Designed.prefab) | 1 |

## Hierarchy lưu trong scene

Đường dẫn theo Transform. “Ẩn” là m_IsActive bằng 0 tại chính node. Bảng không trải các con kế thừa từ prefab hay UI tạo lúc chạy. Xem [prefab](../prefabs.md) và [vòng đời](../kien-truc.md).

| Đường dẫn | Component |
| --- | --- |
| `EventSystem` | Transform, InputSystemUIInputModule, EventSystem |
| `GameCanvas/Skill1/SkillButton` | RectTransform, Button, Image, CanvasRenderer |
| `GameCanvas/Skill1` | RectTransform |
| `GameCanvas/Skill2/SkillButton` | RectTransform, Button, Image, CanvasRenderer |
| `GameCanvas/Skill2` | RectTransform |
| `GameCanvas/Skill3/SkillButton` | RectTransform, Button, Image, CanvasRenderer |
| `GameCanvas/Skill3` | RectTransform |
| `GameCanvas/Skill4/SkillButton` | RectTransform, Button, Image, CanvasRenderer |
| `GameCanvas/Skill4` | RectTransform |
| `GameCanvas` | RectTransform, GraphicRaycaster, CanvasScaler, Canvas |
| `Items_Preview` | Transform |
| `Main Camera` | Transform, AudioListener, Camera, UniversalAdditionalCameraData, ForestCameraFollow |
| `Player/FirePoint1` | Transform |
| `Player/FirePoint2` | Transform |
| `Player` | Transform, Animator, PlayerController2D, CapsuleCollider2D, Rigidbody2D, SpriteRenderer, SkillManager |
| `Walls/MapCeiling` | Transform, BoxCollider2D |
| `Walls/MapFloor` | Transform, BoxCollider2D |
| `Walls/WallLeft` | Transform, BoxCollider2D |
| `Walls/WallRight` | Transform, BoxCollider2D |
| `Walls` | Transform |
