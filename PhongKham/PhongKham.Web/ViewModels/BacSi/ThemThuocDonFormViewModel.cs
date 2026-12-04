using System.ComponentModel.DataAnnotations;

namespace PhongKham.Web.ViewModels.BacSi;

public class ThemThuocDonFormViewModel
{
    [Display(Name = "Thuốc")]
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn thuốc.")]
    public int MedicineId { get; set; }

    [Display(Name = "Số lượng")]
    [Required(ErrorMessage = "Vui lòng nhập số lượng.")]
    [Range(1, 10000, ErrorMessage = "Số lượng phải lớn hơn 0.")]
    public int SoLuong { get; set; } = 1;

    [Display(Name = "Liều dùng")]
    [StringLength(100, ErrorMessage = "Liều dùng không được vượt quá 100 ký tự.")]
    public string? LieuDung { get; set; }

    [Display(Name = "Cách dùng")]
    [StringLength(200, ErrorMessage = "Cách dùng không được vượt quá 200 ký tự.")]
    public string? CachDung { get; set; }

    [Display(Name = "Số ngày dùng")]
    [Range(1, 365, ErrorMessage = "Số ngày dùng phải từ 1 đến 365.")]
    public int? SoNgayDung { get; set; }

    [Display(Name = "Ghi chú")]
    [StringLength(300, ErrorMessage = "Ghi chú không được vượt quá 300 ký tự.")]
    public string? GhiChu { get; set; }
}
