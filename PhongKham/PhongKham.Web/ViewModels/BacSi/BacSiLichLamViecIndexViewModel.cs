namespace PhongKham.Web.ViewModels.BacSi;

public class BacSiLichLamViecIndexViewModel
{
    public string DoctorName { get; set; } = string.Empty;

    public string SpecialtyName { get; set; } = string.Empty;

    public DateOnly NgayTrongTuan { get; set; }

    public DateOnly TuNgay { get; set; }

    public DateOnly DenNgay { get; set; }

    public DateOnly NgayTuanTruoc =>
        TuNgay > DateOnly.MinValue.AddDays(7) ? TuNgay.AddDays(-7) : TuNgay;

    public DateOnly NgayTuanSau =>
        TuNgay < DateOnly.MaxValue.AddDays(-7) ? TuNgay.AddDays(7) : TuNgay;

    public int TongSoCaHieuLuc { get; set; }

    public int TongLichHenHoatDong { get; set; }

    public List<BacSiLichLamViecNgayViewModel> NgayTrongTuanItems { get; set; } = new();
}
