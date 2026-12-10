using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhongKham.Business.Services;
using PhongKham.Common.Constants;

namespace PhongKham.Web.Controllers;

[Authorize]
public class ThongBaoController : Controller
{
    private readonly IThongBaoService _thongBaoService;

    public ThongBaoController(IThongBaoService thongBaoService)
    {
        _thongBaoService = thongBaoService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        if (User.IsInRole(RoleNames.Patient))
        {
            return RedirectToAction("Index", "ThongBao", new { area = "BenhNhan" });
        }
        if (User.IsInRole(RoleNames.Receptionist))
        {
            return RedirectToAction("Index", "ThongBao", new { area = "LeTan" });
        }
        if (User.IsInRole(RoleNames.Doctor))
        {
            return RedirectToAction("Index", "ThongBao", new { area = "BacSi" });
        }
        if (User.IsInRole(RoleNames.Admin))
        {
            return RedirectToAction("Index", "ThongBao", new { area = "Admin" });
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> SoChuaDoc(CancellationToken cancellationToken = default)
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(rawId, out var userId) || userId <= 0)
        {
            return Json(new { success = false, count = 0 });
        }

        var count = await _thongBaoService.DemChuaDocAsync(userId, cancellationToken);
        return Json(new { success = true, count });
    }
}
