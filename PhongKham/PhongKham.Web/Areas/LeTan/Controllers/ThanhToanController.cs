using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhongKham.Business.DTOs.HoaDon;
using PhongKham.Business.Services;
using PhongKham.Common.Constants;
using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;
using PhongKham.Web.ViewModels.LeTan;

namespace PhongKham.Web.Areas.LeTan.Controllers;

[Area("LeTan")]
[Authorize(Roles = RoleNames.Receptionist)]
public class ThanhToanController : Controller
{
    private readonly IHoaDonService _hoaDonService;

    public ThanhToanController(IHoaDonService hoaDonService)
    {
        _hoaDonService = hoaDonService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        TrangThaiHoaDon? trangThai = null,
        bool tatCa = false,
        DateOnly? tuNgay = null,
        DateOnly? denNgay = null,
        string? tuKhoa = null,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var effectiveTrangThai = tatCa ? (TrangThaiHoaDon?)null : (trangThai ?? TrangThaiHoaDon.ChuaThanhToan);

        var result = await _hoaDonService.TimKiemAsync(
            new HoaDonFilterDto
            {
                TrangThai = effectiveTrangThai,
                TuNgay = tuNgay,
                DenNgay = denNgay,
                TuKhoa = tuKhoa,
                Page = page,
                PageSize = PagedList<HoaDonListItemDto>.DefaultPageSize
            },
            cancellationToken);

        var items = result.DanhSach.Items
            .Select(hd => new HoaDonLeTanItemViewModel
            {
                Id = hd.Id,
                MaHoaDon = hd.MaHoaDon,
                PhieuKhamId = hd.PhieuKhamId,
                MaPhieuKham = hd.MaPhieuKham,
                PatientId = hd.PatientId,
                PatientCode = hd.PatientCode,
                PatientName = hd.PatientName,
                PatientPhone = hd.PatientPhone,
                DoctorName = hd.DoctorName,
                SpecialtyName = hd.SpecialtyName,
                TongTien = hd.TongTien,
                GiamGia = hd.GiamGia,
                ThanhTien = hd.ThanhTien,
                TrangThai = hd.TrangThai,
                PhuongThucThanhToan = hd.PhuongThucThanhToan,
                NgayLap = hd.NgayLap,
                NgayThanhToan = hd.NgayThanhToan,
                NguoiLapName = hd.NguoiLapName,
                SoMuc = hd.SoMuc
            })
            .ToList();

        var viewModel = new HoaDonLeTanIndexViewModel
        {
            TrangThai = effectiveTrangThai,
            HienThiTatCa = tatCa,
            TuNgay = tuNgay,
            DenNgay = denNgay,
            TuKhoa = tuKhoa?.Trim(),
            DanhSach = new PagedList<HoaDonLeTanItemViewModel>(
                items,
                result.DanhSach.TotalCount,
                result.DanhSach.PageIndex,
                result.DanhSach.PageSize),
            DemTheoTrangThai = result.DemTheoTrangThai,
            TongTatCa = result.TongTatCa
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> ChiTiet(int id, CancellationToken cancellationToken = default)
    {
        var result = await _hoaDonService.LayChiTietAsync(id, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.Error ?? "Không tìm thấy hóa đơn.";
            return RedirectToAction(nameof(Index));
        }

        return View(MapChiTiet(result.Data));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApDungGiamGia(
        int id,
        ApDungGiamGiaFormViewModel form,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var detailResult = await _hoaDonService.LayChiTietAsync(id, cancellationToken);
            if (!detailResult.Success || detailResult.Data is null)
            {
                TempData["Error"] = detailResult.Error ?? "Không tìm thấy hóa đơn.";
                return RedirectToAction(nameof(Index));
            }

            var vm = MapChiTiet(detailResult.Data);
            vm.GiamGiaInput = form.GiamGiaInput;
            return View(nameof(ChiTiet), vm);
        }

        var result = await _hoaDonService.ApDungGiamGiaAsync(id, form.GiamGiaInput, cancellationToken);
        if (!result.Success)
        {
            var detailResult = await _hoaDonService.LayChiTietAsync(id, cancellationToken);
            if (!detailResult.Success || detailResult.Data is null)
            {
                TempData["Error"] = result.Error ?? "Không thể áp dụng giảm giá.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(nameof(HoaDonLeTanChiTietViewModel.GiamGiaInput), result.Error!);
            var vm = MapChiTiet(detailResult.Data);
            vm.GiamGiaInput = form.GiamGiaInput;
            return View(nameof(ChiTiet), vm);
        }

        TempData["Success"] = $"Đã áp dụng giảm giá {form.GiamGiaInput:N0} đ cho hóa đơn.";
        return RedirectToAction(nameof(ChiTiet), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThanhToan(
        int id,
        ThanhToanFormViewModel form,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var detailResult = await _hoaDonService.LayChiTietAsync(id, cancellationToken);
            if (!detailResult.Success || detailResult.Data is null)
            {
                TempData["Error"] = detailResult.Error ?? "Không tìm thấy hóa đơn.";
                return RedirectToAction(nameof(Index));
            }

            var vm = MapChiTiet(detailResult.Data);
            if (form.GiamGiaInput.HasValue)
            {
                vm.GiamGiaInput = form.GiamGiaInput.Value;
            }
            vm.PhuongThucThanhToanInput = form.PhuongThucThanhToanInput;
            return View(nameof(ChiTiet), vm);
        }

        var userId = LeTanControllerHelper.GetCurrentUserId(User);
        var staffResult = await _hoaDonService.LayStaffIdTheoUserIdAsync(userId, cancellationToken);
        if (!staffResult.Success)
        {
            TempData["Error"] = staffResult.Error ?? "Không xác định được thông tin nhân viên lễ tân.";
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        var currentDetailResult = await _hoaDonService.LayChiTietAsync(id, cancellationToken);
        if (!currentDetailResult.Success || currentDetailResult.Data is null)
        {
            TempData["Error"] = currentDetailResult.Error ?? "Không tìm thấy hóa đơn.";
            return RedirectToAction(nameof(Index));
        }

        if (currentDetailResult.Data.TrangThai == TrangThaiHoaDon.DaThanhToan)
        {
            TempData["Error"] = "Hóa đơn này đã được thanh toán, không thể thanh toán hai lần.";
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        if (currentDetailResult.Data.TrangThai == TrangThaiHoaDon.DaHuy)
        {
            TempData["Error"] = "Hóa đơn đã bị hủy, không thể thanh toán.";
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        if (form.GiamGiaInput.HasValue && form.GiamGiaInput.Value != currentDetailResult.Data.GiamGia)
        {
            var discountResult = await _hoaDonService.ApDungGiamGiaAsync(id, form.GiamGiaInput.Value, cancellationToken);
            if (!discountResult.Success)
            {
                ModelState.AddModelError(nameof(HoaDonLeTanChiTietViewModel.GiamGiaInput), discountResult.Error!);
                var vm = MapChiTiet(currentDetailResult.Data);
                vm.GiamGiaInput = form.GiamGiaInput.Value;
                vm.PhuongThucThanhToanInput = form.PhuongThucThanhToanInput;
                return View(nameof(ChiTiet), vm);
            }
        }

        var payResult = await _hoaDonService.ThanhToanAsync(
            id,
            form.PhuongThucThanhToanInput!.Value,
            staffResult.Data,
            cancellationToken);

        if (!payResult.Success)
        {
            TempData["Error"] = payResult.Error ?? "Không thể xác nhận thanh toán.";
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        TempData["Success"] = "Xác nhận thu tiền hóa đơn thành công!";
        return RedirectToAction(nameof(ChiTiet), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Huy(
        int id,
        string? returnTo = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _hoaDonService.HuyHoaDonAsync(id, null, cancellationToken);
        if (result.Success)
        {
            TempData["Success"] = "Đã hủy hóa đơn thành công.";
        }
        else
        {
            TempData["Error"] = result.Error ?? "Không thể hủy hóa đơn.";
        }

        if (string.Equals(returnTo, "ChiTiet", StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> InHoaDon(int id, CancellationToken cancellationToken = default)
    {
        var result = await _hoaDonService.LayChiTietAsync(id, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.Error ?? "Không tìm thấy hóa đơn.";
            return RedirectToAction(nameof(Index));
        }

        return View(MapChiTiet(result.Data));
    }

    private static HoaDonLeTanChiTietViewModel MapChiTiet(HoaDonChiTietDto d) => new()
    {
        Id = d.Id,
        MaHoaDon = d.MaHoaDon,
        PhieuKhamId = d.PhieuKhamId,
        MaPhieuKham = d.MaPhieuKham,
        NgayKham = d.NgayKham,
        ChanDoan = d.ChanDoan,
        LichHenId = d.LichHenId,
        MaLichHen = d.MaLichHen,
        PatientId = d.PatientId,
        PatientCode = d.PatientCode,
        PatientName = d.PatientName,
        PatientDateOfBirth = d.PatientDateOfBirth,
        PatientGender = d.PatientGender,
        PatientPhone = d.PatientPhone,
        PatientAddress = d.PatientAddress,
        PatientIdentityNumber = d.PatientIdentityNumber,
        DoctorName = d.DoctorName,
        DoctorDegree = d.DoctorDegree,
        SpecialtyName = d.SpecialtyName,
        NguoiLapId = d.NguoiLapId,
        NguoiLapName = d.NguoiLapName,
        TongTien = d.TongTien,
        GiamGia = d.GiamGia,
        ThanhTien = d.ThanhTien,
        PhuongThucThanhToan = d.PhuongThucThanhToan,
        TrangThai = d.TrangThai,
        NgayLap = d.NgayLap,
        NgayThanhToan = d.NgayThanhToan,
        GiamGiaInput = d.GiamGia,
        PhuongThucThanhToanInput = d.PhuongThucThanhToan,
        ChiTiet = d.ChiTiet
            .Select(ct => new ChiTietHoaDonItemViewModel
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
