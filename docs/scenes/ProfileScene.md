# ProfileScene

[← Mục lục](../README.md)

[Assets/Scenes/ProfileScene.unity](../../Assets/Scenes/ProfileScene.unity) · **Build 2**

Hồ sơ tài khoản và ảnh thú. Cấp tài khoản và cấp thú thuộc hai bản ghi khác nhau.

## Script của project gắn trực tiếp

| GameObject | Script | Giá trị cấp đầu trong scene |
| --- | --- | --- |
| `ProfileScreen/Screens/TopBar/SettingsButton` | [ScreenButton](../../Assets/Scripts/UI/ScreenButton.cs) | `target = 8` |
| `ProfileScreen/Screens/TopBar/BackButton` | [ScreenButton](../../Assets/Scripts/UI/ScreenButton.cs) | `target = 0` |


## Hierarchy lưu trong scene

Đường dẫn theo Transform. “Ẩn” là m_IsActive bằng 0 tại chính node. Bảng không trải các con kế thừa từ prefab hay UI tạo lúc chạy. Xem [prefab](../prefabs.md) và [vòng đời](../kien-truc.md).

| Đường dẫn | Component |
| --- | --- |
| `EventSystem` | Transform, InputSystemUIInputModule, EventSystem |
| `Main Camera` | Transform, AudioListener, Camera |
| `ProfileScreen/ProfileBG` | RectTransform, Image, CanvasRenderer |
| `ProfileScreen/Screens/BottomTabGroup` | RectTransform |
| `ProfileScreen/Screens/CharacterGroup/CharImage` | RectTransform, Image, CanvasRenderer |
| `ProfileScreen/Screens/CharacterGroup/CharName` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `ProfileScreen/Screens/CharacterGroup` | RectTransform |
| `ProfileScreen/Screens/InfoLeftGroup/AvatarMask/AvatarImage` | RectTransform, Image, CanvasRenderer |
| `ProfileScreen/Screens/InfoLeftGroup/AvatarMask` | RectTransform, Image, CanvasRenderer, Mask |
| `ProfileScreen/Screens/InfoLeftGroup/LevelText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `ProfileScreen/Screens/InfoLeftGroup/NameText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `ProfileScreen/Screens/InfoLeftGroup/StatAchievement` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `ProfileScreen/Screens/InfoLeftGroup/StatMap` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `ProfileScreen/Screens/InfoLeftGroup/StatPets` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `ProfileScreen/Screens/InfoLeftGroup/StatPlayTime` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `ProfileScreen/Screens/InfoLeftGroup/StatScore` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `ProfileScreen/Screens/InfoLeftGroup` | RectTransform |
| `ProfileScreen/Screens/StatRightGroup/StatBestMap` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `ProfileScreen/Screens/StatRightGroup/StatBestTime` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `ProfileScreen/Screens/StatRightGroup/StatKills` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `ProfileScreen/Screens/StatRightGroup/StatRank` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `ProfileScreen/Screens/StatRightGroup/StatWins` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `ProfileScreen/Screens/StatRightGroup` | RectTransform |
| `ProfileScreen/Screens/TopBar/'CoinText '` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `ProfileScreen/Screens/TopBar/BackButton` | RectTransform, Button, Image, CanvasRenderer, ScreenButton |
| `ProfileScreen/Screens/TopBar/GemText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `ProfileScreen/Screens/TopBar/SettingsButton` | RectTransform, Button, Image, CanvasRenderer, ScreenButton |
| `ProfileScreen/Screens/TopBar/TitleText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `ProfileScreen/Screens/TopBar` | RectTransform |
| `ProfileScreen/Screens` | RectTransform |
| `ProfileScreen` | RectTransform, GraphicRaycaster, CanvasScaler, Canvas |
