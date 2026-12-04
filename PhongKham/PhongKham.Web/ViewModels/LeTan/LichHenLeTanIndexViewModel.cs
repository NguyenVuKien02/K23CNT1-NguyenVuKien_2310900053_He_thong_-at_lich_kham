using Microsoft.AspNetCore.Mvc.Rendering;
using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;

namespace PhongKham.Web.ViewModels.LeTan;

public class LichHenLeTanIndexViewModel
{
    public DateOnly? NgayHen { get; set; }

    public int? DoctorId { get; set; }

    public TrangThaiLichHen? TrangThai { get; set; }

    public string? TuKhoa { get; set; }

    public DateOnly NgayHomNay { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public IReadOnlyList<SelectListItem> BacSiOptions { get; set; } = Array.Empty<SelectListItem>();

    public PagedList<LichHenLeTanItemViewModel> DanhSach { get; set; } = PagedList<LichHenLeTanItemViewModel>.Empty();

    public IReadOnlyDictionary<TrangThaiLichHen, int> DemTheoTrangThai { get; set; } =
        new Dictionary<TrangThaiLichHen, int>();

    public int TongTatCa { get; set; }

    public bool CoBoLoc =>
        NgayHen.HasValue ||
        DoctorId.HasValue ||
        TrangThai.HasValue ||
        !string.IsNullOrWhiteSpace(TuKhoa);
}
