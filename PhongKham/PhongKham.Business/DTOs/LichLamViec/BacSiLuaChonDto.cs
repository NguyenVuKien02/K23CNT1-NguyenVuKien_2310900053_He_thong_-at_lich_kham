namespace PhongKham.Business.DTOs.LichLamViec;

public class BacSiLuaChonDto
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string SpecialtyName { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
