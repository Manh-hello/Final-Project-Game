# CrystalArena

[← Mục lục](../README.md)

[Assets/Scenes/CrystalArena.unity](../../Assets/Scenes/CrystalArena.unity) · **Build 14**

Điểm vào PvP. CrystalField chuyển sang GamePlayMap1, sau đó BattleZones.Duel đồng bộ phòng. Sân và đối thủ được dựng lúc chạy.

## Script của project gắn trực tiếp

| GameObject | Script | Giá trị cấp đầu trong scene |
| --- | --- | --- |
| `CrystalArena` | [CrystalField](../../Assets/Scripts/Gameplay/CrystalField.cs) | — |


## Hierarchy lưu trong scene

Đường dẫn theo Transform. “Ẩn” là m_IsActive bằng 0 tại chính node. Bảng không trải các con kế thừa từ prefab hay UI tạo lúc chạy. Xem [prefab](../prefabs.md) và [vòng đời](../kien-truc.md).

| Đường dẫn | Component |
| --- | --- |
| `CrystalArena` | Transform, CrystalField |
