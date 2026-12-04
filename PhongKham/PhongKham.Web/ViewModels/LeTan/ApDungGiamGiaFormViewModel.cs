using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using PhongKham.Web.ModelBinders;

namespace PhongKham.Web.ViewModels.LeTan;

public class ApDungGiamGiaFormViewModel
{
    public int Id { get; set; }

    [Display(Name = "Giảm giá (đ)")]
    [Required(ErrorMessage = "Vui lòng nhập số tiền giảm giá.")]
    [ModelBinder(BinderType = typeof(FlexibleDecimalModelBinder))]
    [Range(0, double.MaxValue, ErrorMessage = "Số tiền giảm giá không được nhỏ hơn 0.")]
    public decimal GiamGiaInput { get; set; }
}
