using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhongKham.Business.DTOs.DanhGia;
using PhongKham.Business.Services;
using PhongKham.Common.Constants;
using PhongKham.Web.ViewModels.BenhNhan;

namespace PhongKham.Web.Areas.BenhNhan.Controllers;

[Area("BenhNhan")]
[Authorize(Roles = RoleNames.Patient)]
public class DanhGiaController : Controller
{
    private readonly IDanhGiaService _danhGiaService;

    public DanhGiaController(IDanhGiaService danhGiaService)
    {
        _danhGiaService = danhGiaService;
    }

    [HttpGet]
    public async Task<IActionResult> Tao(int lichHenId, CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var infoResult = await _danhGiaService.LayThongTinTaoDanhGiaAsync(lichHenId, userId, cancellationToken);
        if (!infoResult.Success || infoResult.Data is null)
        {
            TempData["Error"] = infoResult.Error ?? "Không thể mở biểu mẫu đánh giá.";
            return RedirectToAction("Index", "LichHen", new { area = "BenhNhan" });
        }

        var vm = MapViewModel(infoResult.Data);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Tao(TaoDanhGiaViewModel model, CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var infoResult = await _danhGiaService.LayThongTinTaoDanhGiaAsync(model.LichHenId, userId, cancellationToken);
        if (!infoResult.Success || infoResult.Data is null)
        {
            TempData["Error"] = infoResult.Error ?? "Không thể đánh giá lịch hẹn này.";
            return RedirectToAction("Index", "LichHen", new { area = "BenhNhan" });
        }

        if (!ModelState.IsValid)
        {
            var vm = MapViewModel(infoResult.Data);
            vm.SoSao = model.SoSao;
            vm.NhanXet = model.NhanXet;
            return View(vm);
        }

        var result = await _danhGiaService.TaoDanhGiaAsync(
            new TaoDanhGiaDto
            {
                LichHenId = model.LichHenId,
                SoSao = model.SoSao!.Value,
                NhanXet = model.NhanXet
            },
            userId,
            cancellationToken);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Không thể lưu đánh giá.");
            var vm = MapViewModel(infoResult.Data);
            vm.SoSao = model.SoSao;
            vm.NhanXet = model.NhanXet;
            return View(vm);
        }

        TempData["Success"] = "Cảm ơn bạn đã gửi đánh giá bác sĩ!";
        return RedirectToAction("ChiTiet", "LichHen", new { area = "BenhNhan", id = model.LichHenId });
    }

    private int GetCurrentUserId()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(rawId, out var userId) ? userId : 0;
    }

    private static TaoDanhGiaViewModel MapViewModel(ThongTinTaoDanhGiaDto dto) => new()
    {
        LichHenId = dto.LichHenId,
        MaLichHen = dto.MaLichHen,
        DoctorId = dto.DoctorId,
        DoctorName = dto.DoctorName,
        DoctorDegree = dto.DoctorDegree,
        DoctorAvatarUrl = dto.DoctorAvatarUrl,
        SpecialtyName = dto.SpecialtyName,
        NgayHen = dto.NgayHen,
        GioBatDau = dto.GioBatDau,
        GioKetThuc = dto.GioKetThuc
    };
}
