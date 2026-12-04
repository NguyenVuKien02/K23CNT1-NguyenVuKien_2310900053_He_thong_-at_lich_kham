using PhongKham.Common.Enums;

namespace PhongKham.Web.ViewModels.LeTan;

public class HoaDonLeTanItemViewModel
{
    public int Id { get; set; }

    public string MaHoaDon { get; set; } = string.Empty;

    public int PhieuKhamId { get; set; }

    public string MaPhieuKham { get; set; } = string.Empty;

    public int PatientId { get; set; }

    public string PatientCode { get; set; } = string.Empty;

    public string PatientName { get; set; } = string.Empty;

    public string? PatientPhone { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string SpecialtyName { get; set; } = string.Empty;

    public decimal TongTien { get; set; }

    public decimal GiamGia { get; set; }

    public decimal ThanhTien { get; set; }

    public TrangThaiHoaDon TrangThai { get; set; }

    public PhuongThucThanhToan? PhuongThucThanhToan { get; set; }

    public DateTime NgayLap { get; set; }

    public DateTime? NgayThanhToan { get; set; }

    public string? NguoiLapName { get; set; }

    public int SoMuc { get; set; }

    public bool CoTheThanhToan => TrangThai == TrangThaiHoaDon.ChuaThanhToan;

    public bool CoTheHuy => TrangThai == TrangThaiHoaDon.ChuaThanhToan;
}
