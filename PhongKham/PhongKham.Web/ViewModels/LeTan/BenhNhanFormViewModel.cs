using System.ComponentModel.DataAnnotations;
using PhongKham.Common.Enums;

namespace PhongKham.Web.ViewModels.LeTan;

public class BenhNhanFormViewModel
{
    public int Id { get; set; }

    public string? PatientCode { get; set; }

    public string? MaHoSo { get; set; }

    public bool CoTaiKhoan { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập họ và tên bệnh nhân.")]
    [StringLength(100, ErrorMessage = "Họ và tên không được vượt quá 100 ký tự.")]
    public string FullName { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateOnly? DateOfBirth { get; set; }

    public GioiTinh? Gender { get; set; }

    [StringLength(15, ErrorMessage = "Số điện thoại không được vượt quá 15 ký tự.")]
    public string? Phone { get; set; }

    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [StringLength(150, ErrorMessage = "Email không được vượt quá 150 ký tự.")]
    public string? Email { get; set; }

    [StringLength(300, ErrorMessage = "Địa chỉ không được vượt quá 300 ký tự.")]
    public string? Address { get; set; }

    [StringLength(20, ErrorMessage = "Số CCCD/CMND không được vượt quá 20 ký tự.")]
    public string? IdentityNumber { get; set; }

    [StringLength(100, ErrorMessage = "Tên người liên hệ không được vượt quá 100 ký tự.")]
    public string? NguoiLienHe { get; set; }

    [StringLength(15, ErrorMessage = "SĐT người liên hệ không được vượt quá 15 ký tự.")]
    public string? SdtNguoiLienHe { get; set; }
}
