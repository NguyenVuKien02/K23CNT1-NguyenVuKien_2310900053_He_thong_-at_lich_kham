using System.ComponentModel.DataAnnotations;

namespace PhongKham.Web.ViewModels.BacSi;

public class CapNhatKetQuaDichVuFormViewModel
{
    public int ChiDinhDichVuId { get; set; }

    [Display(Name = "Kết quả")]
    [Required(ErrorMessage = "Vui lòng nhập nội dung kết quả dịch vụ.")]
    [StringLength(2000, ErrorMessage = "Kết quả không được vượt quá 2000 ký tự.")]
    public string KetQua { get; set; } = string.Empty;

    [Display(Name = "Đường dẫn tệp kết quả (nếu có)")]
    [StringLength(300, ErrorMessage = "Đường dẫn tệp kết quả không được vượt quá 300 ký tự.")]
    public string? FileKetQua { get; set; }
}
