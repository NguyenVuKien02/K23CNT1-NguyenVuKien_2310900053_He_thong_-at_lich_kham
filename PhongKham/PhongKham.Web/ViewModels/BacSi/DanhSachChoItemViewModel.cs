using PhongKham.Common.Enums;

namespace PhongKham.Web.ViewModels.BacSi;

public class DanhSachChoItemViewModel
{
    public int LichHenId { get; set; }

    public string MaLichHen { get; set; } = string.Empty;

    public int? SoThuTu { get; set; }

    public DateOnly NgayHen { get; set; }

    public TimeOnly GioBatDau { get; set; }

    public TimeOnly GioKetThuc { get; set; }

    public string TenCa { get; set; } = string.Empty;

    public int PatientId { get; set; }

    public string PatientCode { get; set; } = string.Empty;

    public string PatientName { get; set; } = string.Empty;

    public GioiTinh? PatientGender { get; set; }

    public DateOnly? PatientDateOfBirth { get; set; }

    public string? PatientPhone { get; set; }

    public string? LyDoKham { get; set; }

    public TrangThaiLichHen TrangThai { get; set; }

    public int? PhieuKhamId { get; set; }

    public string? MaPhieuKham { get; set; }
}
