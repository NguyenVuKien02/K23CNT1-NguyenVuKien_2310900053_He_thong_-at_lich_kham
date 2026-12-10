using Microsoft.AspNetCore.Mvc.Rendering;
using PhongKham.Common.Helpers;

namespace PhongKham.Web.ViewModels.Admin;

public class DanhGiaAdminIndexViewModel
{
    public string? TuKhoa { get; set; }

    public int? DoctorId { get; set; }

    public int? SoSao { get; set; }

    public bool? HienThi { get; set; }

    public bool CoBoLoc =>
        !string.IsNullOrWhiteSpace(TuKhoa) ||
        DoctorId.HasValue ||
        SoSao.HasValue ||
        HienThi.HasValue;

    public int TongTatCa { get; set; }

    public int TongHienThi { get; set; }

    public int TongAn { get; set; }

    public IReadOnlyList<SelectListItem> BacSiOptions { get; set; } = Array.Empty<SelectListItem>();

    public PagedList<DanhGiaAdminItemViewModel> DanhSach { get; set; } =
        PagedList<DanhGiaAdminItemViewModel>.Empty();
}
