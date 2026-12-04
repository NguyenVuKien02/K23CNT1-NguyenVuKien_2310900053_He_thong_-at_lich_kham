using PhongKham.Common.Enums;

namespace PhongKham.Web.ViewModels.LeTan;

public class ChiTietHoaDonItemViewModel
{
    public int Id { get; set; }

    public LoaiMucHoaDon LoaiMuc { get; set; }

    public string TenMuc { get; set; } = string.Empty;

    public int SoLuong { get; set; }

    public decimal DonGia { get; set; }

    public decimal ThanhTien { get; set; }
}
