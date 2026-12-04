namespace PhongKham.Web.ViewModels.BacSi;

public class BacSiLichLamViecItemViewModel
{
    public int Id { get; set; }

    public string TenCa { get; set; } = string.Empty;

    public TimeOnly GioBatDau { get; set; }

    public TimeOnly GioKetThuc { get; set; }

    public int ThoiLuongKhungGio { get; set; }

    public int SoBenhNhanToiDa { get; set; }

    public int SoLichHenHoatDong { get; set; }

    public bool ConHieuLuc { get; set; }

    public string? GhiChu { get; set; }
}
