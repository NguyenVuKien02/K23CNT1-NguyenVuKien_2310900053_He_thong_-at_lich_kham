namespace PhongKham.Web.ViewModels.BacSi;

public class DanhSachChoIndexViewModel
{
    public string DoctorName { get; set; } = string.Empty;

    public string SpecialtyName { get; set; } = string.Empty;

    public DateOnly NgayHienTai { get; set; }

    public IReadOnlyList<DanhSachChoItemViewModel> DanhSachCho { get; set; } = Array.Empty<DanhSachChoItemViewModel>();

    public IReadOnlyList<DanhSachChoItemViewModel> DanhSachDangKham { get; set; } = Array.Empty<DanhSachChoItemViewModel>();
}
