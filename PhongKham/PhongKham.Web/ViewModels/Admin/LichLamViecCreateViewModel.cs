using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PhongKham.Web.ViewModels.Admin;

public class LichLamViecCreateViewModel
{
    [Display(Name = "Bác sĩ")]
    [Required(ErrorMessage = "Vui lòng chọn bác sĩ.")]
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn bác sĩ.")]
    public int DoctorId { get; set; }

    [Display(Name = "Ca làm việc")]
    [Required(ErrorMessage = "Vui lòng chọn ca làm việc.")]
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn ca làm việc.")]
    public int CaLamViecId { get; set; }

    [Display(Name = "Ngày làm việc")]
    [Required(ErrorMessage = "Vui lòng chọn ngày làm việc.")]
    [DataType(DataType.Date)]
    public DateOnly NgayLam { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Display(Name = "Số bệnh nhân tối đa")]
    [Required(ErrorMessage = "Vui lòng nhập số bệnh nhân tối đa.")]
    [Range(1, 100, ErrorMessage = "Số bệnh nhân tối đa phải từ 1 đến 100.")]
    public int SoBenhNhanToiDa { get; set; } = 8;

    [Display(Name = "Ghi chú")]
    [StringLength(200, ErrorMessage = "Ghi chú không được vượt quá 200 ký tự.")]
    public string? GhiChu { get; set; }

    public List<SelectListItem> BacSiOptions { get; set; } = new();

    public List<SelectListItem> CaLamViecOptions { get; set; } = new();
}
