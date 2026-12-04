namespace PhongKham.Web.ViewModels.BacSi;

public class BacSiLichLamViecNgayViewModel
{
    public DateOnly Ngay { get; set; }

    public string TenThu { get; set; } = string.Empty;

    public bool IsToday { get; set; }

    public List<BacSiLichLamViecItemViewModel> DanhSachCa { get; set; } = new();
}
