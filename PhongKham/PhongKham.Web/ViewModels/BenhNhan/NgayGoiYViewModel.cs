namespace PhongKham.Web.ViewModels.BenhNhan;

public class NgayGoiYViewModel
{
    public DateOnly Ngay { get; set; }

    public string TenThu { get; set; } = string.Empty;

    public string HienThi { get; set; } = string.Empty;

    public bool IsToday { get; set; }
}
