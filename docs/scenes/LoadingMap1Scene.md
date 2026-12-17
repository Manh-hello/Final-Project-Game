# LoadingMap1Scene

[← Mục lục](../README.md)

[Assets/Scenes/LoadingMap1Scene.unity](../../Assets/Scenes/LoadingMap1Scene.unity) · **Build 7**

Màn tải trung gian cho GamePlayMap1. Kiểm tra đích từ SceneLoader và fallbackScene trên LoadingScreen.

## Script của project gắn trực tiếp

| GameObject | Script | Giá trị cấp đầu trong scene |
| --- | --- | --- |
| `LoadingMap1Scene` | [LoadingScreen](../../Assets/Scripts/UI/LoadingScreen.cs) | `fill = LoadingMap1Scene/LoadingBar/Fill`<br>`loadingText = LoadingMap1Scene/LoadingText`<br>`tipText = LoadingMap1Scene/TipText`<br>`minDuration = 1.5`<br>`fillSpeed = 0.8`<br>`fallbackScene = MainMenu`<br>`tips = xem YAML` |


## Hierarchy lưu trong scene

Đường dẫn theo Transform. “Ẩn” là m_IsActive bằng 0 tại chính node. Bảng không trải các con kế thừa từ prefab hay UI tạo lúc chạy. Xem [prefab](../prefabs.md) và [vòng đời](../kien-truc.md).

| Đường dẫn | Component |
| --- | --- |
| `EventSystem` | Transform, InputSystemUIInputModule, EventSystem |
| `LoadingMap1Scene/GameTitle` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `LoadingMap1Scene/LoadingBar/Fill` | RectTransform, Image, CanvasRenderer |
| `LoadingMap1Scene/LoadingBar` | RectTransform, Image, CanvasRenderer |
| `LoadingMap1Scene/LoadingBG` | RectTransform, Image, CanvasRenderer |
| `LoadingMap1Scene/LoadingText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `LoadingMap1Scene/TipText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `LoadingMap1Scene` | RectTransform, GraphicRaycaster, CanvasScaler, Canvas, LoadingScreen |
| `Main Camera` | Transform, AudioListener, Camera, UniversalAdditionalCameraData |
