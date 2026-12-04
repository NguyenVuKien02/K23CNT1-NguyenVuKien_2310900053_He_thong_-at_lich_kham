using PhongKham.Common.Enums;
using PhongKham.Web.ViewModels.BenhNhan;

namespace PhongKham.Web.ViewModels.LeTan;

public class LichHenLeTanChiTietViewModel
{
    public int Id { get; set; }

    public string MaLichHen { get; set; } = string.Empty;

    public int PatientId { get; set; }

    public string PatientCode { get; set; } = string.Empty;

    public string PatientName { get; set; } = string.Empty;

    public DateOnly? PatientDateOfBirth { get; set; }

    public GioiTinh? PatientGender { get; set; }

    public string? PatientPhone { get; set; }

    public string? PatientEmail { get; set; }

    public string? PatientAddress { get; set; }

    public string? PatientIdentityNumber { get; set; }

    public string? MaHoSo { get; set; }

    public bool PatientHasAccount { get; set; }

    public int DoctorId { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string? DoctorDegree { get; set; }

    public string SpecialtyName { get; set; } = string.Empty;

    public decimal ConsultationFee { get; set; }

    public string TenCa { get; set; } = string.Empty;

    public DateOnly NgayHen { get; set; }

    public TimeOnly GioBatDau { get; set; }

    public TimeOnly GioKetThuc { get; set; }

    public string? LyDoKham { get; set; }

    public string? LyDoHuy { get; set; }

    public HinhThucDat HinhThucDat { get; set; }

    public TrangThaiLichHen TrangThai { get; set; }

    public int? SoThuTu { get; set; }

    public DateTime NgayTao { get; set; }

    public bool CoTheXacNhan { get; set; }

    public bool CoTheTuChoi { get; set; }

    public bool CoTheCheckIn { get; set; }

    public bool CoTheDanhDauVangMat { get; set; }

    public IReadOnlyList<LichSuLichHenViewModel> LichSu { get; set; } = Array.Empty<LichSuLichHenViewModel>();

    public string DoctorDisplayName =>
        string.IsNullOrWhiteSpace(DoctorDegree) ? DoctorName : $"{DoctorDegree} {DoctorName}";
}
