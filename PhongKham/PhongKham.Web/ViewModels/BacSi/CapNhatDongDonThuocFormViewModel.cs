using System.ComponentModel.DataAnnotations;

namespace PhongKham.Web.ViewModels.BacSi;

public class CapNhatDongDonThuocFormViewModel
{
    public int ChiTietDonThuocId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập số lượng.")]
    [Range(1, 10000, ErrorMessage = "Số lượng phải lớn hơn 0.")]
    public int SoLuong { get; set; }

    [StringLength(100, ErrorMessage = "Liều dùng không được vượt quá 100 ký tự.")]
    public string? LieuDung { get; set; }

    [StringLength(200, ErrorMessage = "Cách dùng không được vượt quá 200 ký tự.")]
    public string? CachDung { get; set; }

    [Range(1, 365, ErrorMessage = "Số ngày dùng phải từ 1 đến 365.")]
    public int? SoNgayDung { get; set; }

    [StringLength(300, ErrorMessage = "Ghi chú không được vượt quá 300 ký tự.")]
    public string? GhiChu { get; set; }
}
