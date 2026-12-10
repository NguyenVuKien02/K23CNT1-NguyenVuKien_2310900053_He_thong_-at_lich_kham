using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhongKham.Business.DTOs.HoaDon;
using PhongKham.Business.Services;
using PhongKham.Common.Constants;
using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;
using PhongKham.Web.ViewModels.BenhNhan;

namespace PhongKham.Web.Areas.BenhNhan.Controllers;

[Area("BenhNhan")]
[Authorize(Roles = RoleNames.Patient)]
public class HoaDonController : Controller
{
    private readonly IHoaDonService _hoaDonService;

    public HoaDonController(IHoaDonService hoaDonService)
    {
        _hoaDonService = hoaDonService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        TrangThaiHoaDon? trangThai = null,
        DateOnly? tuNgay = null,
        DateOnly? denNgay = null,
        string? tuKhoa = null,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var result = await _hoaDonService.LayDanhSachCuaBenhNhanAsync(
            userId,
            new HoaDonFilterDto
            {
                TrangThai = trangThai,
                TuNgay = tuNgay,
                DenNgay = denNgay,
                TuKhoa = tuKhoa,
                Page = page,
                PageSize = PagedList<HoaDonListItemDto>.DefaultPageSize
            },
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.Error ?? "Không thể tải danh sách hóa đơn.";
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        var items = result.Data.DanhSach.Items
            .Select(hd => new HoaDonBenhNhanItemViewModel
            {
                Id = hd.Id,
                MaHoaDon = hd.MaHoaDon,
                PhieuKhamId = hd.PhieuKhamId,
                MaPhieuKham = hd.MaPhieuKham,
                DoctorName = hd.DoctorName,
                SpecialtyName = hd.SpecialtyName,
                TongTien = hd.TongTien,
                GiamGia = hd.GiamGia,
                ThanhTien = hd.ThanhTien,
                TrangThai = hd.TrangThai,
                PhuongThucThanhToan = hd.PhuongThucThanhToan,
                NgayLap = hd.NgayLap,
                NgayThanhToan = hd.NgayThanhToan,
                SoMuc = hd.SoMuc
            })
            .ToList();

        var viewModel = new HoaDonBenhNhanIndexViewModel
        {
            TrangThai = trangThai,
            TuNgay = tuNgay,
            DenNgay = denNgay,
            TuKhoa = tuKhoa?.Trim(),
            DanhSach = new PagedList<HoaDonBenhNhanItemViewModel>(
                items,
                result.Data.DanhSach.TotalCount,
                result.Data.DanhSach.PageIndex,
                result.Data.DanhSach.PageSize),
            DemTheoTrangThai = result.Data.DemTheoTrangThai,
            TongTatCa = result.Data.TongTatCa
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> ChiTiet(int id, CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var result = await _hoaDonService.LayChiTietCuaBenhNhanAsync(id, userId, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.Error ?? "Không tìm thấy hóa đơn hoặc bạn không có quyền truy cập.";
            return RedirectToAction(nameof(Index));
        }

        return View(MapChiTiet(result.Data));
    }

    [HttpGet]
    public async Task<IActionResult> InHoaDon(int id, CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var result = await _hoaDonService.LayChiTietCuaBenhNhanAsync(id, userId, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.Error ?? "Không tìm thấy hóa đơn hoặc bạn không có quyền truy cập.";
            return RedirectToAction(nameof(Index));
        }

        return View(MapChiTiet(result.Data));
    }

    private int GetCurrentUserId()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(rawId, out var userId) ? userId : 0;
    }

    private static HoaDonBenhNhanChiTietViewModel MapChiTiet(HoaDonChiTietDto d) => new()
    {
        Id = d.Id,
        MaHoaDon = d.MaHoaDon,
        PhieuKhamId = d.PhieuKhamId,
        MaPhieuKham = d.MaPhieuKham,
        NgayKham = d.NgayKham,
        ChanDoan = d.ChanDoan,
        LichHenId = d.LichHenId,
        MaLichHen = d.MaLichHen,
        PatientCode = d.PatientCode,
        PatientName = d.PatientName,
        PatientDateOfBirth = d.PatientDateOfBirth,
        PatientGender = d.PatientGender,
        PatientPhone = d.PatientPhone,
        PatientAddress = d.PatientAddress,
        DoctorName = d.DoctorName,
        DoctorDegree = d.DoctorDegree,
        SpecialtyName = d.SpecialtyName,
        NguoiLapName = d.NguoiLapName,
        TongTien = d.TongTien,
        GiamGia = d.GiamGia,
        ThanhTien = d.ThanhTien,
        PhuongThucThanhToan = d.PhuongThucThanhToan,
        TrangThai = d.TrangThai,
        NgayLap = d.NgayLap,
        NgayThanhToan = d.NgayThanhToan,
        ChiTiet = d.ChiTiet
            .Select(ct => new HoaDonBenhNhanChiTietItemViewModel
            {
                Id = ct.Id,
                LoaiMuc = ct.LoaiMuc,
                TenMuc = ct.TenMuc,
                SoLuong = ct.SoLuong,
                DonGia = ct.DonGia,
                ThanhTien = ct.ThanhTien
            })
            .ToList()
    };
}
