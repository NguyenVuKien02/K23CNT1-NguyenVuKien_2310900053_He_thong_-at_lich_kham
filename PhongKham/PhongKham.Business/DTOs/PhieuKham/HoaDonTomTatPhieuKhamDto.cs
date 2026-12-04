using PhongKham.Common.Enums;

namespace PhongKham.Business.DTOs.PhieuKham;

public class HoaDonTomTatPhieuKhamDto
{
    public int Id { get; set; }

    public string MaHoaDon { get; set; } = string.Empty;

    public decimal TongTien { get; set; }

    public decimal GiamGia { get; set; }

    public decimal ThanhTien { get; set; }

    public TrangThaiHoaDon TrangThai { get; set; }

    public DateTime NgayLap { get; set; }
}
