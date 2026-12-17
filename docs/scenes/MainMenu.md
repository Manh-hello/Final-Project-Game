# MainMenu

[← Mục lục](../README.md)

[Assets/Scenes/MainMenu.unity](../../Assets/Scenes/MainMenu.unity) · **Build 1**

Chọn một trong ba map, xem ví và thú. Sổ tay, SHOP, Khai thác và Đấu hạng do MountBook thêm khi có phiên.

## Script của project gắn trực tiếp

| GameObject | Script | Giá trị cấp đầu trong scene |
| --- | --- | --- |
| `MainCanvas/Screens/HubScreen/ProfileGroup/ProfileButton` | [ScreenButton](../../Assets/Scripts/UI/ScreenButton.cs) | `target = 3` |
| `MainCanvas/Screens/HubScreen/SideNavGroup/NavAchievement` | [ScreenButton](../../Assets/Scripts/UI/ScreenButton.cs) | `target = 6` |
| `MainCanvas/Screens/HubScreen/SideNavGroup/NavInventory` | [ScreenButton](../../Assets/Scripts/UI/ScreenButton.cs) | `target = 4` |
| `MainCanvas/Screens/HubScreen/SideNavGroup/NavPlayer` | [ScreenButton](../../Assets/Scripts/UI/ScreenButton.cs) | `target = 2` |
| `MainCanvas/Screens/HubScreen` | [UIScreen](../../Assets/Scripts/UI/UIScreen.cs) | — |
| `MainCanvas/Screens/HubScreen/SideNavGroup/NavQuest` | [ScreenButton](../../Assets/Scripts/UI/ScreenButton.cs) | `target = 5` |
| `MainCanvas/Screens/HubScreen/EnterButton` | [LoadSceneButton](../../Assets/Scripts/UI/LoadSceneButton.cs) | `sceneName = GamePlayMap1`<br>`loadingScene = LoadingMap1Scene` |
| `MainCanvas` | [UIScreenManager](../../Assets/Scripts/UI/UIScreenManager.cs) | `screens = xem YAML`<br>`startScreen = 0` |
| `MainCanvas/Screens/HubScreen/CurrencyGroup/SettingsButton` | [ScreenButton](../../Assets/Scripts/UI/ScreenButton.cs) | `target = 8` |


## Hierarchy lưu trong scene

Đường dẫn theo Transform. “Ẩn” là m_IsActive bằng 0 tại chính node. Bảng không trải các con kế thừa từ prefab hay UI tạo lúc chạy. Xem [prefab](../prefabs.md) và [vòng đời](../kien-truc.md).

| Đường dẫn | Component |
| --- | --- |
| `EventSystem` | Transform, InputSystemUIInputModule, EventSystem |
| `Main Camera` | Transform, AudioListener, Camera, UniversalAdditionalCameraData |
| `MainCanvas/MainBG` | RectTransform, Image, CanvasRenderer |
| `MainCanvas/MapCardHitArea1` | RectTransform, Button, Image, CanvasRenderer |
| `MainCanvas/MapCardHitArea2` | RectTransform, Button, Image, CanvasRenderer |
| `MainCanvas/MapCardHitArea3` | RectTransform, Button, Image, CanvasRenderer |
| `MainCanvas/Popups` | RectTransform |
| `MainCanvas/Screens/HubScreen/CharacterGroup/CharLevel` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/CharacterGroup/CharName` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/CharacterGroup/Image` | RectTransform, Image, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/CharacterGroup` | RectTransform |
| `MainCanvas/Screens/HubScreen/CurrencyGroup/CoinText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/CurrencyGroup/GemText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/CurrencyGroup/SettingsButton` | RectTransform, ScreenButton, Button, Image, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/CurrencyGroup` | RectTransform |
| `MainCanvas/Screens/HubScreen/EnterButton/Text (TMP)` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/EnterButton` | RectTransform, Button, Image, CanvasRenderer, LoadSceneButton |
| `MainCanvas/Screens/HubScreen/MapGroup/ArrowLeft` | RectTransform, Button, Image, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/MapGroup/ArrowRight` | RectTransform, Button, Image, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/MapGroup/MapName1` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/MapGroup/MapName2` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/MapGroup/MapName3` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/MapGroup` | RectTransform |
| `MainCanvas/Screens/HubScreen/MapInfoGroup/MapInfoGroup/InfomationMap` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/MapInfoGroup/MapInfoGroup/NameMap` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/MapInfoGroup/MapInfoGroup` | RectTransform, Image, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/MapInfoGroup` | RectTransform |
| `MainCanvas/Screens/HubScreen/ProfileGroup/AvatarMask/ImageAvatar` | RectTransform, Image, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/ProfileGroup/AvatarMask` | RectTransform, Mask, Image, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/ProfileGroup/LevelText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/ProfileGroup/NameText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/ProfileGroup/ProfileButton` | RectTransform, ScreenButton, Button, Image, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/ProfileGroup` | RectTransform |
| `MainCanvas/Screens/HubScreen/SideNavGroup/NavAchievement` | RectTransform, ScreenButton, Button, Image, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/SideNavGroup/NavInventory` | RectTransform, ScreenButton, Button, Image, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/SideNavGroup/NavPlayer` | RectTransform, ScreenButton, Button, Image, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/SideNavGroup/NavQuest` | RectTransform, ScreenButton, Button, Image, CanvasRenderer |
| `MainCanvas/Screens/HubScreen/SideNavGroup` | RectTransform |
| `MainCanvas/Screens/HubScreen` | RectTransform, CanvasRenderer, UIScreen, CanvasGroup |
| `MainCanvas/Screens` | RectTransform |
| `MainCanvas` | RectTransform, GraphicRaycaster, CanvasScaler, Canvas, UIScreenManager |
