using PhongKham.Common.Enums;

namespace PhongKham.Web.ViewModels.BenhNhan;

public class LichHenChiTietViewModel
{
    public int Id { get; set; }

    public string MaLichHen { get; set; } = string.Empty;

    public string PatientCode { get; set; } = string.Empty;

    public string PatientName { get; set; } = string.Empty;

    public string? PatientPhone { get; set; }

    public int DoctorId { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string? DoctorDegree { get; set; }

    public string? DoctorAvatarUrl { get; set; }

    public int SpecialtyId { get; set; }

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

    public bool CoPhieuKham { get; set; }

    public int? PhieuKhamId { get; set; }

    public bool CoDanhGia { get; set; }

    public int? DanhGiaSoSao { get; set; }

    public string? DanhGiaNhanXet { get; set; }

    public DateTime? DanhGiaNgayDanhGia { get; set; }

    public bool DanhGiaHienThi { get; set; }

    public bool CoTheHuy { get; set; }

    public bool CoTheDoiLich { get; set; }

    public string? LyDoKhongTheHuy { get; set; }

    public IReadOnlyList<LichSuLichHenViewModel> LichSu { get; set; } = Array.Empty<LichSuLichHenViewModel>();

    public string DoctorDisplayName => string.IsNullOrWhiteSpace(DoctorDegree)
        ? DoctorName
        : $"{DoctorDegree} {DoctorName}";
}
