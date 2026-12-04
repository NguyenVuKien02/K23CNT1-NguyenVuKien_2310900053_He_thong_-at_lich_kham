using System.ComponentModel.DataAnnotations;
using PhongKham.Common.Enums;

namespace PhongKham.Web.ViewModels.LeTan;

public class TuChoiLichHenViewModel
{
    [Required]
    public int LichHenId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập lý do từ chối lịch hẹn.")]
    [StringLength(300, ErrorMessage = "Lý do từ chối không được vượt quá 300 ký tự.")]
    public string LyDoHuy { get; set; } = string.Empty;

    public string? ReturnTo { get; set; }

    public DateOnly? FilterNgayHen { get; set; }

    public int? FilterDoctorId { get; set; }

    public TrangThaiLichHen? FilterTrangThai { get; set; }

    public string? FilterTuKhoa { get; set; }

    public int FilterPage { get; set; } = 1;
}
