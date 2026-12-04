using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;

namespace PhongKham.Web.ViewModels.BenhNhan;

public class LichHenIndexViewModel
{
    public TrangThaiLichHen? TrangThaiDangLoc { get; set; }

    public PagedList<LichHenItemViewModel> DanhSach { get; set; } = PagedList<LichHenItemViewModel>.Empty();

    public IReadOnlyDictionary<TrangThaiLichHen, int> DemTheoTrangThai { get; set; } =
        new Dictionary<TrangThaiLichHen, int>();

    public int TongTatCa { get; set; }
}
