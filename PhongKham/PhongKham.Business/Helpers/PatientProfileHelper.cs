using PhongKham.Common.Enums;
using PhongKham.Common.Results;
using PhongKham.Data.Entities;

namespace PhongKham.Business.Helpers;

internal static class PatientProfileHelper
{
    public static Result KiemTraThongTinBenhNhan(
        string? fullNameRaw,
        DateOnly? dateOfBirth,
        string? phoneRaw,
        string? emailRaw,
        string? addressRaw,
        string? identityNumberRaw,
        out ValidatedPatientFields fields)
    {
        fields = default!;

        var fullName = BusinessValidationHelper.TrimOrNull(fullNameRaw);
        if (string.IsNullOrWhiteSpace(fullName))
        {
            return Result.Fail("Vui lòng nhập họ và tên bệnh nhân.");
        }

        if (fullName.Length > 100)
        {
            return Result.Fail("Họ và tên bệnh nhân không được vượt quá 100 ký tự.");
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        if (dateOfBirth.HasValue && dateOfBirth.Value > today)
        {
            return Result.Fail("Ngày sinh không được lớn hơn ngày hiện tại.");
        }

        var phone = BusinessValidationHelper.TrimOrNull(phoneRaw);
        if (phone is not null)
        {
            if (phone.Length > 15)
            {
                return Result.Fail("Số điện thoại không được vượt quá 15 ký tự.");
            }

            if (phone.Length < 8 || !phone.All(c => char.IsDigit(c) || c is '+' or ' ' or '-'))
            {
                return Result.Fail("Số điện thoại không hợp lệ.");
            }
        }

        var email = BusinessValidationHelper.TrimOrNull(emailRaw);
        if (email is not null)
        {
            email = BusinessValidationHelper.NormalizeEmail(email);
            if (!BusinessValidationHelper.IsValidEmail(email))
            {
                return Result.Fail("Email không hợp lệ.");
            }

            if (email.Length > 150)
            {
                return Result.Fail("Email không được vượt quá 150 ký tự.");
            }
        }

        var address = BusinessValidationHelper.TrimOrNull(addressRaw);
        if (address is not null && address.Length > 300)
        {
            return Result.Fail("Địa chỉ không được vượt quá 300 ký tự.");
        }

        var identityNumber = BusinessValidationHelper.TrimOrNull(identityNumberRaw);
        if (identityNumber is not null)
        {
            if (identityNumber.Length > 20)
            {
                return Result.Fail("Số CCCD/CMND không được vượt quá 20 ký tự.");
            }

            if (!identityNumber.All(char.IsLetterOrDigit))
            {
                return Result.Fail("Số CCCD/CMND chỉ được chứa chữ cái và chữ số.");
            }
        }

        fields = new ValidatedPatientFields(fullName, dateOfBirth, phone, email, address, identityNumber);
        return Result.Ok();
    }

    public static Patient TaoBenhNhanMoi(ValidatedPatientFields fields, GioiTinh? gender, DateTime now) => new()
    {
        UserId = null,
        PatientCode = BusinessValidationHelper.TaoMaTam("BN"),
        FullName = fields.FullName,
        DateOfBirth = fields.DateOfBirth,
        Gender = gender,
        Phone = fields.Phone,
        Email = fields.Email,
        Address = fields.Address,
        IdentityNumber = fields.IdentityNumber,
        CreatedAt = now
    };

    public static HoSoBenhAn TaoHoSoBenhAnMoi(
        Patient patient,
        DateTime now,
        string? nguoiLienHe = null,
        string? sdtNguoiLienHe = null) => new()
    {
        Patient = patient,
        MaHoSo = BusinessValidationHelper.TaoMaTam("HS"),
        NguoiLienHe = BusinessValidationHelper.TrimOrNull(nguoiLienHe),
        SdtNguoiLienHe = BusinessValidationHelper.TrimOrNull(sdtNguoiLienHe),
        NgayTao = now
    };

    internal sealed record ValidatedPatientFields(
        string FullName,
        DateOnly? DateOfBirth,
        string? Phone,
        string? Email,
        string? Address,
        string? IdentityNumber);
}
