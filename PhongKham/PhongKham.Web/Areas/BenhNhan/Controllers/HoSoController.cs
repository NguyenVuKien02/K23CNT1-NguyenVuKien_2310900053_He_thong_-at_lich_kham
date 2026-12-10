using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhongKham.Business.DTOs.Patients;
using PhongKham.Business.Services;
using PhongKham.Common.Constants;
using PhongKham.Common.Helpers;
using PhongKham.Web.ViewModels.BenhNhan;

namespace PhongKham.Web.Areas.BenhNhan.Controllers;

[Area("BenhNhan")]
[Authorize(Roles = RoleNames.Patient)]
public class HoSoController : Controller
{
    private readonly IPatientService _patientService;

    public HoSoController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? tuKhoa = null,
        DateOnly? tuNgay = null,
        DateOnly? denNgay = null,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var result = await _patientService.LayHoSoSucKhoeBenhNhanAsync(
            userId,
            tuKhoa,
            tuNgay,
            denNgay,
            page,
            PagedList<PhieuKhamBenhNhanItemDto>.DefaultPageSize,
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.Error ?? "Không thể tải hồ sơ sức khỏe.";
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        var dto = result.Data;
        var items = dto.LichSuKham.Items
            .Select(x => new PhieuKhamBenhNhanItemViewModel
            {
                Id = x.Id,
                MaPhieuKham = x.MaPhieuKham,
                NgayKham = x.NgayKham,
                DoctorId = x.DoctorId,
                DoctorName = x.DoctorName,
                DoctorDegree = x.DoctorDegree,
                SpecialtyName = x.SpecialtyName,
                TrieuChung = x.TrieuChung,
                ChanDoan = x.ChanDoan,
                NgayTaiKham = x.NgayTaiKham,
                TrangThai = x.TrangThai,
                LichHenId = x.LichHenId,
                MaLichHen = x.MaLichHen,
                SoLoaiThuoc = x.SoLoaiThuoc,
                SoDichVu = x.SoDichVu,
                SoDichVuDaCoKetQua = x.SoDichVuDaCoKetQua,
                HoaDonId = x.HoaDonId,
                MaHoaDon = x.MaHoaDon,
                TrangThaiHoaDon = x.TrangThaiHoaDon
            })
            .ToList();

        var viewModel = new HoSoSucKhoeIndexViewModel
        {
            PatientCode = dto.PatientCode,
            FullName = dto.FullName,
            DateOfBirth = dto.DateOfBirth,
            Gender = dto.Gender,
            Phone = dto.Phone,
            Email = dto.Email,
            Address = dto.Address,
            IdentityNumber = dto.IdentityNumber,
            MaHoSo = dto.MaHoSo,
            NhomMau = dto.NhomMau,
            DiUng = dto.DiUng,
            TienSuBenh = dto.TienSuBenh,
            BenhManTinh = dto.BenhManTinh,
            TienSuGiaDinh = dto.TienSuGiaDinh,
            NguoiLienHe = dto.NguoiLienHe,
            SdtNguoiLienHe = dto.SdtNguoiLienHe,
            NgayTaoHoSo = dto.NgayTaoHoSo,
            NgayCapNhatHoSo = dto.NgayCapNhatHoSo,
            TongLuotKham = dto.TongLuotKham,
            TuKhoa = tuKhoa?.Trim(),
            TuNgay = tuNgay,
            DenNgay = denNgay,
            LichSuKham = new PagedList<PhieuKhamBenhNhanItemViewModel>(
                items,
                dto.LichSuKham.TotalCount,
                dto.LichSuKham.PageIndex,
                dto.LichSuKham.PageSize)
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> ChiTiet(int id, CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        var result = await _patientService.LayChiTietPhieuKhamBenhNhanAsync(id, userId, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.Error ?? "Không tìm thấy phiếu khám hoặc bạn không có quyền truy cập.";
            return RedirectToAction(nameof(Index));
        }

        var dto = result.Data;
        var viewModel = new PhieuKhamBenhNhanChiTietViewModel
        {
            Id = dto.Id,
            MaPhieuKham = dto.MaPhieuKham,
            MaHoSo = dto.MaHoSo,
            PatientCode = dto.PatientCode,
            PatientName = dto.PatientName,
            PatientDateOfBirth = dto.PatientDateOfBirth,
            PatientGender = dto.PatientGender,
            PatientPhone = dto.PatientPhone,
            LichHenId = dto.LichHenId,
            MaLichHen = dto.MaLichHen,
            NgayHen = dto.NgayHen,
            GioBatDau = dto.GioBatDau,
            GioKetThuc = dto.GioKetThuc,
            DoctorId = dto.DoctorId,
            DoctorName = dto.DoctorName,
            DoctorDegree = dto.DoctorDegree,
            SpecialtyName = dto.SpecialtyName,
            NgayKham = dto.NgayKham,
            TrieuChung = dto.TrieuChung,
            NhietDo = dto.NhietDo,
            Mach = dto.Mach,
            HuyetApTamThu = dto.HuyetApTamThu,
            HuyetApTamTruong = dto.HuyetApTamTruong,
            CanNang = dto.CanNang,
            ChieuCao = dto.ChieuCao,
            ChanDoan = dto.ChanDoan,
            KetLuan = dto.KetLuan,
            LoiDanBacSi = dto.LoiDanBacSi,
            NgayTaiKham = dto.NgayTaiKham,
            TrangThai = dto.TrangThai,
            DonThuoc = dto.DonThuoc,
            ChiDinhDichVus = dto.ChiDinhDichVus,
            HoaDon = dto.HoaDon
        };

        return View(viewModel);
    }

    private int GetCurrentUserId()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(rawId, out var userId) ? userId : 0;
    }
}
