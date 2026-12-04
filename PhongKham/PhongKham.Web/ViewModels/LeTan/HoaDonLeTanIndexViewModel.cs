using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;

namespace PhongKham.Web.ViewModels.LeTan;

public class HoaDonLeTanIndexViewModel
{
    public TrangThaiHoaDon? TrangThai { get; set; }

    public bool HienThiTatCa { get; set; }

    public DateOnly? TuNgay { get; set; }

    public DateOnly? DenNgay { get; set; }

    public string? TuKhoa { get; set; }

    public PagedList<HoaDonLeTanItemViewModel> DanhSach { get; set; } =
        PagedList<HoaDonLeTanItemViewModel>.Empty();

    public IReadOnlyDictionary<TrangThaiHoaDon, int> DemTheoTrangThai { get; set; } =
        new Dictionary<TrangThaiHoaDon, int>();

    public int TongTatCa { get; set; }

    public bool CoBoLoc =>
        HienThiTatCa ||
        (TrangThai.HasValue && TrangThai.Value != TrangThaiHoaDon.ChuaThanhToan) ||
        TuNgay.HasValue ||
        DenNgay.HasValue ||
        !string.IsNullOrWhiteSpace(TuKhoa);
}
