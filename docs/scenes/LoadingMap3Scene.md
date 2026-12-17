# LoadingMap3Scene

[← Mục lục](../README.md)

[Assets/Scenes/LoadingMap3Scene.unity](../../Assets/Scenes/LoadingMap3Scene.unity) · **Build 9**

Màn tải trung gian cho GamePlayMap3. Kiểm tra đích từ SceneLoader và fallbackScene trên LoadingScreen.

## Script của project gắn trực tiếp

| GameObject | Script | Giá trị cấp đầu trong scene |
| --- | --- | --- |
| `LoadingMap3Scene` | [LoadingScreen](../../Assets/Scripts/UI/LoadingScreen.cs) | `fill = LoadingMap3Scene/LoadingBar/Fill`<br>`loadingText = LoadingMap3Scene/LoadingText`<br>`tipText = LoadingMap3Scene/TipText`<br>`minDuration = 1.5`<br>`fillSpeed = 0.8`<br>`fallbackScene = MainMenu`<br>`apiBaseUrl = http://127.0.0.1:3000`<br>`requestTimeoutSeconds = 15`<br>`tips = xem YAML`<br>`authPanel = chưa gán`<br>`usernameInput = chưa gán`<br>`emailInput = chưa gán`<br>`displayNameInput = chưa gán`<br>`messageText = chưa gán`<br>`titleText = chưa gán`<br>`submitText = chưa gán`<br>`petChoiceText = chưa gán`<br>`submitButton = chưa gán`<br>`modeButton = chưa gán`<br>`petChoiceButton = chưa gán` |


## Hierarchy lưu trong scene

Đường dẫn theo Transform. “Ẩn” là m_IsActive bằng 0 tại chính node. Bảng không trải các con kế thừa từ prefab hay UI tạo lúc chạy. Xem [prefab](../prefabs.md) và [vòng đời](../kien-truc.md).

| Đường dẫn | Component |
| --- | --- |
| `EventSystem` | Transform, InputSystemUIInputModule, EventSystem |
| `LoadingMap3Scene/GameTitle` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `LoadingMap3Scene/LoadingBar/Fill` | RectTransform, Image, CanvasRenderer |
| `LoadingMap3Scene/LoadingBar` | RectTransform, Image, CanvasRenderer |
| `LoadingMap3Scene/LoadingBG` | RectTransform, Image, CanvasRenderer |
| `LoadingMap3Scene/LoadingText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `LoadingMap3Scene/TipText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `LoadingMap3Scene` | RectTransform, GraphicRaycaster, CanvasScaler, Canvas, LoadingScreen |
| `Main Camera` | Transform, AudioListener, Camera, UniversalAdditionalCameraData |
