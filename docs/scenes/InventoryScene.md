# InventoryScene

[← Mục lục](../README.md)

[Assets/Scenes/InventoryScene.unity](../../Assets/Scenes/InventoryScene.unity) · **Build 6**

Mở ở tab tất cả. Lọc category, dùng tinh thể hoặc đổi trang bị. Đọc RenderInventory và SelectItem.

## Script của project gắn trực tiếp

| GameObject | Script | Giá trị cấp đầu trong scene |
| --- | --- | --- |
| `InventoryScene/Screens/TopBar/SettingsButton` | [ScreenButton](../../Assets/Scripts/UI/ScreenButton.cs) | `target = 8` |
| `InventoryScene/Screens/TopBar/BackButton` | [ScreenButton](../../Assets/Scripts/UI/ScreenButton.cs) | `target = 0` |


## Hierarchy lưu trong scene

Đường dẫn theo Transform. “Ẩn” là m_IsActive bằng 0 tại chính node. Bảng không trải các con kế thừa từ prefab hay UI tạo lúc chạy. Xem [prefab](../prefabs.md) và [vòng đời](../kien-truc.md).

| Đường dẫn | Component |
| --- | --- |
| `EventSystem` | Transform, InputSystemUIInputModule, EventSystem |
| `InventoryScene/InventoryBG` | RectTransform, Image, CanvasRenderer |
| `InventoryScene/Screens/CategoryGroup/CatAll/Text (TMP)` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `InventoryScene/Screens/CategoryGroup/CatAll` | RectTransform, Button, Image, CanvasRenderer |
| `InventoryScene/Screens/CategoryGroup/CatConsume/Text (TMP)` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `InventoryScene/Screens/CategoryGroup/CatConsume` | RectTransform, Button, Image, CanvasRenderer |
| `InventoryScene/Screens/CategoryGroup/CatEquip/Text (TMP)` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `InventoryScene/Screens/CategoryGroup/CatEquip` | RectTransform, Button, Image, CanvasRenderer |
| `InventoryScene/Screens/CategoryGroup/CatMaterial/Text (TMP)` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `InventoryScene/Screens/CategoryGroup/CatMaterial` | RectTransform, Button, Image, CanvasRenderer |
| `InventoryScene/Screens/CategoryGroup/CatStone/Text (TMP)` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `InventoryScene/Screens/CategoryGroup/CatStone` | RectTransform, Button, Image, CanvasRenderer |
| `InventoryScene/Screens/CategoryGroup` | RectTransform |
| `InventoryScene/Screens/TopBar/'CoinText '` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `InventoryScene/Screens/TopBar/BackButton` | RectTransform, Button, Image, CanvasRenderer, ScreenButton |
| `InventoryScene/Screens/TopBar/GemText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `InventoryScene/Screens/TopBar/SettingsButton` | RectTransform, Button, Image, CanvasRenderer, ScreenButton |
| `InventoryScene/Screens/TopBar/TitleText` | RectTransform, TextMeshProUGUI, CanvasRenderer |
| `InventoryScene/Screens/TopBar` | RectTransform |
| `InventoryScene/Screens` | RectTransform |
| `InventoryScene` | RectTransform, GraphicRaycaster, CanvasScaler, Canvas |
| `Main Camera` | Transform, AudioListener, Camera |
