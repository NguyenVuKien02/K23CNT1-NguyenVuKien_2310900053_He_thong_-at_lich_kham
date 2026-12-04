using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PhongKham.Web.ViewModels.Admin;

public class LichLamViecTaoHangLoatViewModel
{
    [Display(Name = "Bác sĩ")]
    [Required(ErrorMessage = "Vui lòng chọn bác sĩ.")]
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn bác sĩ.")]
    public int DoctorId { get; set; }

    [Display(Name = "Tuần áp dụng")]
    [Required(ErrorMessage = "Vui lòng chọn ngày thuộc tuần cần tạo lịch.")]
    [DataType(DataType.Date)]
    public DateOnly NgayTrongTuan { get; set; }

    [BindNever]
    [ValidateNever]
    public DateOnly TuNgay { get; set; }

    [BindNever]
    [ValidateNever]
    public DateOnly DenNgay { get; set; }

    [BindNever]
    [ValidateNever]
    public DateOnly NgayTuanTruoc =>
        TuNgay > DateOnly.MinValue.AddDays(7) ? TuNgay.AddDays(-7) : TuNgay;

    [BindNever]
    [ValidateNever]
    public DateOnly NgayTuanSau =>
        TuNgay < DateOnly.MaxValue.AddDays(-7) ? TuNgay.AddDays(7) : TuNgay;

    public List<DayOfWeek> ThuTrongTuan { get; set; } = new();

    public List<int> CaLamViecIds { get; set; } = new();

    [Display(Name = "Số bệnh nhân tối đa mỗi ca")]
    [Required(ErrorMessage = "Vui lòng nhập số bệnh nhân tối đa.")]
    [Range(1, 100, ErrorMessage = "Số bệnh nhân tối đa phải từ 1 đến 100.")]
    public int SoBenhNhanToiDa { get; set; } = 8;

    [Display(Name = "Ghi chú chung")]
    [StringLength(200, ErrorMessage = "Ghi chú không được vượt quá 200 ký tự.")]
    public string? GhiChu { get; set; }

    public List<SelectListItem> BacSiOptions { get; set; } = new();

    public List<LichLamViecCaChonViewModel> CaLamViecItems { get; set; } = new();

    public List<LichLamViecNgayChonViewModel> NgayTrongTuanLuaChon { get; set; } = new();
}
