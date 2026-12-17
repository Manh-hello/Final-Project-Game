# CrystalMine

[← Mục lục](../README.md)

[Assets/Scenes/CrystalMine.unity](../../Assets/Scenes/CrystalMine.unity) · **Build 13**

Điểm vào hang tài nguyên. Sau khi chuyển sang GamePlayMap1, Vaults dựng rương và quái canh theo phản hồi /api/zones/join.

## Script của project gắn trực tiếp

| GameObject | Script | Giá trị cấp đầu trong scene |
| --- | --- | --- |
| `CrystalMine` | [CrystalField](../../Assets/Scripts/Gameplay/CrystalField.cs) | — |


## Hierarchy lưu trong scene

Đường dẫn theo Transform. “Ẩn” là m_IsActive bằng 0 tại chính node. Bảng không trải các con kế thừa từ prefab hay UI tạo lúc chạy. Xem [prefab](../prefabs.md) và [vòng đời](../kien-truc.md).

| Đường dẫn | Component |
| --- | --- |
| `CrystalMine` | Transform, CrystalField |
