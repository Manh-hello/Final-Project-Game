# LoadingMap2Scene

[← Mục lục](../README.md)

[Assets/Scenes/LoadingMap2Scene.unity](../../Assets/Scenes/LoadingMap2Scene.unity) · **Build 8**

Màn tải trung gian cho GamePlayMap2. Kiểm tra đích từ SceneLoader và fallbackScene trên LoadingScreen.

## Script của project gắn trực tiếp

| GameObject | Script | Giá trị cấp đầu trong scene |
| --- | --- | --- |
| `LoadingMap2Scene` | [LoadingScreen](../../Assets/Scripts/UI/LoadingScreen.cs) | `fill = LoadingMap2Scene/LoadingBar/Fill`<br>`loadingText = LoadingMap2Scene/LoadingText`<br>`tipText = LoadingMap2Scene/TipText`<br>`minDuration = 1.5`<br>`fillSpeed = 0.8`<br>`fallbackScene = MainMenu`<br>`apiBaseUrl = http://127.0.0.1:3000`<br>`requestTimeoutSeconds = 15`<br>`tips = xem YAML`<br>`authPanel = chưa gán`<br>`usernameInput = chưa gán`<br>`emailInput = chưa gán`<br>`displayNameInput = chưa gán`<br>`messageText = chưa gán`<br>`titleText = chưa gán`<br>`submitText = chưa gán`<br>`petChoiceText = chưa gán`<br>`submitButton = chưa gán`<br>`modeButton = chưa gán`<br>`petChoiceButton = chưa gán` |


## Hierarchy lưu trong scene

Đường dẫn theo Transform. “Ẩn” là m_IsActive bằng 0 tại chính node. Bảng không trải các con kế thừa từ prefab hay UI tạo lúc chạy. Xem [prefab](../prefabs.md) và [vòng đời](../kien-truc.md).

| Đường dẫn | Component |
| --- | --- |
| `EventSystem` | Transform, InputSystemUIInputModule, EventSystem |
| `LoadingMap2Scene/GameTitle` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `LoadingMap2Scene/LoadingBar/Fill` | RectTransform, Image, CanvasRenderer |
| `LoadingMap2Scene/LoadingBar` | RectTransform, Image, CanvasRenderer |
| `LoadingMap2Scene/LoadingBG` | RectTransform, Image, CanvasRenderer |
| `LoadingMap2Scene/LoadingText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `LoadingMap2Scene/TipText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `LoadingMap2Scene` | RectTransform, GraphicRaycaster, CanvasScaler, Canvas, LoadingScreen |
| `Main Camera` | Transform, AudioListener, Camera, UniversalAdditionalCameraData |
