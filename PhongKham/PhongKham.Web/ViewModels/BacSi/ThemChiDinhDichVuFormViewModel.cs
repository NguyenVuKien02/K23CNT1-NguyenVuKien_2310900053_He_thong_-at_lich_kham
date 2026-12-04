using System.ComponentModel.DataAnnotations;

namespace PhongKham.Web.ViewModels.BacSi;

public class ThemChiDinhDichVuFormViewModel
{
    [Display(Name = "Dịch vụ")]
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn dịch vụ.")]
    public int DichVuId { get; set; }

    [Display(Name = "Số lượng")]
    [Required(ErrorMessage = "Vui lòng nhập số lượng.")]
    [Range(1, 100, ErrorMessage = "Số lượng phải từ 1 đến 100.")]
    public int SoLuong { get; set; } = 1;

    [Display(Name = "Ghi chú")]
    [StringLength(300, ErrorMessage = "Ghi chú không được vượt quá 300 ký tự.")]
    public string? GhiChu { get; set; }
}
