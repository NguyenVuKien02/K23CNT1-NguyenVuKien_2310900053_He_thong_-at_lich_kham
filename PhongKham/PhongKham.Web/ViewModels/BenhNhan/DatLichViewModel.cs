using System.ComponentModel.DataAnnotations;
using PhongKham.Web.ViewModels.Public;

namespace PhongKham.Web.ViewModels.BenhNhan;

public class DatLichViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn chuyên khoa.")]
    public int? SpecialtyId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn bác sĩ khám.")]
    public int? DoctorId { get; set; }

    public int LichLamViecId { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày khám.")]
    public DateOnly? NgayHen { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn khung giờ khám.")]
    public TimeOnly? GioBatDau { get; set; }

    [Display(Name = "Lý do khám")]
    [StringLength(500, ErrorMessage = "Lý do khám không được vượt quá 500 ký tự.")]
    public string? LyDoKham { get; set; }

    public DateOnly NgayMacDinh { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public int StepBanDau { get; set; } = 1;

    public string TenBenhNhan { get; set; } = string.Empty;

    public string MaBenhNhan { get; set; } = string.Empty;

    public string? SoDienThoai { get; set; }

    public IReadOnlyList<ChuyenKhoaCardViewModel> ChuyenKhoas { get; set; } = Array.Empty<ChuyenKhoaCardViewModel>();

    public IReadOnlyList<BacSiCardViewModel> BacSis { get; set; } = Array.Empty<BacSiCardViewModel>();

    public IReadOnlyList<KhungGioOptionViewModel> KhungGios { get; set; } = Array.Empty<KhungGioOptionViewModel>();

    public IReadOnlyList<NgayGoiYViewModel> CacNgayGoiY { get; set; } = Array.Empty<NgayGoiYViewModel>();
}
