using Microsoft.AspNetCore.Mvc.Rendering;

namespace PhongKham.Web.ViewModels.Admin;

public class LichLamViecAdminIndexViewModel
{
    public DateOnly NgayTrongTuan { get; set; }

    public DateOnly TuNgay { get; set; }

    public DateOnly DenNgay { get; set; }

    public DateOnly NgayTuanTruoc =>
        TuNgay > DateOnly.MinValue.AddDays(7) ? TuNgay.AddDays(-7) : TuNgay;

    public DateOnly NgayTuanSau =>
        TuNgay < DateOnly.MaxValue.AddDays(-7) ? TuNgay.AddDays(7) : TuNgay;

    public int? DoctorId { get; set; }

    public bool CoBoLoc => DoctorId.HasValue;

    public int TongSoCa { get; set; }

    public int TongCaHieuLuc { get; set; }

    public int TongLichHenHoatDong { get; set; }

    public List<SelectListItem> BacSiOptions { get; set; } = new();

    public List<LichLamViecNgayAdminViewModel> NgayTrongTuanItems { get; set; } = new();
}
