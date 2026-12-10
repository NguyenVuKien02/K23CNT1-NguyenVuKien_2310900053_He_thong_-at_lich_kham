using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using PhongKham.Business.DTOs.ThongBao;
using PhongKham.Business.Services;
using PhongKham.Common.Helpers;
using PhongKham.Web.ViewModels.Shared;

namespace PhongKham.Web.Controllers;

public abstract class ThongBaoAreaControllerBase : Controller
{
    private readonly IThongBaoService _thongBaoService;

    protected ThongBaoAreaControllerBase(IThongBaoService thongBaoService)
    {
        _thongBaoService = thongBaoService;
    }

    protected abstract string AreaName { get; }

    [HttpGet]
    public async Task<IActionResult> Index(
        bool chiChuaDoc = false,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var data = await _thongBaoService.LayThongBaoPhanTrangAsync(
            userId,
            chiChuaDoc,
            page,
            PagedList<ThongBaoDto>.DefaultPageSize,
            cancellationToken);

        var items = data.DanhSach.Items
            .Select(tb => new ThongBaoItemViewModel
            {
                Id = tb.Id,
                LichHenId = tb.LichHenId,
                TieuDe = tb.TieuDe,
                NoiDung = tb.NoiDung,
                LoaiThongBao = tb.LoaiThongBao,
                DaDoc = tb.DaDoc,
                NgayTao = tb.NgayTao
            })
            .ToList();

        var viewModel = new ThongBaoIndexViewModel
        {
            AreaName = AreaName,
            ChiChuaDoc = chiChuaDoc,
            SoChuaDoc = data.SoChuaDoc,
            TongTatCa = data.TongTatCa,
            DanhSach = new PagedList<ThongBaoItemViewModel>(
                items,
                data.DanhSach.TotalCount,
                data.DanhSach.PageIndex,
                data.DanhSach.PageSize)
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DanhDauDaDoc(
        int id,
        bool chiChuaDoc = false,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var result = await _thongBaoService.DanhDauDaDocAsync(id, userId, cancellationToken);
        if (!result.Success)
        {
            TempData["Error"] = result.Error ?? "Không thể đánh dấu đã đọc thông báo.";
        }
        else
        {
            TempData["Success"] = "Đã đánh dấu thông báo là đã đọc.";
        }

        return RedirectToAction(nameof(Index), new { area = AreaName, chiChuaDoc, page });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DanhDauTatCaDaDoc(
        bool chiChuaDoc = false,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var result = await _thongBaoService.DanhDauTatCaDaDocAsync(userId, cancellationToken);
        if (!result.Success)
        {
            TempData["Error"] = result.Error ?? "Không thể đánh dấu tất cả thông báo là đã đọc.";
        }
        else if (result.Data > 0)
        {
            TempData["Success"] = $"Đã đánh dấu {result.Data} thông báo là đã đọc.";
        }
        else
        {
            TempData["Success"] = "Tất cả thông báo đã được đọc.";
        }

        return RedirectToAction(nameof(Index), new { area = AreaName, chiChuaDoc, page });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DocVaMoLichHen(
        int id,
        int lichHenId,
        CancellationToken cancellationToken = default)
    {
        if (AreaName is not ("BenhNhan" or "LeTan") || lichHenId <= 0)
        {
            return RedirectToAction(nameof(Index), new { area = AreaName });
        }

        var userId = GetCurrentUserId();
        await _thongBaoService.DanhDauDaDocAsync(id, userId, cancellationToken);

        return RedirectToAction("ChiTiet", "LichHen", new { area = AreaName, id = lichHenId });
    }

    private int GetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(raw, out var userId) ? userId : 0;
    }
}
