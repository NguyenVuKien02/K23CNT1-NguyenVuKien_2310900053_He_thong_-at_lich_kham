using PhongKham.Business.DTOs.PhieuKham;
using PhongKham.Common.Enums;

namespace PhongKham.Web.ViewModels.BenhNhan;

public class PhieuKhamBenhNhanChiTietViewModel
{
    public int Id { get; set; }

    public string MaPhieuKham { get; set; } = string.Empty;

    public string MaHoSo { get; set; } = string.Empty;

    public string PatientCode { get; set; } = string.Empty;

    public string PatientName { get; set; } = string.Empty;

    public DateOnly? PatientDateOfBirth { get; set; }

    public GioiTinh? PatientGender { get; set; }

    public string? PatientPhone { get; set; }

    public int? LichHenId { get; set; }

    public string? MaLichHen { get; set; }

    public DateOnly? NgayHen { get; set; }

    public TimeOnly? GioBatDau { get; set; }

    public TimeOnly? GioKetThuc { get; set; }

    public int DoctorId { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string? DoctorDegree { get; set; }

    public string SpecialtyName { get; set; } = string.Empty;

    public DateTime NgayKham { get; set; }

    public string? TrieuChung { get; set; }

    public decimal? NhietDo { get; set; }

    public int? Mach { get; set; }

    public int? HuyetApTamThu { get; set; }

    public int? HuyetApTamTruong { get; set; }

    public decimal? CanNang { get; set; }

    public decimal? ChieuCao { get; set; }

    public string? ChanDoan { get; set; }

    public string? KetLuan { get; set; }

    public string? LoiDanBacSi { get; set; }

    public DateOnly? NgayTaiKham { get; set; }

    public TrangThaiPhieuKham TrangThai { get; set; }

    public DonThuocDto? DonThuoc { get; set; }

    public IReadOnlyList<ChiDinhDichVuItemDto> ChiDinhDichVus { get; set; } = Array.Empty<ChiDinhDichVuItemDto>();

    public HoaDonTomTatPhieuKhamDto? HoaDon { get; set; }

    public string DoctorDisplayName => string.IsNullOrWhiteSpace(DoctorDegree)
        ? DoctorName
        : $"{DoctorDegree} {DoctorName}";
}
