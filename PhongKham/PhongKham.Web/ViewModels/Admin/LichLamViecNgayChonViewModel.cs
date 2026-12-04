namespace PhongKham.Web.ViewModels.Admin;

public class LichLamViecNgayChonViewModel
{
    public DayOfWeek Thu { get; set; }

    public string TenThu { get; set; } = string.Empty;

    public DateOnly Ngay { get; set; }

    public bool IsPast { get; set; }

    public bool IsToday { get; set; }
}
