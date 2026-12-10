using PhongKham.Common.Enums;

namespace PhongKham.Web.ViewModels.BenhNhan;

public class HoaDonBenhNhanChiTietViewModel
{
    public int Id { get; set; }

    public string MaHoaDon { get; set; } = string.Empty;

    public int PhieuKhamId { get; set; }

    public string MaPhieuKham { get; set; } = string.Empty;

    public DateTime NgayKham { get; set; }

    public string? ChanDoan { get; set; }

    public int? LichHenId { get; set; }

    public string? MaLichHen { get; set; }

    public string PatientCode { get; set; } = string.Empty;

    public string PatientName { get; set; } = string.Empty;

    public DateOnly? PatientDateOfBirth { get; set; }

    public GioiTinh? PatientGender { get; set; }

    public string? PatientPhone { get; set; }

    public string? PatientAddress { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string? DoctorDegree { get; set; }

    public string SpecialtyName { get; set; } = string.Empty;

    public string? NguoiLapName { get; set; }

    public decimal TongTien { get; set; }

    public decimal GiamGia { get; set; }

    public decimal ThanhTien { get; set; }

    public PhuongThucThanhToan? PhuongThucThanhToan { get; set; }

    public TrangThaiHoaDon TrangThai { get; set; }

    public DateTime NgayLap { get; set; }

    public DateTime? NgayThanhToan { get; set; }

    public IReadOnlyList<HoaDonBenhNhanChiTietItemViewModel> ChiTiet { get; set; } =
        Array.Empty<HoaDonBenhNhanChiTietItemViewModel>();

    public string DoctorDisplayName => string.IsNullOrWhiteSpace(DoctorDegree)
        ? DoctorName
        : $"{DoctorDegree} {DoctorName}";
}
