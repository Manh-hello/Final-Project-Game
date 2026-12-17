# SampleScene

[← Mục lục](../README.md)

[Assets/Scenes/SampleScene.unity](../../Assets/Scenes/SampleScene.unity) · **Ngoài build**

Scene mẫu Unity. Xem hierarchy để so sánh với các scene đã cấu hình.

## Script của project gắn trực tiếp

Không thấy script nội bộ gắn trực tiếp. Xem các prefab và mã khởi tạo.

## Hierarchy lưu trong scene

Đường dẫn theo Transform. “Ẩn” là m_IsActive bằng 0 tại chính node. Bảng không trải các con kế thừa từ prefab hay UI tạo lúc chạy. Xem [prefab](../prefabs.md) và [vòng đời](../kien-truc.md).

| Đường dẫn | Component |
| --- | --- |
| `CarnivorousPlant` | Transform, SpriteRenderer, Animator |
| `Dragon` | Transform, SpriteRenderer, Animator |
| `Global Light 2D` | Transform, Light2D |
| `Main Camera` | Transform, AudioListener, UniversalAdditionalCameraData, Camera |
| `Slime` | Transform, SpriteRenderer, Animator |
| `Wolf` | Transform, SpriteRenderer, Animator |
