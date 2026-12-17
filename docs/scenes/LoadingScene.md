# LoadingScene

[← Mục lục](../README.md)

[Assets/Scenes/LoadingScene.unity](../../Assets/Scenes/LoadingScene.unity) · **Build 0**

Cổng vào game và màn tải dùng chung. Bắt đầu Play ở đây để tạo phiên, sau đó đi MainMenu hoặc đích đã lưu.

## Script của project gắn trực tiếp

| GameObject | Script | Giá trị cấp đầu trong scene |
| --- | --- | --- |
| `LoadingScene` | [LoadingScreen](../../Assets/Scripts/UI/LoadingScreen.cs) | `fill = LoadingScene/LoadingBar/Fill`<br>`loadingText = LoadingScene/LoadingText`<br>`tipText = LoadingScene/TipText`<br>`minDuration = 1.5`<br>`fillSpeed = 0.8`<br>`fallbackScene = MainMenu`<br>`apiBaseUrl = http://127.0.0.1:3000`<br>`requestTimeoutSeconds = 15`<br>`tips = xem YAML`<br>`authPanel = LoadingScene/AuthPanel`<br>`usernameInput = LoadingScene/AuthPanel/Username`<br>`emailInput = LoadingScene/AuthPanel/Email`<br>`displayNameInput = LoadingScene/AuthPanel/DisplayName`<br>`messageText = LoadingScene/AuthPanel/Message`<br>`titleText = LoadingScene/AuthPanel/Title`<br>`submitText = LoadingScene/AuthPanel/Submit/Label`<br>`petChoiceText = LoadingScene/AuthPanel/StarterPetText`<br>`submitButton = LoadingScene/AuthPanel/Submit`<br>`modeButton = LoadingScene/AuthPanel/SwitchMode`<br>`petChoiceButton = LoadingScene/AuthPanel/ChooseStarterPet` |


## Hierarchy lưu trong scene

Đường dẫn theo Transform. “Ẩn” là m_IsActive bằng 0 tại chính node. Bảng không trải các con kế thừa từ prefab hay UI tạo lúc chạy. Xem [prefab](../prefabs.md) và [vòng đời](../kien-truc.md).

| Đường dẫn | Component |
| --- | --- |
| `EventSystem` | Transform, InputSystemUIInputModule, EventSystem |
| `LoadingScene/AuthPanel/ChooseStarterPet/Label` | RectTransform, Shadow, TextMeshProUGUI, CanvasRenderer |
| `LoadingScene/AuthPanel/ChooseStarterPet` | RectTransform, Button, Image, CanvasRenderer |
| `LoadingScene/AuthPanel/DisplayName/Text Area/Placeholder` | RectTransform, LayoutElement, TextMeshProUGUI, CanvasRenderer |
| `LoadingScene/AuthPanel/DisplayName/Text Area/Text` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `LoadingScene/AuthPanel/DisplayName/Text Area` | RectTransform, RectMask2D |
| `LoadingScene/AuthPanel/DisplayName` | RectTransform, Image, CanvasRenderer, TMP_InputField |
| `LoadingScene/AuthPanel/Email/Text Area/Placeholder` | RectTransform, LayoutElement, TextMeshProUGUI, CanvasRenderer |
| `LoadingScene/AuthPanel/Email/Text Area/Text` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `LoadingScene/AuthPanel/Email/Text Area` | RectTransform, RectMask2D |
| `LoadingScene/AuthPanel/Email` | RectTransform, Image, CanvasRenderer, TMP_InputField |
| `LoadingScene/AuthPanel/Message` | RectTransform, Shadow, CanvasRenderer, TextMeshProUGUI |
| `LoadingScene/AuthPanel/Password/Text Area/Placeholder` | RectTransform, LayoutElement, TextMeshProUGUI, CanvasRenderer |
| `LoadingScene/AuthPanel/Password/Text Area/Text` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `LoadingScene/AuthPanel/Password/Text Area` | RectTransform, RectMask2D |
| `LoadingScene/AuthPanel/Password` | RectTransform, Image, CanvasRenderer, TMP_InputField |
| `LoadingScene/AuthPanel/StarterPetText` | RectTransform, Shadow, CanvasRenderer, TextMeshProUGUI |
| `LoadingScene/AuthPanel/Submit/Label` | RectTransform, Shadow, CanvasRenderer, TextMeshProUGUI |
| `LoadingScene/AuthPanel/Submit` | RectTransform, Image, CanvasRenderer, Button |
| `LoadingScene/AuthPanel/Subtitle` | RectTransform, Shadow, TextMeshProUGUI, CanvasRenderer |
| `LoadingScene/AuthPanel/SwitchMode/Label` | RectTransform, Shadow, TextMeshProUGUI, CanvasRenderer |
| `LoadingScene/AuthPanel/SwitchMode` | RectTransform, Image, CanvasRenderer, Button |
| `LoadingScene/AuthPanel/Title` | RectTransform, Shadow, CanvasRenderer, TextMeshProUGUI |
| `LoadingScene/AuthPanel/Username/Text Area/Placeholder` | RectTransform, LayoutElement, TextMeshProUGUI, CanvasRenderer |
| `LoadingScene/AuthPanel/Username/Text Area/Text` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `LoadingScene/AuthPanel/Username/Text Area` | RectTransform, RectMask2D |
| `LoadingScene/AuthPanel/Username` | RectTransform, Image, CanvasRenderer, TMP_InputField |
| `LoadingScene/AuthPanel` · ẩn | RectTransform, Outline, Shadow, Image, CanvasRenderer |
| `LoadingScene/GameTitle` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `LoadingScene/LoadingBar/Fill` | RectTransform, Image, CanvasRenderer |
| `LoadingScene/LoadingBar` | RectTransform, Image, CanvasRenderer |
| `LoadingScene/LoadingBG` | RectTransform, Image, CanvasRenderer |
| `LoadingScene/LoadingText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `LoadingScene/TipText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `LoadingScene` | RectTransform, GraphicRaycaster, CanvasScaler, Canvas, LoadingScreen |
| `Main Camera` | Transform, AudioListener, Camera, UniversalAdditionalCameraData |
