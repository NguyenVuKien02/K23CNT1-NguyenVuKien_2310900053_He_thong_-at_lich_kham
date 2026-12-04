using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using PhongKham.Web.ModelBinders;

namespace PhongKham.Web.ViewModels.BacSi;

public class ThongTinKhamFormViewModel
{
    [Display(Name = "Triệu chứng")]
    [StringLength(1000, ErrorMessage = "Triệu chứng không được vượt quá 1000 ký tự.")]
    public string? TrieuChung { get; set; }

    [Display(Name = "Nhiệt độ (°C)")]
    [ModelBinder(BinderType = typeof(FlexibleDecimalModelBinder))]
    [Range(30, 45, ErrorMessage = "Nhiệt độ phải trong khoảng 30 – 45 °C.")]
    public decimal? NhietDo { get; set; }

    [Display(Name = "Mạch (lần/phút)")]
    [Range(20, 250, ErrorMessage = "Mạch phải trong khoảng 20 – 250 lần/phút.")]
    public int? Mach { get; set; }

    [Display(Name = "Huyết áp tâm thu (mmHg)")]
    [Range(40, 300, ErrorMessage = "Huyết áp tâm thu phải trong khoảng 40 – 300 mmHg.")]
    public int? HuyetApTamThu { get; set; }

    [Display(Name = "Huyết áp tâm trương (mmHg)")]
    [Range(20, 200, ErrorMessage = "Huyết áp tâm trương phải trong khoảng 20 – 200 mmHg.")]
    public int? HuyetApTamTruong { get; set; }

    [Display(Name = "Cân nặng (kg)")]
    [ModelBinder(BinderType = typeof(FlexibleDecimalModelBinder))]
    [Range(0.5, 500, ErrorMessage = "Cân nặng phải trong khoảng 0,5 – 500 kg.")]
    public decimal? CanNang { get; set; }

    [Display(Name = "Chiều cao (cm)")]
    [ModelBinder(BinderType = typeof(FlexibleDecimalModelBinder))]
    [Range(20, 250, ErrorMessage = "Chiều cao phải trong khoảng 20 – 250 cm.")]
    public decimal? ChieuCao { get; set; }

    [Display(Name = "Chẩn đoán")]
    [StringLength(1000, ErrorMessage = "Chẩn đoán không được vượt quá 1000 ký tự.")]
    public string? ChanDoan { get; set; }

    [Display(Name = "Kết luận")]
    [StringLength(1000, ErrorMessage = "Kết luận không được vượt quá 1000 ký tự.")]
    public string? KetLuan { get; set; }

    [Display(Name = "Lời dặn bác sĩ")]
    [StringLength(1000, ErrorMessage = "Lời dặn bác sĩ không được vượt quá 1000 ký tự.")]
    public string? LoiDanBacSi { get; set; }

    [Display(Name = "Ngày tái khám")]
    public DateOnly? NgayTaiKham { get; set; }
}
