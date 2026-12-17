# URP2DSceneTemplate

[← Mục lục](../README.md)

[Assets/Settings/Scenes/URP2DSceneTemplate.unity](../../Assets/Settings/Scenes/URP2DSceneTemplate.unity) · **Ngoài build**

Mẫu tạo scene URP 2D trong Settings. Dùng để kiểm tra thành phần mặc định của mẫu.

## Script của project gắn trực tiếp

Không thấy script nội bộ gắn trực tiếp. Xem các prefab và mã khởi tạo.

## Hierarchy lưu trong scene

Đường dẫn theo Transform. “Ẩn” là m_IsActive bằng 0 tại chính node. Bảng không trải các con kế thừa từ prefab hay UI tạo lúc chạy. Xem [prefab](../prefabs.md) và [vòng đời](../kien-truc.md).

| Đường dẫn | Component |
| --- | --- |
| `Global Light 2D` | Transform, Light2D |
| `Main Camera` | Transform, AudioListener, UniversalAdditionalCameraData, Camera |
