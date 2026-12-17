# QuestScene

[← Mục lục](../README.md)

[Assets/Scenes/QuestScene.unity](../../Assets/Scenes/QuestScene.unity) · **Build 3**

Danh sách nhiệm vụ theo kỳ. Khi không thể nhận, so sánh progress, target và status từ /api/quests.

## Script của project gắn trực tiếp

| GameObject | Script | Giá trị cấp đầu trong scene |
| --- | --- | --- |
| `QuestScene/Scenes/BackButton` | [ScreenButton](../../Assets/Scripts/UI/ScreenButton.cs) | `target = 0` |


## Hierarchy lưu trong scene

Đường dẫn theo Transform. “Ẩn” là m_IsActive bằng 0 tại chính node. Bảng không trải các con kế thừa từ prefab hay UI tạo lúc chạy. Xem [prefab](../prefabs.md) và [vòng đời](../kien-truc.md).

| Đường dẫn | Component |
| --- | --- |
| `EventSystem` | Transform, InputSystemUIInputModule, EventSystem |
| `Main Camera` | Transform, AudioListener, Camera |
| `QuestScene/QuestBG` | RectTransform, Image, CanvasRenderer |
| `QuestScene/Scenes/BackButton` | RectTransform, Button, Image, CanvasRenderer, ScreenButton |
| `QuestScene/Scenes/DetailGroup/DetailBar` | RectTransform, Image, CanvasRenderer |
| `QuestScene/Scenes/DetailGroup/DetailClaimButton/Text (TMP)` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `QuestScene/Scenes/DetailGroup/DetailClaimButton` | RectTransform, Button, Image, CanvasRenderer |
| `QuestScene/Scenes/DetailGroup/DetailDesc` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `QuestScene/Scenes/DetailGroup/DetailIcon` | RectTransform, Image, CanvasRenderer |
| `QuestScene/Scenes/DetailGroup/DetailName` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `QuestScene/Scenes/DetailGroup/DetailProgress` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `QuestScene/Scenes/DetailGroup/DetailReward` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `QuestScene/Scenes/DetailGroup` | RectTransform |
| `QuestScene/Scenes/ListGroup/AchRow1` | RectTransform, Button, Image, CanvasRenderer |
| `QuestScene/Scenes/ListGroup/AchRow2` | RectTransform, Button, Image, CanvasRenderer |
| `QuestScene/Scenes/ListGroup/AchRow3` | RectTransform, Button, Image, CanvasRenderer |
| `QuestScene/Scenes/ListGroup/AchRow4` | RectTransform, Button, Image, CanvasRenderer |
| `QuestScene/Scenes/ListGroup/AchRow5` | RectTransform, Button, Image, CanvasRenderer |
| `QuestScene/Scenes/ListGroup` | RectTransform |
| `QuestScene/Scenes/PagerGroup/NextPage` | RectTransform, Button, Image, CanvasRenderer |
| `QuestScene/Scenes/PagerGroup/PageText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `QuestScene/Scenes/PagerGroup/PrePage` | RectTransform, Button, Image, CanvasRenderer |
| `QuestScene/Scenes/PagerGroup` | RectTransform |
| `QuestScene/Scenes/TitleText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `QuestScene/Scenes` | RectTransform |
| `QuestScene` | RectTransform, GraphicRaycaster, CanvasScaler, Canvas |
