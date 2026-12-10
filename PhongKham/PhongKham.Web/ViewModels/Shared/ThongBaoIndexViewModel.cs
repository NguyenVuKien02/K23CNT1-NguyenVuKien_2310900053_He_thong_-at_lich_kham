using PhongKham.Common.Helpers;

namespace PhongKham.Web.ViewModels.Shared;

public class ThongBaoIndexViewModel
{
    public string AreaName { get; set; } = string.Empty;

    public bool ChiChuaDoc { get; set; }

    public int SoChuaDoc { get; set; }

    public int TongTatCa { get; set; }

    public bool HoTroMoLichHen => AreaName is "BenhNhan" or "LeTan";

    public PagedList<ThongBaoItemViewModel> DanhSach { get; set; } =
        PagedList<ThongBaoItemViewModel>.Empty();
}
