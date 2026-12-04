using PhongKham.Common.Enums;

namespace PhongKham.Business.DTOs.HoaDon;

public class ChiTietHoaDonItemDto
{
    public int Id { get; set; }

    public LoaiMucHoaDon LoaiMuc { get; set; }

    public string TenMuc { get; set; } = string.Empty;

    public int SoLuong { get; set; }

    public decimal DonGia { get; set; }

    public decimal ThanhTien { get; set; }
}
