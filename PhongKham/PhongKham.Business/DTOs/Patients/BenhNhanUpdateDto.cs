using PhongKham.Common.Enums;

namespace PhongKham.Business.DTOs.Patients;

public class BenhNhanUpdateDto
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public DateOnly? DateOfBirth { get; set; }

    public GioiTinh? Gender { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? IdentityNumber { get; set; }

    public string? NguoiLienHe { get; set; }

    public string? SdtNguoiLienHe { get; set; }
}
