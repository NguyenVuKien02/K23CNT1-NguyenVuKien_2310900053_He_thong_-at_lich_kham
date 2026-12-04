using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using PhongKham.Common.Enums;
using PhongKham.Web.ViewModels.BenhNhan;

namespace PhongKham.Web.ViewModels.LeTan;

public class TaoLichTrucTiepViewModel : IValidatableObject
{
    public bool SuDungBenhNhanCoSan { get; set; }

    public int? PatientId { get; set; }

    public string? SelectedPatientCode { get; set; }

    public string? SelectedPatientName { get; set; }

    public string? SelectedPatientPhone { get; set; }

    public string? SelectedPatientIdentity { get; set; }

    [StringLength(100, ErrorMessage = "Họ và tên không được vượt quá 100 ký tự.")]
    public string? FullName { get; set; }

    [DataType(DataType.Date)]
    public DateOnly? DateOfBirth { get; set; }

    public GioiTinh? Gender { get; set; }

    [StringLength(15, ErrorMessage = "Số điện thoại không được vượt quá 15 ký tự.")]
    public string? Phone { get; set; }

    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [StringLength(150, ErrorMessage = "Email không được vượt quá 150 ký tự.")]
    public string? Email { get; set; }

    [StringLength(300, ErrorMessage = "Địa chỉ không được vượt quá 300 ký tự.")]
    public string? Address { get; set; }

    [StringLength(20, ErrorMessage = "Số CCCD/CMND không được vượt quá 20 ký tự.")]
    public string? IdentityNumber { get; set; }

    public int? SpecialtyId { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn bác sĩ khám.")]
    public int? DoctorId { get; set; }

    public int LichLamViecId { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày khám.")]
    [DataType(DataType.Date)]
    public DateOnly? NgayHen { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn khung giờ khám.")]
    public TimeOnly? GioBatDau { get; set; }

    [StringLength(500, ErrorMessage = "Lý do khám không được vượt quá 500 ký tự.")]
    public string? LyDoKham { get; set; }

    public bool CheckInNgay { get; set; } = true;

    public DateOnly NgayMacDinh { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public IReadOnlyList<SelectListItem> ChuyenKhoaOptions { get; set; } = Array.Empty<SelectListItem>();

    public IReadOnlyList<SelectListItem> BacSiOptions { get; set; } = Array.Empty<SelectListItem>();

    public IReadOnlyList<KhungGioOptionViewModel> KhungGios { get; set; } = Array.Empty<KhungGioOptionViewModel>();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SuDungBenhNhanCoSan)
        {
            if (PatientId is not > 0)
            {
                yield return new ValidationResult(
                    "Vui lòng tìm và chọn một bệnh nhân từ danh sách.",
                    new[] { nameof(PatientId) });
            }
        }
        else
        {
            if (string.IsNullOrWhiteSpace(FullName))
            {
                yield return new ValidationResult(
                    "Vui lòng nhập họ và tên bệnh nhân mới.",
                    new[] { nameof(FullName) });
            }

            if (DateOfBirth.HasValue && DateOfBirth.Value > DateOnly.FromDateTime(DateTime.Today))
            {
                yield return new ValidationResult(
                    "Ngày sinh không được lớn hơn ngày hiện tại.",
                    new[] { nameof(DateOfBirth) });
            }
        }

        if (NgayHen.HasValue && NgayHen.Value < DateOnly.FromDateTime(DateTime.Today))
        {
            yield return new ValidationResult(
                "Không thể đặt lịch khám cho ngày trong quá khứ.",
                new[] { nameof(NgayHen) });
        }
    }
}
