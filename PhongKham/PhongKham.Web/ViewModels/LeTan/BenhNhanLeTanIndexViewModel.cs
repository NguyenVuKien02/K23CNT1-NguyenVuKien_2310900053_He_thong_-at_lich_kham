using PhongKham.Common.Helpers;

namespace PhongKham.Web.ViewModels.LeTan;

public class BenhNhanLeTanIndexViewModel
{
    public string? TuKhoa { get; set; }

    public PagedList<BenhNhanLeTanItemViewModel> DanhSach { get; set; } = PagedList<BenhNhanLeTanItemViewModel>.Empty();

    public bool CoBoLoc => !string.IsNullOrWhiteSpace(TuKhoa);
}
