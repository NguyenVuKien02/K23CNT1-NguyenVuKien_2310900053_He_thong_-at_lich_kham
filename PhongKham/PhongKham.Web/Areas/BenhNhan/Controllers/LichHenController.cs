using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhongKham.Business.DTOs.LichHen;
using PhongKham.Business.Services;
using PhongKham.Common.Constants;
using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;
using PhongKham.Web.ViewModels.BenhNhan;
using PhongKham.Web.ViewModels.Public;

namespace PhongKham.Web.Areas.BenhNhan.Controllers;

[Area("BenhNhan")]
[Authorize(Roles = RoleNames.Patient)]
public class LichHenController : Controller
{
    private readonly ILichHenService _lichHenService;
    private readonly IDanhMucService _danhMucService;
    private readonly IDoctorService _doctorService;

    public LichHenController(
        ILichHenService lichHenService,
        IDanhMucService danhMucService,
        IDoctorService doctorService)
    {
        _lichHenService = lichHenService;
        _danhMucService = danhMucService;
        _doctorService = doctorService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        TrangThaiLichHen? trangThai = null,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var result = await _lichHenService.LayLichCuaBenhNhanAsync(
            userId,
            trangThai,
            page,
            PagedList<LichHenBenhNhanDto>.DefaultPageSize,
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.Error ?? "Không thể tải danh sách lịch hẹn.";
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        var items = result.Data.DanhSach.Items
            .Select(x => new LichHenItemViewModel
            {
                Id = x.Id,
                MaLichHen = x.MaLichHen,
                DoctorId = x.DoctorId,
                DoctorName = x.DoctorName,
                DoctorDegree = x.DoctorDegree,
                DoctorAvatarUrl = x.DoctorAvatarUrl,
                SpecialtyName = x.SpecialtyName,
                ConsultationFee = x.ConsultationFee,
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
                CoPhieuKham = x.CoPhieuKham,
                CoDanhGia = x.CoDanhGia,
                CoTheHuy = x.CoTheHuy,
                CoTheDoiLich = x.CoTheDoiLich
            })
            .ToList();

        var viewModel = new LichHenIndexViewModel
        {
            TrangThaiDangLoc = trangThai,
            DanhSach = new PagedList<LichHenItemViewModel>(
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
    public async Task<IActionResult> DatLich(
        int? specialtyId = null,
        int? doctorId = null,
        DateOnly? ngay = null,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var patientResult = await _lichHenService.LayThongTinBenhNhanDatLichAsync(userId, cancellationToken);
        if (!patientResult.Success || patientResult.Data is null)
        {
            TempData["Error"] = patientResult.Error ?? "Không tìm thấy hồ sơ bệnh nhân.";
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        var selectedDate = ngay.HasValue && ngay.Value >= today ? ngay.Value : today;
        int? resolvedSpecialtyId = specialtyId is > 0 ? specialtyId : null;
        int? resolvedDoctorId = doctorId is > 0 ? doctorId : null;

        if (resolvedDoctorId.HasValue)
        {
            var doctorDetail = await _doctorService.LayChiTietBacSiPublicAsync(
                resolvedDoctorId.Value,
                cancellationToken: cancellationToken);
            if (doctorDetail.Success && doctorDetail.Data is not null)
            {
                resolvedSpecialtyId = doctorDetail.Data.SpecialtyId;
            }
            else
            {
                resolvedDoctorId = null;
            }
        }

        var viewModel = new DatLichViewModel
        {
            SpecialtyId = resolvedSpecialtyId,
            DoctorId = resolvedDoctorId,
            NgayHen = selectedDate,
            NgayMacDinh = today,
            StepBanDau = resolvedSpecialtyId.HasValue ? 2 : 1,
            TenBenhNhan = patientResult.Data.FullName,
            MaBenhNhan = patientResult.Data.PatientCode,
            SoDienThoai = patientResult.Data.Phone
        };

        await NapDuLieuDatLichAsync(viewModel, cancellationToken);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DatLich(
        DatLichViewModel model,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var today = DateOnly.FromDateTime(DateTime.Today);
        model.NgayMacDinh = today;
        model.NgayHen ??= today;

        var patientResult = await _lichHenService.LayThongTinBenhNhanDatLichAsync(userId, cancellationToken);
        if (patientResult.Success && patientResult.Data is not null)
        {
            model.TenBenhNhan = patientResult.Data.FullName;
            model.MaBenhNhan = patientResult.Data.PatientCode;
            model.SoDienThoai = patientResult.Data.Phone;
        }

        if (!ModelState.IsValid)
        {
            model.StepBanDau = model.SpecialtyId is > 0 ? 2 : 1;
            await NapDuLieuDatLichAsync(model, cancellationToken);
            return View(model);
        }

        var result = await _lichHenService.DatLichAsync(
            new DatLichDto
            {
                DoctorId = model.DoctorId!.Value,
                LichLamViecId = model.LichLamViecId,
                NgayHen = model.NgayHen.Value,
                GioBatDau = model.GioBatDau!.Value,
                LyDoKham = model.LyDoKham
            },
            userId,
            cancellationToken);

        if (!result.Success)
        {
            TempData["Error"] = result.Error ?? "Không thể đặt lịch khám. Vui lòng thử lại.";
            ModelState.AddModelError(string.Empty, result.Error ?? "Không thể đặt lịch khám.");
            model.GioBatDau = null;
            model.LichLamViecId = 0;
            model.StepBanDau = model.SpecialtyId is > 0 ? 2 : 1;
            await NapDuLieuDatLichAsync(model, cancellationToken);
            return View(model);
        }

        TempData["Success"] = "Đặt lịch khám thành công! Lịch hẹn đang chờ lễ tân xác nhận.";
        return RedirectToAction(nameof(ChiTiet), new { id = result.Data });
    }

    [HttpGet]
    public async Task<IActionResult> ChiTiet(int id, CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var result = await _lichHenService.LayChiTietCuaBenhNhanAsync(id, userId, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.Error ?? "Không tìm thấy lịch hẹn.";
            return RedirectToAction(nameof(Index));
        }

        return View(MapChiTietToViewModel(result.Data));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Huy(HuyLichViewModel model, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var firstError = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m));

            TempData["Error"] = firstError ?? "Vui lòng nhập đầy đủ lý do hủy lịch hẹn.";
            return RedirectAfterCancel(model.LichHenId, model.ReturnTo);
        }

        var userId = GetCurrentUserId();
        var result = await _lichHenService.HuyLichAsync(
            model.LichHenId,
            userId,
            model.LyDoHuy,
            cancellationToken);

        if (!result.Success)
        {
            TempData["Error"] = result.Error ?? "Không thể hủy lịch hẹn.";
            return RedirectAfterCancel(model.LichHenId, model.ReturnTo);
        }

        TempData["Success"] = "Đã hủy lịch hẹn thành công.";
        return RedirectAfterCancel(model.LichHenId, model.ReturnTo);
    }

    [HttpGet]
    public async Task<IActionResult> DoiLich(int id, CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var detailResult = await _lichHenService.LayChiTietCuaBenhNhanAsync(id, userId, cancellationToken);
        if (!detailResult.Success || detailResult.Data is null)
        {
            TempData["Error"] = detailResult.Error ?? "Không tìm thấy lịch hẹn.";
            return RedirectToAction(nameof(Index));
        }

        var detail = detailResult.Data;
        if (!detail.CoTheDoiLich)
        {
            TempData["Error"] = detail.LyDoKhongTheHuy
                ?? "Lịch hẹn này hiện không thể đổi lịch.";
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        var defaultDate = detail.NgayHen >= today ? detail.NgayHen : today;

        var viewModel = new DoiLichViewModel
        {
            LichHenCuId = detail.Id,
            SpecialtyId = detail.SpecialtyId,
            DoctorId = detail.DoctorId,
            NgayHen = defaultDate,
            LyDoKham = detail.LyDoKham,
            NgayMacDinh = today,
            LichHenCu = MapChiTietToViewModel(detail)
        };

        await NapDuLieuDoiLichAsync(viewModel, cancellationToken);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DoiLich(
        DoiLichViewModel model,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var today = DateOnly.FromDateTime(DateTime.Today);
        model.NgayMacDinh = today;
        model.NgayHen ??= today;

        var detailResult = await _lichHenService.LayChiTietCuaBenhNhanAsync(
            model.LichHenCuId,
            userId,
            cancellationToken);

        if (!detailResult.Success || detailResult.Data is null)
        {
            TempData["Error"] = detailResult.Error ?? "Không tìm thấy lịch hẹn cần đổi.";
            return RedirectToAction(nameof(Index));
        }

        model.LichHenCu = MapChiTietToViewModel(detailResult.Data);

        if (!ModelState.IsValid)
        {
            await NapDuLieuDoiLichAsync(model, cancellationToken);
            return View(model);
        }

        var result = await _lichHenService.DoiLichAsync(
            new DoiLichDto
            {
                LichHenCuId = model.LichHenCuId,
                DoctorId = model.DoctorId!.Value,
                LichLamViecId = model.LichLamViecId,
                NgayHen = model.NgayHen.Value,
                GioBatDau = model.GioBatDau!.Value,
                LyDoKham = model.LyDoKham,
                LyDoDoiLich = model.LyDoDoiLich
            },
            userId,
            cancellationToken);

        if (!result.Success)
        {
            TempData["Error"] = result.Error ?? "Không thể đổi lịch hẹn. Lịch hẹn cũ vẫn được giữ nguyên.";
            ModelState.AddModelError(string.Empty, result.Error ?? "Không thể đổi lịch hẹn.");
            model.GioBatDau = null;
            model.LichLamViecId = 0;
            await NapDuLieuDoiLichAsync(model, cancellationToken);
            return View(model);
        }

        TempData["Success"] = "Đổi lịch khám thành công! Lịch hẹn mới đang chờ lễ tân xác nhận.";
        return RedirectToAction(nameof(ChiTiet), new { id = result.Data });
    }

    [HttpGet]
    public async Task<IActionResult> BacSiTheoChuyenKhoa(
        int specialtyId,
        CancellationToken cancellationToken = default)
    {
        if (specialtyId <= 0)
        {
            return Json(new
            {
                success = false,
                message = "Chuyên khoa không hợp lệ.",
                items = Array.Empty<object>()
            });
        }

        var doctors = await _doctorService.LayBacSiTheoChuyenKhoaAsync(specialtyId, cancellationToken);
        var items = doctors.Select(d =>
        {
            var card = MapDoctorCard(d);
            return new
            {
                id = card.Id,
                specialtyId = card.SpecialtyId,
                specialtyName = card.SpecialtyName,
                fullName = card.FullName,
                displayName = card.DisplayName,
                initials = card.Initials,
                degree = card.Degree,
                experienceYears = card.ExperienceYears,
                avatarUrl = card.AvatarUrl,
                consultationFee = card.ConsultationFee,
                consultationFeeFormatted = $"{card.ConsultationFee:N0} đ",
                diemDanhGiaTrungBinh = card.DiemDanhGiaTrungBinh,
                soLuotDanhGia = card.SoLuotDanhGia
            };
        });

        return Json(new
        {
            success = true,
            items
        });
    }

    [HttpGet]
    public async Task<IActionResult> KhungGioTrong(
        int doctorId,
        DateOnly? ngay = null,
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (doctorId <= 0)
        {
            return Json(new
            {
                success = false,
                message = "Vui lòng chọn bác sĩ.",
                items = Array.Empty<object>()
            });
        }

        if (!ngay.HasValue)
        {
            return Json(new
            {
                success = false,
                message = "Vui lòng chọn ngày khám hợp lệ.",
                items = Array.Empty<object>()
            });
        }

        if (ngay.Value < today)
        {
            return Json(new
            {
                success = false,
                message = "Không thể đặt lịch cho ngày trong quá khứ.",
                items = Array.Empty<object>()
            });
        }

        var slots = await _lichHenService.LayKhungGioTrongAsync(doctorId, ngay.Value, cancellationToken);
        var items = slots.Select(s => new
        {
            lichLamViecId = s.LichLamViecId,
            caLamViecId = s.CaLamViecId,
            tenCa = s.TenCa,
            gioBatDau = s.GioBatDau.ToString("HH:mm"),
            gioKetThuc = s.GioKetThuc.ToString("HH:mm"),
            khungGio = $"{s.GioBatDau:HH:mm} - {s.GioKetThuc:HH:mm}"
        });

        return Json(new
        {
            success = true,
            ngay = ngay.Value.ToString("yyyy-MM-dd"),
            ngayHienThi = $"{EnumDisplayHelper.TenThuTrongTuan(ngay.Value.DayOfWeek)}, {ngay.Value:dd/MM/yyyy}",
            items
        });
    }

    private async Task NapDuLieuDatLichAsync(DatLichViewModel model, CancellationToken cancellationToken)
    {
        var specialties = await _danhMucService.LayChuyenKhoaHoatDongAsync(cancellationToken: cancellationToken);
        model.ChuyenKhoas = specialties
            .Select(c => new ChuyenKhoaCardViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                SoBacSi = c.SoBacSi
            })
            .ToList();

        model.CacNgayGoiY = TaoDanhSachNgayGoiY(model.NgayMacDinh);

        if (model.SpecialtyId is > 0)
        {
            var doctors = await _doctorService.LayBacSiTheoChuyenKhoaAsync(
                model.SpecialtyId.Value,
                cancellationToken);
            model.BacSis = doctors.Select(MapDoctorCard).ToList();
        }

        if (model.DoctorId is > 0 && model.NgayHen.HasValue && model.NgayHen.Value >= model.NgayMacDinh)
        {
            var slots = await _lichHenService.LayKhungGioTrongAsync(
                model.DoctorId.Value,
                model.NgayHen.Value,
                cancellationToken);
            model.KhungGios = slots.Select(MapSlotOption).ToList();
        }
    }

    private async Task NapDuLieuDoiLichAsync(DoiLichViewModel model, CancellationToken cancellationToken)
    {
        var specialties = await _danhMucService.LayChuyenKhoaHoatDongAsync(cancellationToken: cancellationToken);
        model.ChuyenKhoas = specialties
            .Select(c => new ChuyenKhoaCardViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                SoBacSi = c.SoBacSi
            })
            .ToList();

        model.CacNgayGoiY = TaoDanhSachNgayGoiY(model.NgayMacDinh);

        if (model.SpecialtyId is > 0)
        {
            var doctors = await _doctorService.LayBacSiTheoChuyenKhoaAsync(
                model.SpecialtyId.Value,
                cancellationToken);
            model.BacSis = doctors.Select(MapDoctorCard).ToList();
        }

        if (model.DoctorId is > 0 && model.NgayHen.HasValue && model.NgayHen.Value >= model.NgayMacDinh)
        {
            var slots = await _lichHenService.LayKhungGioTrongAsync(
                model.DoctorId.Value,
                model.NgayHen.Value,
                cancellationToken);
            model.KhungGios = slots.Select(MapSlotOption).ToList();
        }
    }

    private IActionResult RedirectAfterCancel(int lichHenId, string? returnTo)
    {
        if (string.Equals(returnTo, nameof(ChiTiet), StringComparison.OrdinalIgnoreCase) && lichHenId > 0)
        {
            return RedirectToAction(nameof(ChiTiet), new { id = lichHenId });
        }

        return RedirectToAction(nameof(Index));
    }

    private int GetCurrentUserId()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(rawId, out var userId) ? userId : 0;
    }

    private static IReadOnlyList<NgayGoiYViewModel> TaoDanhSachNgayGoiY(DateOnly today)
    {
        var result = new List<NgayGoiYViewModel>(7);
        for (var i = 0; i < 7; i++)
        {
            var date = today.AddDays(i);
            result.Add(new NgayGoiYViewModel
            {
                Ngay = date,
                TenThu = i == 0
                    ? "Hôm nay"
                    : i == 1
                        ? "Ngày mai"
                        : EnumDisplayHelper.TenThuTrongTuan(date.DayOfWeek),
                HienThi = date.ToString("dd/MM"),
                IsToday = i == 0
            });
        }

        return result;
    }

    private static BacSiCardViewModel MapDoctorCard(Business.DTOs.Doctors.BacSiPublicDto d) => new()
    {
        Id = d.Id,
        SpecialtyId = d.SpecialtyId,
        SpecialtyName = d.SpecialtyName,
        FullName = d.FullName,
        Degree = d.Degree,
        ExperienceYears = d.ExperienceYears,
        Bio = d.Bio,
        AvatarUrl = d.AvatarUrl,
        ConsultationFee = d.ConsultationFee,
        DiemDanhGiaTrungBinh = d.DiemDanhGiaTrungBinh,
        SoLuotDanhGia = d.SoLuotDanhGia
    };

    private static KhungGioOptionViewModel MapSlotOption(KhungGioTrongDto s) => new()
    {
        LichLamViecId = s.LichLamViecId,
        CaLamViecId = s.CaLamViecId,
        TenCa = s.TenCa,
        GioBatDau = s.GioBatDau,
        GioKetThuc = s.GioKetThuc
    };

    private static LichHenChiTietViewModel MapChiTietToViewModel(LichHenChiTietBenhNhanDto dto) => new()
    {
        Id = dto.Id,
        MaLichHen = dto.MaLichHen,
        PatientCode = dto.PatientCode,
        PatientName = dto.PatientName,
        PatientPhone = dto.PatientPhone,
        DoctorId = dto.DoctorId,
        DoctorName = dto.DoctorName,
        DoctorDegree = dto.DoctorDegree,
        DoctorAvatarUrl = dto.DoctorAvatarUrl,
        SpecialtyId = dto.SpecialtyId,
        SpecialtyName = dto.SpecialtyName,
        ConsultationFee = dto.ConsultationFee,
        TenCa = dto.TenCa,
        NgayHen = dto.NgayHen,
        GioBatDau = dto.GioBatDau,
        GioKetThuc = dto.GioKetThuc,
        LyDoKham = dto.LyDoKham,
        LyDoHuy = dto.LyDoHuy,
        HinhThucDat = dto.HinhThucDat,
        TrangThai = dto.TrangThai,
        SoThuTu = dto.SoThuTu,
        NgayTao = dto.NgayTao,
        CoPhieuKham = dto.CoPhieuKham,
        PhieuKhamId = dto.PhieuKhamId,
        CoDanhGia = dto.CoDanhGia,
        DanhGiaSoSao = dto.DanhGia?.SoSao,
        DanhGiaNhanXet = dto.DanhGia?.NhanXet,
        DanhGiaNgayDanhGia = dto.DanhGia?.NgayDanhGia,
        DanhGiaHienThi = dto.DanhGia?.HienThi ?? false,
        CoTheHuy = dto.CoTheHuy,
        CoTheDoiLich = dto.CoTheDoiLich,
        LyDoKhongTheHuy = dto.LyDoKhongTheHuy,
        LichSu = dto.LichSu
            .Select(ls => new LichSuLichHenViewModel
            {
                Id = ls.Id,
                TrangThaiCu = ls.TrangThaiCu,
                TrangThaiMoi = ls.TrangThaiMoi,
                NguoiThayDoi = ls.NguoiThayDoi,
                GhiChu = ls.GhiChu,
                ThoiGian = ls.ThoiGian
            })
            .ToList()
    };
}
