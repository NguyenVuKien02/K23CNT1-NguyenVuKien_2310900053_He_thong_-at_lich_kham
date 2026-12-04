namespace PhongKham.Web.ViewModels.Admin;

public class LichLamViecNgayAdminViewModel
{
    public DateOnly Ngay { get; set; }

    public string TenThu { get; set; } = string.Empty;

    public bool IsToday { get; set; }

    public bool IsPast { get; set; }

    public List<LichLamViecAdminItemViewModel> DanhSachCa { get; set; } = new();
}
