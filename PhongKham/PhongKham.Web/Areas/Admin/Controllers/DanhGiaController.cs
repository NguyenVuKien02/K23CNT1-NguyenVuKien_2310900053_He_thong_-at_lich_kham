using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PhongKham.Business.DTOs.DanhGia;
using PhongKham.Business.Services;
using PhongKham.Common.Constants;
using PhongKham.Common.Helpers;
using PhongKham.Web.ViewModels.Admin;

namespace PhongKham.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleNames.Admin)]
public class DanhGiaController : Controller
{
    private readonly IDanhGiaService _danhGiaService;
    private readonly ILichLamViecService _lichLamViecService;

    public DanhGiaController(
        IDanhGiaService danhGiaService,
        ILichLamViecService lichLamViecService)
    {
        _danhGiaService = danhGiaService;
        _lichLamViecService = lichLamViecService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? tuKhoa = null,
        int? doctorId = null,
        int? soSao = null,
        bool? hienThi = null,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var result = await _danhGiaService.TimKiemDanhGiaAdminAsync(
            new DanhGiaAdminFilterDto
            {
                TuKhoa = tuKhoa,
                DoctorId = doctorId,
                SoSao = soSao,
                HienThi = hienThi,
                Page = page,
                PageSize = PagedList<DanhGiaAdminDto>.DefaultPageSize
            },
            cancellationToken);

        var doctors = await _lichLamViecService.LayDanhSachBacSiLuaChonAsync(
            chiHoatDong: false,
            cancellationToken);

        var items = result.DanhSach.Items
            .Select(dg => new DanhGiaAdminItemViewModel
            {
                Id = dg.Id,
                LichHenId = dg.LichHenId,
                MaLichHen = dg.MaLichHen,
                NgayHen = dg.NgayHen,
                PatientId = dg.PatientId,
                PatientCode = dg.PatientCode,
                PatientName = dg.PatientName,
                DoctorId = dg.DoctorId,
                DoctorName = dg.DoctorName,
                DoctorDegree = dg.DoctorDegree,
                SpecialtyName = dg.SpecialtyName,
                SoSao = dg.SoSao,
                NhanXet = dg.NhanXet,
                NgayDanhGia = dg.NgayDanhGia,
                HienThi = dg.HienThi
            })
            .ToList();

        var viewModel = new DanhGiaAdminIndexViewModel
        {
            TuKhoa = tuKhoa?.Trim(),
            DoctorId = doctorId,
            SoSao = soSao,
            HienThi = hienThi,
            TongTatCa = result.TongTatCa,
            TongHienThi = result.TongHienThi,
            TongAn = result.TongAn,
            BacSiOptions = doctors
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = $"{d.FullName} ({d.SpecialtyName})",
                    Selected = doctorId == d.Id
                })
                .ToList(),
            DanhSach = new PagedList<DanhGiaAdminItemViewModel>(
                items,
                result.DanhSach.TotalCount,
                result.DanhSach.PageIndex,
                result.DanhSach.PageSize)
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DoiTrangThai(
        int id,
        bool hienThi,
        string? tuKhoa = null,
        int? doctorId = null,
        int? soSao = null,
        bool? hienThiLoc = null,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var result = await _danhGiaService.DoiTrangThaiHienThiAsync(id, hienThi, cancellationToken);
        if (!result.Success)
        {
            TempData["Error"] = result.Error ?? "Không thể cập nhật trạng thái hiển thị của đánh giá.";
        }
        else
        {
            TempData["Success"] = hienThi
                ? "Đã hiển thị đánh giá trên trang bác sĩ."
                : "Đã ẩn đánh giá khỏi trang bác sĩ.";
        }

        return RedirectToAction(nameof(Index), new
        {
            area = "Admin",
            tuKhoa,
            doctorId,
            soSao,
            hienThi = hienThiLoc,
            page
        });
    }
}
