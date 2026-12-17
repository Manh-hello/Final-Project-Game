# AchievementScene

[← Mục lục](../README.md)

[Assets/Scenes/AchievementScene.unity](../../Assets/Scenes/AchievementScene.unity) · **Build 4**

Danh sách thành tựu dài hạn. Phân biệt trạng thái đã mở với đã nhận thưởng.

## Script của project gắn trực tiếp

| GameObject | Script | Giá trị cấp đầu trong scene |
| --- | --- | --- |
| `AchievementScene/Scenes/BackButton` | [ScreenButton](../../Assets/Scripts/UI/ScreenButton.cs) | `target = 0` |


## Hierarchy lưu trong scene

Đường dẫn theo Transform. “Ẩn” là m_IsActive bằng 0 tại chính node. Bảng không trải các con kế thừa từ prefab hay UI tạo lúc chạy. Xem [prefab](../prefabs.md) và [vòng đời](../kien-truc.md).

| Đường dẫn | Component |
| --- | --- |
| `AchievementScene/AchievementBG` | RectTransform, Image, CanvasRenderer |
| `AchievementScene/Scenes/BackButton` | RectTransform, Button, Image, CanvasRenderer, ScreenButton |
| `AchievementScene/Scenes/DetailGroup/DetailBar` | RectTransform, Image, CanvasRenderer |
| `AchievementScene/Scenes/DetailGroup/DetailClaimButton/Text (TMP)` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `AchievementScene/Scenes/DetailGroup/DetailClaimButton` | RectTransform, Button, Image, CanvasRenderer |
| `AchievementScene/Scenes/DetailGroup/DetailDesc` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `AchievementScene/Scenes/DetailGroup/DetailIcon` | RectTransform, Image, CanvasRenderer |
| `AchievementScene/Scenes/DetailGroup/DetailName` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `AchievementScene/Scenes/DetailGroup/DetailProgress` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `AchievementScene/Scenes/DetailGroup/DetailReward` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `AchievementScene/Scenes/DetailGroup` | RectTransform |
| `AchievementScene/Scenes/ListGroup/AchRow1` | RectTransform, Button, Image, CanvasRenderer |
| `AchievementScene/Scenes/ListGroup/AchRow2` | RectTransform, Button, Image, CanvasRenderer |
| `AchievementScene/Scenes/ListGroup/AchRow3` | RectTransform, Button, Image, CanvasRenderer |
| `AchievementScene/Scenes/ListGroup/AchRow4` | RectTransform, Button, Image, CanvasRenderer |
| `AchievementScene/Scenes/ListGroup/AchRow5` | RectTransform, Button, Image, CanvasRenderer |
| `AchievementScene/Scenes/ListGroup` | RectTransform |
| `AchievementScene/Scenes/PagerGroup/NextPage` | RectTransform, Button, Image, CanvasRenderer |
| `AchievementScene/Scenes/PagerGroup/PageText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `AchievementScene/Scenes/PagerGroup/PrePage` | RectTransform, Button, Image, CanvasRenderer |
| `AchievementScene/Scenes/PagerGroup` | RectTransform |
| `AchievementScene/Scenes/TitleText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `AchievementScene/Scenes` | RectTransform |
| `AchievementScene` | RectTransform, GraphicRaycaster, CanvasScaler, Canvas |
| `EventSystem` | Transform, InputSystemUIInputModule, EventSystem |
| `Main Camera` | Transform, AudioListener, Camera |
