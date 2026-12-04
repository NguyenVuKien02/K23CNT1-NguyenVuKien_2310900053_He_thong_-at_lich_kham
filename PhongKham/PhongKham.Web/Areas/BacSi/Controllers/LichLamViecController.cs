using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhongKham.Business.Services;
using PhongKham.Common.Constants;
using PhongKham.Common.Helpers;
using PhongKham.Web.ViewModels.BacSi;

namespace PhongKham.Web.Areas.BacSi.Controllers;

[Area("BacSi")]
[Authorize(Roles = RoleNames.Doctor)]
public class LichLamViecController : Controller
{
    private readonly ILichLamViecService _lichLamViecService;

    public LichLamViecController(ILichLamViecService lichLamViecService)
    {
        _lichLamViecService = lichLamViecService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        DateOnly? ngay = null,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var targetDate = ngay ?? DateOnly.FromDateTime(DateTime.Today);
        var today = DateOnly.FromDateTime(DateTime.Today);

        var result = await _lichLamViecService.LayLichTuanCuaBacSiAsync(userId, targetDate, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.Error ?? "Không thể tải lịch làm việc.";
            return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
        }

        var dto = result.Data;
        var itemsByDate = dto.DanhSach
            .GroupBy(x => x.NgayLam)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => new BacSiLichLamViecItemViewModel
                {
                    Id = x.Id,
                    TenCa = x.TenCa,
                    GioBatDau = x.GioBatDau,
                    GioKetThuc = x.GioKetThuc,
                    ThoiLuongKhungGio = x.ThoiLuongKhungGio,
                    SoBenhNhanToiDa = x.SoBenhNhanToiDa,
                    SoLichHenHoatDong = x.SoLichHenHoatDong,
                    ConHieuLuc = x.ConHieuLuc,
                    GhiChu = x.GhiChu
                }).ToList());

        var days = new List<BacSiLichLamViecNgayViewModel>(7);
        for (var offset = 0; offset < 7; offset++)
        {
            var date = dto.TuNgay.AddDays(offset);
            itemsByDate.TryGetValue(date, out var dayItems);

            days.Add(new BacSiLichLamViecNgayViewModel
            {
                Ngay = date,
                TenThu = EnumDisplayHelper.TenThuTrongTuan(date.DayOfWeek),
                IsToday = date == today,
                DanhSachCa = dayItems ?? new List<BacSiLichLamViecItemViewModel>()
            });
        }

        var viewModel = new BacSiLichLamViecIndexViewModel
        {
            DoctorName = dto.DoctorName,
            SpecialtyName = dto.SpecialtyName,
            NgayTrongTuan = targetDate,
            TuNgay = dto.TuNgay,
            DenNgay = dto.DenNgay,
            TongSoCaHieuLuc = dto.DanhSach.Count(x => x.ConHieuLuc),
            TongLichHenHoatDong = dto.DanhSach.Sum(x => x.SoLichHenHoatDong),
            NgayTrongTuanItems = days
        };

        return View(viewModel);
    }

    private int GetCurrentUserId()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(rawId, out var userId) ? userId : 0;
    }
}
