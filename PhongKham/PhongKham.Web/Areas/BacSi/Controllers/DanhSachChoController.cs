using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhongKham.Business.Services;
using PhongKham.Common.Constants;
using PhongKham.Web.ViewModels.BacSi;

namespace PhongKham.Web.Areas.BacSi.Controllers;

[Area("BacSi")]
[Authorize(Roles = RoleNames.Doctor)]
public class DanhSachChoController : Controller
{
    private readonly IPhieuKhamService _phieuKhamService;

    public DanhSachChoController(IPhieuKhamService phieuKhamService)
    {
        _phieuKhamService = phieuKhamService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var userId = BacSiControllerHelper.GetCurrentUserId(User);
        var doctorResult = await _phieuKhamService.LayDoctorIdTheoUserIdAsync(userId, cancellationToken);
        if (!doctorResult.Success)
        {
            TempData["Error"] = doctorResult.Error ?? "Không tìm thấy hồ sơ bác sĩ.";
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        var listResult = await _phieuKhamService.LayDanhSachChoHomNayAsync(
            doctorResult.Data,
            today,
            cancellationToken);

        if (!listResult.Success || listResult.Data is null)
        {
            TempData["Error"] = listResult.Error ?? "Không thể tải danh sách chờ hôm nay.";
            return View(new DanhSachChoIndexViewModel { NgayHienTai = today });
        }

        var dto = listResult.Data;
        var viewModel = new DanhSachChoIndexViewModel
        {
            DoctorName = dto.DoctorName,
            SpecialtyName = dto.SpecialtyName,
            NgayHienTai = dto.Ngay,
            DanhSachCho = dto.DanhSachCho.Select(BacSiControllerHelper.MapDanhSachChoItem).ToList(),
            DanhSachDangKham = dto.DanhSachDangKham.Select(BacSiControllerHelper.MapDanhSachChoItem).ToList()
        };

        return View(viewModel);
    }
}
