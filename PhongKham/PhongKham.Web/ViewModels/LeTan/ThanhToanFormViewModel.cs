using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using PhongKham.Common.Enums;
using PhongKham.Web.ModelBinders;

namespace PhongKham.Web.ViewModels.LeTan;

public class ThanhToanFormViewModel
{
    public int Id { get; set; }

    [Display(Name = "Giảm giá (đ)")]
    [ModelBinder(BinderType = typeof(FlexibleDecimalModelBinder))]
    [Range(0, double.MaxValue, ErrorMessage = "Số tiền giảm giá không được nhỏ hơn 0.")]
    public decimal? GiamGiaInput { get; set; }

    [Display(Name = "Phương thức thanh toán")]
    [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán.")]
    public PhuongThucThanhToan? PhuongThucThanhToanInput { get; set; }
}
