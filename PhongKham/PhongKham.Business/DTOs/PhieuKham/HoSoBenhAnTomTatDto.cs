using PhongKham.Common.Enums;

namespace PhongKham.Business.DTOs.PhieuKham;

public class HoSoBenhAnTomTatDto
{
    public int HoSoBenhAnId { get; set; }

    public string MaHoSo { get; set; } = string.Empty;

    public int PatientId { get; set; }

    public string PatientCode { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public DateOnly? DateOfBirth { get; set; }

    public GioiTinh? Gender { get; set; }

    public string? Phone { get; set; }

    public string? IdentityNumber { get; set; }

    public string? Address { get; set; }

    public string? NhomMau { get; set; }

    public string? DiUng { get; set; }

    public string? TienSuBenh { get; set; }

    public string? BenhManTinh { get; set; }

    public string? TienSuGiaDinh { get; set; }

    public string? NguoiLienHe { get; set; }

    public string? SdtNguoiLienHe { get; set; }
}
