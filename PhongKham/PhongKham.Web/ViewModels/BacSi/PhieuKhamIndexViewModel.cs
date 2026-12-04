using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;

namespace PhongKham.Web.ViewModels.BacSi;

public class PhieuKhamIndexViewModel
{
    public TrangThaiPhieuKham? TrangThai { get; set; }

    public DateOnly? TuNgay { get; set; }

    public DateOnly? DenNgay { get; set; }

    public string? TuKhoa { get; set; }

    public PagedList<PhieuKhamItemViewModel> DanhSach { get; set; } =
        PagedList<PhieuKhamItemViewModel>.Empty();

    public bool CoBoLoc =>
        TrangThai.HasValue ||
        TuNgay.HasValue ||
        DenNgay.HasValue ||
        !string.IsNullOrWhiteSpace(TuKhoa);
}
