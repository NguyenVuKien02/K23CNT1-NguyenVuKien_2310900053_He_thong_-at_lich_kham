using System.ComponentModel.DataAnnotations;

namespace PhongKham.Web.ViewModels.BenhNhan;

public class TaoDanhGiaViewModel
{
    public int LichHenId { get; set; }

    public string MaLichHen { get; set; } = string.Empty;

    public int DoctorId { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string? DoctorDegree { get; set; }

    public string? DoctorAvatarUrl { get; set; }

    public string SpecialtyName { get; set; } = string.Empty;

    public DateOnly NgayHen { get; set; }

    public TimeOnly GioBatDau { get; set; }

    public TimeOnly GioKetThuc { get; set; }

    [Display(Name = "Đánh giá mức độ hài lòng")]
    [Required(ErrorMessage = "Vui lòng chọn số sao đánh giá.")]
    [Range(1, 5, ErrorMessage = "Số sao đánh giá phải từ 1 đến 5.")]
    public int? SoSao { get; set; }

    [Display(Name = "Nhận xét về bác sĩ và buổi khám (tùy chọn)")]
    [StringLength(1000, ErrorMessage = "Nhận xét không được vượt quá 1000 ký tự.")]
    public string? NhanXet { get; set; }

    public string DoctorDisplayName => string.IsNullOrWhiteSpace(DoctorDegree)
        ? DoctorName
        : $"{DoctorDegree} {DoctorName}";
}
