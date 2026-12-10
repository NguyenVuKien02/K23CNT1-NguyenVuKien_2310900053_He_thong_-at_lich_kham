using PhongKham.Common.Enums;

namespace PhongKham.Web.ViewModels.BenhNhan;

public class PhieuKhamBenhNhanItemViewModel
{
    public int Id { get; set; }

    public string MaPhieuKham { get; set; } = string.Empty;

    public DateTime NgayKham { get; set; }

    public int DoctorId { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string? DoctorDegree { get; set; }

    public string SpecialtyName { get; set; } = string.Empty;

    public string? TrieuChung { get; set; }

    public string? ChanDoan { get; set; }

    public DateOnly? NgayTaiKham { get; set; }

    public TrangThaiPhieuKham TrangThai { get; set; }

    public int? LichHenId { get; set; }

    public string? MaLichHen { get; set; }

    public int SoLoaiThuoc { get; set; }

    public int SoDichVu { get; set; }

    public int SoDichVuDaCoKetQua { get; set; }

    public int? HoaDonId { get; set; }

    public string? MaHoaDon { get; set; }

    public TrangThaiHoaDon? TrangThaiHoaDon { get; set; }

    public string DoctorDisplayName => string.IsNullOrWhiteSpace(DoctorDegree)
        ? DoctorName
        : $"{DoctorDegree} {DoctorName}";
}
