# GamePlayMap1_BeforeForest

[← Mục lục](../README.md)

[Assets/Scenes/Backups/GamePlayMap1_BeforeForest.unity](../../Assets/Scenes/Backups/GamePlayMap1_BeforeForest.unity) · **Ngoài build**

Bản sao trước khi tích hợp rừng. Chỉ dùng để đối chiếu với map 1 hiện tại.

## Script của project gắn trực tiếp

Không thấy script nội bộ gắn trực tiếp. Xem các prefab và mã khởi tạo.

## Hierarchy lưu trong scene

Đường dẫn theo Transform. “Ẩn” là m_IsActive bằng 0 tại chính node. Bảng không trải các con kế thừa từ prefab hay UI tạo lúc chạy. Xem [prefab](../prefabs.md) và [vòng đời](../kien-truc.md).

| Đường dẫn | Component |
| --- | --- |
| `Environment/Background/map1_0` · ẩn | Transform, SpriteRenderer |
| `Environment/Background` | Transform |
| `Environment/Decorations/Rock_01` | Transform, SpriteRenderer |
| `Environment/Decorations/Tree_01` | Transform, SpriteRenderer |
| `Environment/Decorations` | Transform |
| `Environment/Ground/Ground_Long_01` | Transform, SpriteRenderer |
| `Environment/Ground` | Transform |
| `Environment` | Transform |
| `Main Camera` | Transform, AudioListener, Camera, UniversalAdditionalCameraData |
