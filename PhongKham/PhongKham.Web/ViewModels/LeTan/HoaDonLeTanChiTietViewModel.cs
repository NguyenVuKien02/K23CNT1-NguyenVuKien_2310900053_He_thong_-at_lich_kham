using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using PhongKham.Common.Enums;
using PhongKham.Web.ModelBinders;

namespace PhongKham.Web.ViewModels.LeTan;

public class HoaDonLeTanChiTietViewModel
{
    public int Id { get; set; }

    public string MaHoaDon { get; set; } = string.Empty;

    public int PhieuKhamId { get; set; }

    public string MaPhieuKham { get; set; } = string.Empty;

    public DateTime NgayKham { get; set; }

    public string? ChanDoan { get; set; }

    public int? LichHenId { get; set; }

    public string? MaLichHen { get; set; }

    public int PatientId { get; set; }

    public string PatientCode { get; set; } = string.Empty;

    public string PatientName { get; set; } = string.Empty;

    public DateOnly? PatientDateOfBirth { get; set; }

    public GioiTinh? PatientGender { get; set; }

    public string? PatientPhone { get; set; }

    public string? PatientAddress { get; set; }

    public string? PatientIdentityNumber { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string? DoctorDegree { get; set; }

    public string SpecialtyName { get; set; } = string.Empty;

    public string DoctorDisplayName =>
        string.IsNullOrWhiteSpace(DoctorDegree) ? $"BS. {DoctorName}" : $"{DoctorDegree} {DoctorName}";

    public int? NguoiLapId { get; set; }

    public string? NguoiLapName { get; set; }

    public decimal TongTien { get; set; }

    public decimal GiamGia { get; set; }

    public decimal ThanhTien { get; set; }

    public PhuongThucThanhToan? PhuongThucThanhToan { get; set; }

    public TrangThaiHoaDon TrangThai { get; set; }

    public DateTime NgayLap { get; set; }

    public DateTime? NgayThanhToan { get; set; }

    public IReadOnlyList<ChiTietHoaDonItemViewModel> ChiTiet { get; set; } =
        Array.Empty<ChiTietHoaDonItemViewModel>();

    [Display(Name = "Giảm giá (đ)")]
    [ModelBinder(BinderType = typeof(FlexibleDecimalModelBinder))]
    public decimal GiamGiaInput { get; set; }

    [Display(Name = "Phương thức thanh toán")]
    public PhuongThucThanhToan? PhuongThucThanhToanInput { get; set; }

    public bool CoTheThanhToan => TrangThai == TrangThaiHoaDon.ChuaThanhToan;

    public bool CoTheHuy => TrangThai == TrangThaiHoaDon.ChuaThanhToan;

    public bool DaThanhToan => TrangThai == TrangThaiHoaDon.DaThanhToan;

    public bool DaHuy => TrangThai == TrangThaiHoaDon.DaHuy;
}
