using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PhongKham.Business.DTOs.LichLamViec;
using PhongKham.Business.Services;
using PhongKham.Common.Constants;
using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;
using PhongKham.Web.ViewModels.Admin;

namespace PhongKham.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleNames.Admin)]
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
        int? doctorId = null,
        CancellationToken cancellationToken = default)
    {
        var targetDate = ngay ?? DateOnly.FromDateTime(DateTime.Today);
        var today = DateOnly.FromDateTime(DateTime.Today);

        var tuanDto = await _lichLamViecService.LayLichTuanAdminAsync(targetDate, doctorId, cancellationToken);
        var doctors = await _lichLamViecService.LayDanhSachBacSiLuaChonAsync(chiHoatDong: false, cancellationToken);

        var itemsByDate = tuanDto.DanhSach
            .GroupBy(x => x.NgayLam)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => new LichLamViecAdminItemViewModel
                {
                    Id = x.Id,
                    DoctorId = x.DoctorId,
                    DoctorName = x.DoctorName,
                    SpecialtyName = x.SpecialtyName,
                    CaLamViecId = x.CaLamViecId,
                    TenCa = x.TenCa,
                    GioBatDau = x.GioBatDau,
                    GioKetThuc = x.GioKetThuc,
                    ThoiLuongKhungGio = x.ThoiLuongKhungGio,
                    NgayLam = x.NgayLam,
                    SoBenhNhanToiDa = x.SoBenhNhanToiDa,
                    ConHieuLuc = x.ConHieuLuc,
                    GhiChu = x.GhiChu,
                    SoLichHenHoatDong = x.SoLichHenHoatDong,
                    SoLichHenCanXuLy = x.SoLichHenCanXuLy
                }).ToList());

        var days = new List<LichLamViecNgayAdminViewModel>(7);
        for (var offset = 0; offset < 7; offset++)
        {
            var date = tuanDto.TuNgay.AddDays(offset);
            itemsByDate.TryGetValue(date, out var dayItems);

            days.Add(new LichLamViecNgayAdminViewModel
            {
                Ngay = date,
                TenThu = EnumDisplayHelper.TenThuTrongTuan(date.DayOfWeek),
                IsToday = date == today,
                IsPast = date < today,
                DanhSachCa = dayItems ?? new List<LichLamViecAdminItemViewModel>()
            });
        }

        var viewModel = new LichLamViecAdminIndexViewModel
        {
            NgayTrongTuan = targetDate,
            TuNgay = tuanDto.TuNgay,
            DenNgay = tuanDto.DenNgay,
            DoctorId = tuanDto.DoctorId,
            TongSoCa = tuanDto.DanhSach.Count,
            TongCaHieuLuc = tuanDto.DanhSach.Count(x => x.ConHieuLuc),
            TongLichHenHoatDong = tuanDto.DanhSach.Sum(x => x.SoLichHenHoatDong),
            BacSiOptions = doctors
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.IsActive
                        ? $"{d.FullName} ({d.SpecialtyName})"
                        : $"{d.FullName} ({d.SpecialtyName} - Ngừng hoạt động)",
                    Selected = tuanDto.DoctorId == d.Id
                })
                .ToList(),
            NgayTrongTuanItems = days
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Create(
        DateOnly? ngay = null,
        int? doctorId = null,
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var defaultDate = ngay.HasValue && ngay.Value >= today ? ngay.Value : today;

        var viewModel = new LichLamViecCreateViewModel
        {
            DoctorId = doctorId ?? 0,
            NgayLam = defaultDate
        };

        await NapLuaChonTaoDonLeAsync(viewModel, cancellationToken);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        LichLamViecCreateViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            await NapLuaChonTaoDonLeAsync(model, cancellationToken);
            return View(model);
        }

        var result = await _lichLamViecService.TaoLichLamViecAsync(
            new TaoLichLamViecDto
            {
                DoctorId = model.DoctorId,
                CaLamViecId = model.CaLamViecId,
                NgayLam = model.NgayLam,
                SoBenhNhanToiDa = model.SoBenhNhanToiDa,
                GhiChu = model.GhiChu
            },
            cancellationToken);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Không thể thêm lịch làm việc.");
            await NapLuaChonTaoDonLeAsync(model, cancellationToken);
            return View(model);
        }

        TempData["Success"] = "Thêm lịch làm việc thành công!";
        return RedirectToAction(nameof(Index), new
        {
            area = "Admin",
            ngay = model.NgayLam.ToString("yyyy-MM-dd"),
            doctorId = model.DoctorId
        });
    }

    [HttpGet]
    public async Task<IActionResult> TaoHangLoat(
        DateOnly? ngay = null,
        int? doctorId = null,
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var targetDate = ngay ?? today;

        var viewModel = new LichLamViecTaoHangLoatViewModel
        {
            DoctorId = doctorId ?? 0,
            NgayTrongTuan = targetDate
        };

        await NapLuaChonTaoHangLoatAsync(viewModel, preselectDefaultDays: true, cancellationToken);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TaoHangLoat(
        LichLamViecTaoHangLoatViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            await NapLuaChonTaoHangLoatAsync(model, preselectDefaultDays: false, cancellationToken);
            return View(model);
        }

        var result = await _lichLamViecService.TaoLichTuanHangLoatAsync(
            new TaoLichTuanHangLoatDto
            {
                DoctorId = model.DoctorId,
                NgayTrongTuan = model.NgayTrongTuan,
                ThuTrongTuan = model.ThuTrongTuan,
                CaLamViecIds = model.CaLamViecIds,
                SoBenhNhanToiDa = model.SoBenhNhanToiDa,
                GhiChu = model.GhiChu
            },
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Không thể tạo lịch làm việc hàng loạt.");
            await NapLuaChonTaoHangLoatAsync(model, preselectDefaultDays: false, cancellationToken);
            return View(model);
        }

        var data = result.Data;
        var message = $"Đã tạo thành công {data.SoLichDaTao} lịch làm việc.";
        if (data.SoLichBoQuaTrung > 0)
        {
            message += $" Bỏ qua {data.SoLichBoQuaTrung} lịch đã tồn tại ({string.Join(", ", data.ChiTietTrung)}).";
        }

        TempData["Success"] = message;
        return RedirectToAction(nameof(Index), new
        {
            area = "Admin",
            ngay = model.NgayTrongTuan.ToString("yyyy-MM-dd"),
            doctorId = model.DoctorId
        });
    }

    [HttpGet]
    public async Task<IActionResult> KiemTraVoHieuHoa(
        int id,
        CancellationToken cancellationToken = default)
    {
        var result = await _lichLamViecService.LayThongTinVoHieuHoaAsync(id, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            return Json(new
            {
                success = false,
                message = result.Error ?? "Không tìm thấy lịch làm việc."
            });
        }

        var data = result.Data;
        return Json(new
        {
            success = true,
            id = data.Id,
            doctorName = data.DoctorName,
            specialtyName = data.SpecialtyName,
            tenCa = data.TenCa,
            khungGio = $"{data.GioBatDau:HH:mm} – {data.GioKetThuc:HH:mm}",
            ngayLam = data.NgayLam.ToString("dd/MM/yyyy"),
            affectedCount = data.LichHenBiAnhHuong.Count,
            affectedAppointments = data.LichHenBiAnhHuong.Select(a => new
            {
                maLichHen = a.MaLichHen,
                patientName = a.PatientName,
                patientPhone = string.IsNullOrWhiteSpace(a.PatientPhone) ? "—" : a.PatientPhone,
                gioKham = $"{a.GioBatDau:HH:mm} – {a.GioKetThuc:HH:mm}",
                trangThaiText = TenTrangThai(a.TrangThai),
                trangThaiClass = CssTrangThai(a.TrangThai)
            })
        });
    }

    [HttpGet]
    public async Task<IActionResult> VoHieuHoa(
        int id,
        DateOnly? ngay = null,
        int? filterDoctorId = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _lichLamViecService.LayThongTinVoHieuHoaAsync(id, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.Error ?? "Không tìm thấy lịch làm việc.";
            return RedirectToAction(nameof(Index), new
            {
                area = "Admin",
                ngay = ngay?.ToString("yyyy-MM-dd"),
                doctorId = filterDoctorId
            });
        }

        var dto = result.Data;
        var viewModel = new LichLamViecVoHieuHoaViewModel
        {
            Id = dto.Id,
            DoctorId = dto.DoctorId,
            DoctorName = dto.DoctorName,
            SpecialtyName = dto.SpecialtyName,
            TenCa = dto.TenCa,
            GioBatDau = dto.GioBatDau,
            GioKetThuc = dto.GioKetThuc,
            NgayLam = dto.NgayLam,
            SoBenhNhanToiDa = dto.SoBenhNhanToiDa,
            GhiChu = dto.GhiChu,
            ReturnNgay = ngay ?? dto.NgayLam,
            FilterDoctorId = filterDoctorId,
            LichHenBiAnhHuong = dto.LichHenBiAnhHuong
                .Select(a => new LichHenBiAnhHuongViewModel
                {
                    Id = a.Id,
                    MaLichHen = a.MaLichHen,
                    PatientName = a.PatientName,
                    PatientPhone = a.PatientPhone,
                    NgayHen = a.NgayHen,
                    GioBatDau = a.GioBatDau,
                    GioKetThuc = a.GioKetThuc,
                    TrangThai = a.TrangThai,
                    SoThuTu = a.SoThuTu
                })
                .ToList()
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VoHieuHoa(
        int id,
        bool xacNhanKhiCoLichHen = false,
        DateOnly? returnNgay = null,
        int? filterDoctorId = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _lichLamViecService.VoHieuHoaAsync(id, xacNhanKhiCoLichHen, cancellationToken);
        if (!result.Success)
        {
            if (!xacNhanKhiCoLichHen)
            {
                TempData["Error"] = result.Error ?? "Cần xác nhận các lịch hẹn bị ảnh hưởng trước khi vô hiệu hóa.";
                return RedirectToAction(nameof(VoHieuHoa), new
                {
                    area = "Admin",
                    id,
                    ngay = returnNgay?.ToString("yyyy-MM-dd"),
                    filterDoctorId
                });
            }

            TempData["Error"] = result.Error ?? "Không thể vô hiệu hóa lịch làm việc.";
            return RedirectToAction(nameof(Index), new
            {
                area = "Admin",
                ngay = returnNgay?.ToString("yyyy-MM-dd"),
                doctorId = filterDoctorId
            });
        }

        TempData["Success"] = result.Data > 0
            ? $"Đã vô hiệu hóa lịch làm việc và gửi thông báo cho lễ tân về {result.Data} lịch hẹn bị ảnh hưởng."
            : "Đã vô hiệu hóa lịch làm việc thành công.";

        return RedirectToAction(nameof(Index), new
        {
            area = "Admin",
            ngay = returnNgay?.ToString("yyyy-MM-dd"),
            doctorId = filterDoctorId
        });
    }

    private async Task NapLuaChonTaoDonLeAsync(
        LichLamViecCreateViewModel model,
        CancellationToken cancellationToken)
    {
        var doctors = await _lichLamViecService.LayDanhSachBacSiLuaChonAsync(chiHoatDong: true, cancellationToken);
        var shifts = await _lichLamViecService.LayDanhSachCaLamViecLuaChonAsync(cancellationToken);

        model.BacSiOptions = doctors
            .Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = $"{d.FullName} ({d.SpecialtyName})",
                Selected = model.DoctorId == d.Id
            })
            .ToList();

        model.CaLamViecOptions = shifts
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = $"{c.TenCa} ({c.GioBatDau:HH:mm} – {c.GioKetThuc:HH:mm}, {c.ThoiLuongKhungGio} phút/lượt)",
                Selected = model.CaLamViecId == c.Id
            })
            .ToList();
    }

    private async Task NapLuaChonTaoHangLoatAsync(
        LichLamViecTaoHangLoatViewModel model,
        bool preselectDefaultDays,
        CancellationToken cancellationToken)
    {
        var doctors = await _lichLamViecService.LayDanhSachBacSiLuaChonAsync(chiHoatDong: true, cancellationToken);
        var shifts = await _lichLamViecService.LayDanhSachCaLamViecLuaChonAsync(cancellationToken);

        var offsetFromMonday = ((int)model.NgayTrongTuan.DayOfWeek + 6) % 7;
        var tuNgay = model.NgayTrongTuan.AddDays(-offsetFromMonday);
        var denNgay = tuNgay.AddDays(6);
        var today = DateOnly.FromDateTime(DateTime.Today);

        model.TuNgay = tuNgay;
        model.DenNgay = denNgay;

        model.BacSiOptions = doctors
            .Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = $"{d.FullName} ({d.SpecialtyName})",
                Selected = model.DoctorId == d.Id
            })
            .ToList();

        model.CaLamViecItems = shifts
            .Select(c => new LichLamViecCaChonViewModel
            {
                Id = c.Id,
                TenCa = c.TenCa,
                GioBatDau = c.GioBatDau,
                GioKetThuc = c.GioKetThuc,
                ThoiLuongKhungGio = c.ThoiLuongKhungGio
            })
            .ToList();

        var days = new List<LichLamViecNgayChonViewModel>(7);
        for (var i = 0; i < 7; i++)
        {
            var date = tuNgay.AddDays(i);
            days.Add(new LichLamViecNgayChonViewModel
            {
                Thu = date.DayOfWeek,
                TenThu = EnumDisplayHelper.TenThuTrongTuan(date.DayOfWeek),
                Ngay = date,
                IsPast = date < today,
                IsToday = date == today
            });
        }

        model.NgayTrongTuanLuaChon = days;

        if (preselectDefaultDays && model.ThuTrongTuan.Count == 0)
        {
            model.ThuTrongTuan = days
                .Where(d => !d.IsPast && d.Thu != DayOfWeek.Sunday)
                .Select(d => d.Thu)
                .ToList();
        }
    }

    private static string TenTrangThai(TrangThaiLichHen trangThai) => trangThai switch
    {
        TrangThaiLichHen.ChoXacNhan => "Chờ xác nhận",
        TrangThaiLichHen.DaXacNhan => "Đã xác nhận",
        TrangThaiLichHen.DaCheckIn => "Đã check-in",
        TrangThaiLichHen.DangKham => "Đang khám",
        TrangThaiLichHen.HoanThanh => "Hoàn thành",
        TrangThaiLichHen.DaHuy => "Đã hủy",
        TrangThaiLichHen.VangMat => "Vắng mặt",
        _ => trangThai.ToString()
    };

    private static string CssTrangThai(TrangThaiLichHen trangThai) => trangThai switch
    {
        TrangThaiLichHen.ChoXacNhan => "pk-status-cho-xac-nhan",
        TrangThaiLichHen.DaXacNhan => "pk-status-da-xac-nhan",
        TrangThaiLichHen.DaCheckIn => "pk-status-da-check-in",
        TrangThaiLichHen.DangKham => "pk-status-dang-kham",
        TrangThaiLichHen.HoanThanh => "pk-status-hoan-thanh",
        TrangThaiLichHen.DaHuy => "pk-status-da-huy",
        _ => "pk-status-vang-mat"
    };
}
