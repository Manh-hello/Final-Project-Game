# PlayerScene

[← Mục lục](../README.md)

[Assets/Scenes/PlayerScene.unity](../../Assets/Scenes/PlayerScene.unity) · **Build 5**

Chọn thú, xem kỹ năng, nâng cấp và tiến hóa. Bấm icon để đổi kỹ năng, đối chiếu skillPage với slotIndex.

## Script của project gắn trực tiếp

| GameObject | Script | Giá trị cấp đầu trong scene |
| --- | --- | --- |
| `PlayerScene/Screens/SettingButton` | [ScreenButton](../../Assets/Scripts/UI/ScreenButton.cs) | `target = 8` |
| `PlayerScene/Screens/BackButton` | [ScreenButton](../../Assets/Scripts/UI/ScreenButton.cs) | `target = 0` |


## Prefab tham chiếu

| Nguồn | Số instance |
| --- | --- |
| [Assets/Prefabs/UI/PetRow.prefab](../../Assets/Prefabs/UI/PetRow.prefab) | 5 |

## Hierarchy lưu trong scene

Đường dẫn theo Transform. “Ẩn” là m_IsActive bằng 0 tại chính node. Bảng không trải các con kế thừa từ prefab hay UI tạo lúc chạy. Xem [prefab](../prefabs.md) và [vòng đời](../kien-truc.md).

| Đường dẫn | Component |
| --- | --- |
| `EventSystem` | Transform, InputSystemUIInputModule, EventSystem |
| `Main Camera` | Transform, AudioListener, Camera |
| `PlayerScene/ProfileBG` | RectTransform, Image, CanvasRenderer |
| `PlayerScene/Screens/'ActionGroup       '/EquipButton/Text (TMP)` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `PlayerScene/Screens/'ActionGroup       '/EquipButton` | RectTransform, Button, Image, CanvasRenderer |
| `PlayerScene/Screens/'ActionGroup       '/EvolveButton/Text (TMP)` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `PlayerScene/Screens/'ActionGroup       '/EvolveButton` | RectTransform, Button, Image, CanvasRenderer |
| `PlayerScene/Screens/'ActionGroup       '` | RectTransform |
| `PlayerScene/Screens/'CharacterGroup    '/CharLevel` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `PlayerScene/Screens/'CharacterGroup    '/CharName` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `PlayerScene/Screens/'CharacterGroup    '/Image` | RectTransform, Image, CanvasRenderer |
| `PlayerScene/Screens/'CharacterGroup    '` | RectTransform |
| `PlayerScene/Screens/'SkillInfoGroup    '/SkillDesc` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `PlayerScene/Screens/'SkillInfoGroup    '/SkillIconMask/SkillIcon` | RectTransform, Image, CanvasRenderer |
| `PlayerScene/Screens/'SkillInfoGroup    '/SkillIconMask` | RectTransform, Mask, Image, CanvasRenderer |
| `PlayerScene/Screens/'SkillInfoGroup    '/SkillName` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `PlayerScene/Screens/'SkillInfoGroup    '` | RectTransform |
| `PlayerScene/Screens/BackButton` | RectTransform, ScreenButton, Button, Image, CanvasRenderer |
| `PlayerScene/Screens/ListGroup` | RectTransform |
| `PlayerScene/Screens/SettingButton` | RectTransform, Button, Image, CanvasRenderer, ScreenButton |
| `PlayerScene/Screens/TitleText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `PlayerScene/Screens` | RectTransform |
| `PlayerScene` | RectTransform, GraphicRaycaster, CanvasScaler, Canvas |
