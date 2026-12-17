# GamePlayMap1

[← Mục lục](../README.md)

[Assets/Scenes/GamePlayMap1.unity](../../Assets/Scenes/GamePlayMap1.unity) · **Build 10**

Rừng nguyên sinh. Nấm tinh, Cóc độc và Cổ thụ. Cũng là scene nền dùng chung của hang và đấu trường.

## Script của project gắn trực tiếp

| GameObject | Script | Giá trị cấp đầu trong scene |
| --- | --- | --- |
| `Main Camera` | [ForestCameraFollow](../../Assets/Scripts/Environment/ForestCameraFollow.cs) | `target = Player`<br>`mapMin = {x: -5, y: -3}`<br>`mapMax = {x: 107, y: 12}`<br>`offset = {x: 2, y: 2.3}`<br>`smoothTime = 0.25` |
| `GameplaySystems` | [GameManager](../../Assets/Scripts/Gameplay/GameManager.cs) | `player = Player`<br>`spawner = GameplaySystems`<br>`gameOverPanel = GameCanvas/GameOverPanel`<br>`winPanel = GameCanvas/WinPanel` |
| `GameplaySystems` | [EnemySpawner](../../Assets/Scripts/Gameplay/EnemySpawner.cs) | `enemyPrefab = Assets/Prefabs/Enemies/Enemy_Slime.prefab`<br>`totalToSpawn = 10`<br>`maxAlive = 4`<br>`interval = 2`<br>`startDelay = 1`<br>`areaWidth = 20`<br>`rayHeight = 10`<br>`groundMask = xem YAML`<br>`spawnLift = 0.6`<br>`spawnPoints = []` |
| `Player` | [PlayerController2D](../../Assets/Scripts/PlayerController2D.cs) | `speed = 6`<br>`verticalSpeed = 5`<br>`acceleration = 30`<br>`sprite = Player`<br>`anim = Player` |
| `Player` | [SkillManager](../../Assets/Scripts/Core/SkillManager.cs) | `skills = xem YAML`<br>`sprite = chưa gán` |
| `Player` | [Health](../../Assets/Scripts/Gameplay/Health.cs) | `maxHealth = 100`<br>`showPopup = 1`<br>`popupColor = {r: 1, g: 1, b: 1, a: 1}`<br>`popupOffset = {x: 0, y: 1, z: 0}` |
| `Player` | [Mana](../../Assets/Scripts/Gameplay/Mana.cs) | `maxMana = 100`<br>`regenPerSecond = 5` |
| `GameCanvas/HPBar` | [UIBar](../../Assets/Scripts/Gameplay/UIBar.cs) | `source = 0`<br>`target = chưa gán`<br>`fill = GameCanvas/HPBar/Fill`<br>`label = GameCanvas/HPBar/Label`<br>`smooth = 10` |
| `GameCanvas/MPBar` | [UIBar](../../Assets/Scripts/Gameplay/UIBar.cs) | `source = 1`<br>`target = chưa gán`<br>`fill = GameCanvas/MPBar/Fill`<br>`label = GameCanvas/MPBar/Label`<br>`smooth = 10` |


## Prefab tham chiếu

| Nguồn | Số instance |
| --- | --- |
| [Assets/Prefabs/Players/Wolf_TestPlayer.prefab](../../Assets/Prefabs/Players/Wolf_TestPlayer.prefab) | 1 |
| [Assets/Prefabs/Environment/ForestMap_Designed.prefab](../../Assets/Prefabs/Environment/ForestMap_Designed.prefab) | 1 |

## Hierarchy lưu trong scene

Đường dẫn theo Transform. “Ẩn” là m_IsActive bằng 0 tại chính node. Bảng không trải các con kế thừa từ prefab hay UI tạo lúc chạy. Xem [prefab](../prefabs.md) và [vòng đời](../kien-truc.md).

| Đường dẫn | Component |
| --- | --- |
| `Environment/Background/map1_0` · ẩn | Transform, SpriteRenderer |
| `Environment/Background` | Transform |
| `Environment/Decorations/Rock_01` | Transform, SpriteRenderer |
| `Environment/Decorations/Tree_01` | Transform, SpriteRenderer |
| `Environment/Decorations` | Transform |
| `Environment/Ground/Ground_Long_01` | Transform, SpriteRenderer |
| `Environment/Ground` | Transform |
| `Environment` · ẩn | Transform |
| `EventSystem` | Transform, InputSystemUIInputModule, EventSystem |
| `GameCanvas/GameOverPanel/Text (TMP)` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `GameCanvas/GameOverPanel` · ẩn | RectTransform, Image, CanvasRenderer |
| `GameCanvas/HPBar/Fill` | RectTransform, Image, CanvasRenderer |
| `GameCanvas/HPBar/Label` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `GameCanvas/HPBar` | RectTransform, UIBar, Image, CanvasRenderer |
| `GameCanvas/MPBar/Fill` | RectTransform, Image, CanvasRenderer |
| `GameCanvas/MPBar/Label` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `GameCanvas/MPBar` | RectTransform, UIBar, Image, CanvasRenderer |
| `GameCanvas/Skill1/SkillButton` | RectTransform, Button, Image, CanvasRenderer |
| `GameCanvas/Skill1` | RectTransform |
| `GameCanvas/Skill2/SkillButton` | RectTransform, Button, Image, CanvasRenderer |
| `GameCanvas/Skill2` | RectTransform |
| `GameCanvas/Skill3/SkillButton` | RectTransform, Button, Image, CanvasRenderer |
| `GameCanvas/Skill3` | RectTransform |
| `GameCanvas/Skill4/SkillButton` | RectTransform, Button, Image, CanvasRenderer |
| `GameCanvas/Skill4` | RectTransform |
| `GameCanvas/WinPanel/Text (TMP)` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `GameCanvas/WinPanel` · ẩn | RectTransform, Image, CanvasRenderer |
| `GameCanvas` | RectTransform, GraphicRaycaster, CanvasScaler, Canvas |
| `GameplaySystems` | Transform, GameManager, EnemySpawner |
| `Main Camera` | Transform, AudioListener, Camera, UniversalAdditionalCameraData, ForestCameraFollow |
| `Player/FirePoint1` | Transform |
| `Player/FirePoint2` | Transform |
| `Player` | Transform, Animator, PlayerController2D, CapsuleCollider2D, Rigidbody2D, SpriteRenderer, SkillManager, Health, Mana |
| `Walls/MapCeiling` | Transform, BoxCollider2D |
| `Walls/MapFloor` | Transform, BoxCollider2D |
| `Walls/WallLeft` | Transform, BoxCollider2D |
| `Walls/WallRight` | Transform, BoxCollider2D |
| `Walls` | Transform |
