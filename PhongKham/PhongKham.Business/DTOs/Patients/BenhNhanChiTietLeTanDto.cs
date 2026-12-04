using PhongKham.Common.Enums;

namespace PhongKham.Business.DTOs.Patients;

public class BenhNhanChiTietLeTanDto
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public string PatientCode { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public DateOnly? DateOfBirth { get; set; }

    public GioiTinh? Gender { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? IdentityNumber { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? MaHoSo { get; set; }

    public string? NhomMau { get; set; }

    public string? DiUng { get; set; }

    public string? TienSuBenh { get; set; }

    public string? BenhManTinh { get; set; }

    public string? NguoiLienHe { get; set; }

    public string? SdtNguoiLienHe { get; set; }

    public int SoLichHen { get; set; }
}
