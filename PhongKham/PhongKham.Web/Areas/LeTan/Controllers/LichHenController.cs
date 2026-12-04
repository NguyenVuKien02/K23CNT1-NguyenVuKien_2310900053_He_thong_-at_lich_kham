using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PhongKham.Business.DTOs.LichHen;
using PhongKham.Business.Services;
using PhongKham.Common.Constants;
using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;
using PhongKham.Web.ViewModels.BenhNhan;
using PhongKham.Web.ViewModels.LeTan;

namespace PhongKham.Web.Areas.LeTan.Controllers;

[Area("LeTan")]
[Authorize(Roles = RoleNames.Receptionist)]
public class LichHenController : Controller
{
    private readonly ILichHenService _lichHenService;
    private readonly ILichLamViecService _lichLamViecService;
    private readonly IDanhMucService _danhMucService;
    private readonly IDoctorService _doctorService;
    private readonly IPatientService _patientService;

    public LichHenController(
        ILichHenService lichHenService,
        ILichLamViecService lichLamViecService,
        IDanhMucService danhMucService,
        IDoctorService doctorService,
        IPatientService patientService)
    {
        _lichHenService = lichHenService;
        _lichLamViecService = lichLamViecService;
        _danhMucService = danhMucService;
        _doctorService = doctorService;
        _patientService = patientService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        DateOnly? ngayHen = null,
        int? doctorId = null,
        TrangThaiLichHen? trangThai = null,
        string? tuKhoa = null,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var result = await _lichHenService.TimKiemAsync(
            new LichHenFilterDto
            {
                NgayHen = ngayHen,
                DoctorId = doctorId,
                TrangThai = trangThai,
                TuKhoa = tuKhoa
            },
            page,
            PagedList<LichHenLeTanDto>.DefaultPageSize,
            cancellationToken);

        var items = result.DanhSach.Items
            .Select(LeTanControllerHelper.MapLichHenItem)
            .ToList();

        var viewModel = new LichHenLeTanIndexViewModel
        {
            NgayHen = ngayHen,
            DoctorId = doctorId,
            TrangThai = trangThai,
            TuKhoa = tuKhoa?.Trim(),
            NgayHomNay = DateOnly.FromDateTime(DateTime.Today),
            BacSiOptions = await LeTanControllerHelper.LayBacSiOptionsAsync(
                _lichLamViecService,
                doctorId,
                chiHoatDong: false,
                cancellationToken),
            DanhSach = new PagedList<LichHenLeTanItemViewModel>(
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
        var result = await _lichHenService.LayChiTietLeTanAsync(id, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.Error ?? "Không tìm thấy lịch hẹn.";
            return RedirectToAction(nameof(Index));
        }

        var d = result.Data;
        var viewModel = new LichHenLeTanChiTietViewModel
        {
            Id = d.Id,
            MaLichHen = d.MaLichHen,
            PatientId = d.PatientId,
            PatientCode = d.PatientCode,
            PatientName = d.PatientName,
            PatientDateOfBirth = d.PatientDateOfBirth,
            PatientGender = d.PatientGender,
            PatientPhone = d.PatientPhone,
            PatientEmail = d.PatientEmail,
            PatientAddress = d.PatientAddress,
            PatientIdentityNumber = d.PatientIdentityNumber,
            MaHoSo = d.MaHoSo,
            PatientHasAccount = d.PatientHasAccount,
            DoctorId = d.DoctorId,
            DoctorName = d.DoctorName,
            DoctorDegree = d.DoctorDegree,
            SpecialtyName = d.SpecialtyName,
            ConsultationFee = d.ConsultationFee,
            TenCa = d.TenCa,
            NgayHen = d.NgayHen,
            GioBatDau = d.GioBatDau,
            GioKetThuc = d.GioKetThuc,
            LyDoKham = d.LyDoKham,
            LyDoHuy = d.LyDoHuy,
            HinhThucDat = d.HinhThucDat,
            TrangThai = d.TrangThai,
            SoThuTu = d.SoThuTu,
            NgayTao = d.NgayTao,
            CoTheXacNhan = d.CoTheXacNhan,
            CoTheTuChoi = d.CoTheTuChoi,
            CoTheCheckIn = d.CoTheCheckIn,
            CoTheDanhDauVangMat = d.CoTheDanhDauVangMat,
            LichSu = d.LichSu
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

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> TaoTrucTiep(
        int? patientId = null,
        int? specialtyId = null,
        int? doctorId = null,
        DateOnly? ngay = null,
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var selectedDate = ngay.HasValue && ngay.Value >= today ? ngay.Value : today;

        var viewModel = new TaoLichTrucTiepViewModel
        {
            SpecialtyId = specialtyId is > 0 ? specialtyId : null,
            DoctorId = doctorId is > 0 ? doctorId : null,
            NgayHen = selectedDate,
            NgayMacDinh = today,
            CheckInNgay = selectedDate == today
        };

        if (patientId is > 0)
        {
            var patientResult = await _patientService.LayBenhNhanTheoIdAsync(patientId.Value, cancellationToken);
            if (patientResult.Success && patientResult.Data is not null)
            {
                viewModel.SuDungBenhNhanCoSan = true;
                viewModel.PatientId = patientResult.Data.Id;
                viewModel.SelectedPatientCode = patientResult.Data.PatientCode;
                viewModel.SelectedPatientName = patientResult.Data.FullName;
                viewModel.SelectedPatientPhone = patientResult.Data.Phone;
                viewModel.SelectedPatientIdentity = patientResult.Data.IdentityNumber;
            }
        }

        await NapDuLieuTaoTrucTiepAsync(viewModel, cancellationToken);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TaoTrucTiep(
        TaoLichTrucTiepViewModel model,
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        model.NgayMacDinh = today;
        model.NgayHen ??= today;

        if (model.SuDungBenhNhanCoSan && model.PatientId is > 0)
        {
            var patientResult = await _patientService.LayBenhNhanTheoIdAsync(model.PatientId.Value, cancellationToken);
            if (patientResult.Success && patientResult.Data is not null)
            {
                model.SelectedPatientCode = patientResult.Data.PatientCode;
                model.SelectedPatientName = patientResult.Data.FullName;
                model.SelectedPatientPhone = patientResult.Data.Phone;
                model.SelectedPatientIdentity = patientResult.Data.IdentityNumber;
            }
        }

        if (!ModelState.IsValid)
        {
            await NapDuLieuTaoTrucTiepAsync(model, cancellationToken);
            return View(model);
        }

        var userId = LeTanControllerHelper.GetCurrentUserId(User);
        var result = await _lichHenService.DatLichTrucTiepAsync(
            new DatLichTrucTiepDto
            {
                PatientId = model.SuDungBenhNhanCoSan ? model.PatientId : null,
                FullName = model.FullName,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Phone = model.Phone,
                Email = model.Email,
                Address = model.Address,
                IdentityNumber = model.IdentityNumber,
                DoctorId = model.DoctorId!.Value,
                LichLamViecId = model.LichLamViecId,
                NgayHen = model.NgayHen.Value,
                GioBatDau = model.GioBatDau!.Value,
                LyDoKham = model.LyDoKham,
                CheckInNgay = model.CheckInNgay && model.NgayHen.Value == today
            },
            userId,
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.Error ?? "Không thể tạo lịch hẹn trực tiếp.";
            ModelState.AddModelError(string.Empty, result.Error ?? "Không thể tạo lịch hẹn trực tiếp.");
            model.GioBatDau = null;
            model.LichLamViecId = 0;
            await NapDuLieuTaoTrucTiepAsync(model, cancellationToken);
            return View(model);
        }

        TempData["Success"] = result.Data.SoThuTu.HasValue
            ? $"Tạo lịch trực tiếp và check-in thành công ({result.Data.MaLichHen})! Số thứ tự: #{result.Data.SoThuTu}."
            : $"Tạo lịch hẹn trực tiếp thành công ({result.Data.MaLichHen}).";

        return RedirectToAction(nameof(ChiTiet), new { id = result.Data.LichHenId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> XacNhan(
        int id,
        string? returnTo = null,
        DateOnly? filterNgayHen = null,
        int? filterDoctorId = null,
        TrangThaiLichHen? filterTrangThai = null,
        string? filterTuKhoa = null,
        int filterPage = 1,
        CancellationToken cancellationToken = default)
    {
        var userId = LeTanControllerHelper.GetCurrentUserId(User);
        var result = await _lichHenService.XacNhanAsync(id, userId, cancellationToken);

        TempData[result.Success ? "Success" : "Error"] = result.Success
            ? "Đã xác nhận lịch hẹn thành công."
            : result.Error ?? "Không thể xác nhận lịch hẹn.";

        return RedirectBack(id, returnTo, filterNgayHen, filterDoctorId, filterTrangThai, filterTuKhoa, filterPage);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TuChoi(
        TuChoiLichHenViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            var firstError = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m));

            TempData["Error"] = firstError ?? "Vui lòng nhập lý do từ chối lịch hẹn.";
            return RedirectBack(
                model.LichHenId,
                model.ReturnTo,
                model.FilterNgayHen,
                model.FilterDoctorId,
                model.FilterTrangThai,
                model.FilterTuKhoa,
                model.FilterPage);
        }

        var userId = LeTanControllerHelper.GetCurrentUserId(User);
        var result = await _lichHenService.TuChoiAsync(model.LichHenId, userId, model.LyDoHuy, cancellationToken);

        TempData[result.Success ? "Success" : "Error"] = result.Success
            ? "Đã từ chối lịch hẹn."
            : result.Error ?? "Không thể từ chối lịch hẹn.";

        return RedirectBack(
            model.LichHenId,
            model.ReturnTo,
            model.FilterNgayHen,
            model.FilterDoctorId,
            model.FilterTrangThai,
            model.FilterTuKhoa,
            model.FilterPage);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckIn(
        int id,
        string? returnTo = null,
        DateOnly? filterNgayHen = null,
        int? filterDoctorId = null,
        TrangThaiLichHen? filterTrangThai = null,
        string? filterTuKhoa = null,
        int filterPage = 1,
        CancellationToken cancellationToken = default)
    {
        var userId = LeTanControllerHelper.GetCurrentUserId(User);
        var result = await _lichHenService.CheckInAsync(id, userId, cancellationToken);

        TempData[result.Success ? "Success" : "Error"] = result.Success
            ? $"Check-in thành công! Số thứ tự khám: #{result.Data}"
            : result.Error ?? "Không thể check-in lịch hẹn.";

        return RedirectBack(id, returnTo, filterNgayHen, filterDoctorId, filterTrangThai, filterTuKhoa, filterPage);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VangMat(
        int id,
        string? returnTo = null,
        DateOnly? filterNgayHen = null,
        int? filterDoctorId = null,
        TrangThaiLichHen? filterTrangThai = null,
        string? filterTuKhoa = null,
        int filterPage = 1,
        CancellationToken cancellationToken = default)
    {
        var userId = LeTanControllerHelper.GetCurrentUserId(User);
        var result = await _lichHenService.DanhDauVangMatAsync(id, userId, cancellationToken);

        TempData[result.Success ? "Success" : "Error"] = result.Success
            ? "Đã đánh dấu vắng mặt cho lịch hẹn."
            : result.Error ?? "Không thể đánh dấu vắng mặt.";

        return RedirectBack(id, returnTo, filterNgayHen, filterDoctorId, filterTrangThai, filterTuKhoa, filterPage);
    }

    [HttpGet]
    public async Task<IActionResult> TimBenhNhan(
        string? tuKhoa,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(tuKhoa))
        {
            return Json(new { success = true, items = Array.Empty<object>() });
        }

        var patients = await _patientService.TimNhanhBenhNhanAsync(tuKhoa, 10, cancellationToken);
        var items = patients.Select(p => new
        {
            id = p.Id,
            patientCode = p.PatientCode,
            maHoSo = p.MaHoSo,
            fullName = p.FullName,
            dateOfBirth = p.DateOfBirth?.ToString("dd/MM/yyyy"),
            gender = EnumDisplayHelper.TenGioiTinh(p.Gender),
            phone = p.Phone,
            identityNumber = p.IdentityNumber,
            address = p.Address,
            coTaiKhoan = p.CoTaiKhoan
        });

        return Json(new { success = true, items });
    }

    [HttpGet]
    public async Task<IActionResult> BacSiTheoChuyenKhoa(
        int? specialtyId = null,
        CancellationToken cancellationToken = default)
    {
        if (specialtyId is > 0)
        {
            var doctors = await _doctorService.LayBacSiTheoChuyenKhoaAsync(specialtyId.Value, cancellationToken);
            var items = doctors.Select(d => new
            {
                id = d.Id,
                specialtyId = d.SpecialtyId,
                text = $"{(string.IsNullOrWhiteSpace(d.Degree) ? d.FullName : $"{d.Degree} {d.FullName}")} ({d.SpecialtyName})"
            });
            return Json(new { success = true, items });
        }

        var allDoctors = await _lichLamViecService.LayDanhSachBacSiLuaChonAsync(chiHoatDong: true, cancellationToken);
        var allItems = allDoctors.Select(d => new
        {
            id = d.Id,
            text = $"{d.FullName} ({d.SpecialtyName})"
        });

        return Json(new { success = true, items = allItems });
    }

    [HttpGet]
    public async Task<IActionResult> KhungGioTrong(
        int doctorId,
        DateOnly? ngay = null,
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (doctorId <= 0 || !ngay.HasValue || ngay.Value < today)
        {
            return Json(new
            {
                success = false,
                message = "Vui lòng chọn bác sĩ và ngày khám từ hôm nay trở đi.",
                items = Array.Empty<object>()
            });
        }

        var slots = await _lichHenService.LayKhungGioTrongAsync(doctorId, ngay.Value, cancellationToken);
        var items = slots.Select(s => new
        {
            lichLamViecId = s.LichLamViecId,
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

    private async Task NapDuLieuTaoTrucTiepAsync(
        TaoLichTrucTiepViewModel model,
        CancellationToken cancellationToken)
    {
        var specialties = await _danhMucService.LayChuyenKhoaHoatDongAsync(cancellationToken: cancellationToken);
        model.ChuyenKhoaOptions = specialties
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name,
                Selected = model.SpecialtyId == c.Id
            })
            .ToList();

        if (model.SpecialtyId is > 0)
        {
            var doctors = await _doctorService.LayBacSiTheoChuyenKhoaAsync(model.SpecialtyId.Value, cancellationToken);
            model.BacSiOptions = doctors
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = $"{(string.IsNullOrWhiteSpace(d.Degree) ? d.FullName : $"{d.Degree} {d.FullName}")} ({d.SpecialtyName})",
                    Selected = model.DoctorId == d.Id
                })
                .ToList();
        }
        else
        {
            model.BacSiOptions = await LeTanControllerHelper.LayBacSiOptionsAsync(
                _lichLamViecService,
                model.DoctorId,
                chiHoatDong: true,
                cancellationToken);
        }

        if (model.DoctorId is > 0 && model.NgayHen.HasValue && model.NgayHen.Value >= model.NgayMacDinh)
        {
            var slots = await _lichHenService.LayKhungGioTrongAsync(
                model.DoctorId.Value,
                model.NgayHen.Value,
                cancellationToken);

            model.KhungGios = slots
                .Select(s => new KhungGioOptionViewModel
                {
                    LichLamViecId = s.LichLamViecId,
                    CaLamViecId = s.CaLamViecId,
                    TenCa = s.TenCa,
                    GioBatDau = s.GioBatDau,
                    GioKetThuc = s.GioKetThuc
                })
                .ToList();
        }
    }

    private IActionResult RedirectBack(
        int lichHenId,
        string? returnTo,
        DateOnly? filterNgayHen,
        int? filterDoctorId,
        TrangThaiLichHen? filterTrangThai,
        string? filterTuKhoa,
        int filterPage)
    {
        if (string.Equals(returnTo, "ChiTiet", StringComparison.OrdinalIgnoreCase) && lichHenId > 0)
        {
            return RedirectToAction(nameof(ChiTiet), new { id = lichHenId });
        }

        if (string.Equals(returnTo, "TiepDon", StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToAction("Index", "TiepDon", new
            {
                area = "LeTan",
                doctorId = filterDoctorId,
                trangThai = filterTrangThai.HasValue ? (int?)filterTrangThai.Value : null,
                tuKhoa = filterTuKhoa,
                page = filterPage > 0 ? filterPage : 1
            });
        }

        return RedirectToAction(nameof(Index), new
        {
            ngayHen = filterNgayHen?.ToString("yyyy-MM-dd"),
            doctorId = filterDoctorId,
            trangThai = filterTrangThai.HasValue ? (int?)filterTrangThai.Value : null,
            tuKhoa = filterTuKhoa,
            page = filterPage > 0 ? filterPage : 1
        });
    }
}
