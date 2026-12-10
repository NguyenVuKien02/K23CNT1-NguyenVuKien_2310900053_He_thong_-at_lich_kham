using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;

namespace PhongKham.Web.ViewModels.BenhNhan;

public class HoaDonBenhNhanIndexViewModel
{
    public TrangThaiHoaDon? TrangThai { get; set; }

    public DateOnly? TuNgay { get; set; }

    public DateOnly? DenNgay { get; set; }

    public string? TuKhoa { get; set; }

    public bool CoBoLoc =>
        TrangThai.HasValue ||
        TuNgay.HasValue ||
        DenNgay.HasValue ||
        !string.IsNullOrWhiteSpace(TuKhoa);

    public PagedList<HoaDonBenhNhanItemViewModel> DanhSach { get; set; } =
        PagedList<HoaDonBenhNhanItemViewModel>.Empty();

    public IReadOnlyDictionary<TrangThaiHoaDon, int> DemTheoTrangThai { get; set; } =
        new Dictionary<TrangThaiHoaDon, int>();

    public int TongTatCa { get; set; }
}
