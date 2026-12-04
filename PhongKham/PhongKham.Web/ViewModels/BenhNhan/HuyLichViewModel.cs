using System.ComponentModel.DataAnnotations;

namespace PhongKham.Web.ViewModels.BenhNhan;

public class HuyLichViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Lịch hẹn không hợp lệ.")]
    public int LichHenId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập lý do hủy lịch hẹn.")]
    [StringLength(300, ErrorMessage = "Lý do hủy không được vượt quá 300 ký tự.")]
    public string LyDoHuy { get; set; } = string.Empty;

    public string? ReturnTo { get; set; }
}
