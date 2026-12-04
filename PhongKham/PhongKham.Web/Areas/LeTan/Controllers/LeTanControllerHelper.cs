using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.Rendering;
using PhongKham.Business.DTOs.LichHen;
using PhongKham.Business.Services;
using PhongKham.Web.ViewModels.LeTan;

namespace PhongKham.Web.Areas.LeTan.Controllers;

internal static class LeTanControllerHelper
{
    public static int GetCurrentUserId(ClaimsPrincipal user)
    {
        var rawId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(rawId, out var userId) ? userId : 0;
    }

    public static async Task<IReadOnlyList<SelectListItem>> LayBacSiOptionsAsync(
        ILichLamViecService lichLamViecService,
        int? selectedDoctorId,
        bool chiHoatDong = false,
        CancellationToken cancellationToken = default)
    {
        var doctors = await lichLamViecService.LayDanhSachBacSiLuaChonAsync(chiHoatDong, cancellationToken);
        return doctors
            .Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.IsActive
                    ? $"{d.FullName} ({d.SpecialtyName})"
                    : $"{d.FullName} ({d.SpecialtyName} - Ngừng hoạt động)",
                Selected = selectedDoctorId == d.Id
            })
            .ToList();
    }

    public static LichHenLeTanItemViewModel MapLichHenItem(LichHenLeTanDto x) => new()
    {
        Id = x.Id,
        MaLichHen = x.MaLichHen,
        PatientId = x.PatientId,
        PatientCode = x.PatientCode,
        PatientName = x.PatientName,
        PatientPhone = x.PatientPhone,
        PatientIdentityNumber = x.PatientIdentityNumber,
        DoctorId = x.DoctorId,
        DoctorName = x.DoctorName,
        DoctorDegree = x.DoctorDegree,
        SpecialtyName = x.SpecialtyName,
        TenCa = x.TenCa,
        NgayHen = x.NgayHen,
        GioBatDau = x.GioBatDau,
        GioKetThuc = x.GioKetThuc,
        LyDoKham = x.LyDoKham,
        LyDoHuy = x.LyDoHuy,
        HinhThucDat = x.HinhThucDat,
        TrangThai = x.TrangThai,
        SoThuTu = x.SoThuTu,
        NgayTao = x.NgayTao,
        CoTheXacNhan = x.CoTheXacNhan,
        CoTheTuChoi = x.CoTheTuChoi,
        CoTheCheckIn = x.CoTheCheckIn,
        CoTheDanhDauVangMat = x.CoTheDanhDauVangMat
    };
}
