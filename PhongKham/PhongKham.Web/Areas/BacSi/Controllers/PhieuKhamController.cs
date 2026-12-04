using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhongKham.Business.DTOs.PhieuKham;
using PhongKham.Business.Services;
using PhongKham.Common.Constants;
using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;
using PhongKham.Web.ViewModels.BacSi;

namespace PhongKham.Web.Areas.BacSi.Controllers;

[Area("BacSi")]
[Authorize(Roles = RoleNames.Doctor)]
public class PhieuKhamController : Controller
{
    private readonly IPhieuKhamService _phieuKhamService;

    public PhieuKhamController(IPhieuKhamService phieuKhamService)
    {
        _phieuKhamService = phieuKhamService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        TrangThaiPhieuKham? trangThai = null,
        DateOnly? tuNgay = null,
        DateOnly? denNgay = null,
        string? tuKhoa = null,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var doctorResult = await ResolveCurrentDoctorIdAsync(cancellationToken);
        if (!doctorResult.Success)
        {
            TempData["Error"] = doctorResult.Error ?? "Không tìm thấy hồ sơ bác sĩ.";
            return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
        }

        var result = await _phieuKhamService.TimKiemPhieuKhamCuaBacSiAsync(
            doctorResult.Data,
            new PhieuKhamFilterDto
            {
                TrangThai = trangThai,
                TuNgay = tuNgay,
                DenNgay = denNgay,
                TuKhoa = tuKhoa,
                Page = page,
                PageSize = PagedList<PhieuKhamListItemDto>.DefaultPageSize
            },
            cancellationToken);

        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.Error ?? "Không thể tải danh sách phiếu khám.";
            return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
        }

        var items = result.Data.Items.Select(x => new PhieuKhamItemViewModel
        {
            Id = x.Id,
            MaPhieuKham = x.MaPhieuKham,
            NgayKham = x.NgayKham,
            TrangThai = x.TrangThai,
            LichHenId = x.LichHenId,
            MaLichHen = x.MaLichHen,
            SoThuTu = x.SoThuTu,
            PatientId = x.PatientId,
            PatientCode = x.PatientCode,
            PatientName = x.PatientName,
            PatientPhone = x.PatientPhone,
            ChanDoan = x.ChanDoan,
            CoDonThuoc = x.CoDonThuoc,
            SoDichVu = x.SoDichVu,
            MaHoaDon = x.MaHoaDon
        }).ToList();

        var viewModel = new PhieuKhamIndexViewModel
        {
            TrangThai = trangThai,
            TuNgay = tuNgay,
            DenNgay = denNgay,
            TuKhoa = tuKhoa?.Trim(),
            DanhSach = new PagedList<PhieuKhamItemViewModel>(
                items,
                result.Data.TotalCount,
                result.Data.PageIndex,
                result.Data.PageSize)
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BatDauKham(
        int lichHenId,
        CancellationToken cancellationToken = default)
    {
        var doctorResult = await ResolveCurrentDoctorIdAsync(cancellationToken);
        if (!doctorResult.Success)
        {
            TempData["Error"] = doctorResult.Error ?? "Không tìm thấy hồ sơ bác sĩ.";
            return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
        }

        var result = await _phieuKhamService.BatDauKhamAsync(lichHenId, doctorResult.Data, cancellationToken);
        if (!result.Success)
        {
            TempData["Error"] = result.Error ?? "Không thể mở phiếu khám.";
            return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
        }

        return RedirectToAction(nameof(ChiTiet), new { id = result.Data });
    }

    [HttpGet]
    public async Task<IActionResult> ChiTiet(
        int id,
        string? tab = "thong-tin",
        CancellationToken cancellationToken = default)
    {
        var doctorResult = await ResolveCurrentDoctorIdAsync(cancellationToken);
        if (!doctorResult.Success)
        {
            TempData["Error"] = doctorResult.Error ?? "Không tìm thấy hồ sơ bác sĩ.";
            return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
        }

        var viewModel = await BuildChiTietViewModelAsync(id, doctorResult.Data, tab, cancellationToken);
        if (viewModel is null)
        {
            return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
        }

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LuuThongTinKham(
        int id,
        [Bind(Prefix = "ThongTinKham")] ThongTinKhamFormViewModel form,
        CancellationToken cancellationToken = default)
    {
        var doctorResult = await ResolveCurrentDoctorIdAsync(cancellationToken);
        if (!doctorResult.Success)
        {
            TempData["Error"] = doctorResult.Error ?? "Không tìm thấy hồ sơ bác sĩ.";
            return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
        }

        if (!ModelState.IsValid)
        {
            var invalidVm = await BuildChiTietViewModelAsync(id, doctorResult.Data, "thong-tin", cancellationToken);
            if (invalidVm is null)
            {
                return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
            }

            invalidVm.ThongTinKham = form;
            return View("ChiTiet", invalidVm);
        }

        var dto = new CapNhatPhieuKhamDto
        {
            TrieuChung = form.TrieuChung,
            NhietDo = form.NhietDo,
            Mach = form.Mach,
            HuyetApTamThu = form.HuyetApTamThu,
            HuyetApTamTruong = form.HuyetApTamTruong,
            CanNang = form.CanNang,
            ChieuCao = form.ChieuCao,
            ChanDoan = form.ChanDoan,
            KetLuan = form.KetLuan,
            LoiDanBacSi = form.LoiDanBacSi,
            NgayTaiKham = form.NgayTaiKham
        };

        var result = await _phieuKhamService.CapNhatPhieuKhamAsync(id, doctorResult.Data, dto, cancellationToken);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Không thể lưu thông tin khám.");
            var errorVm = await BuildChiTietViewModelAsync(id, doctorResult.Data, "thong-tin", cancellationToken);
            if (errorVm is null)
            {
                return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
            }

            errorVm.ThongTinKham = form;
            return View("ChiTiet", errorVm);
        }

        TempData["Success"] = "Đã lưu nháp thông tin khám.";
        return RedirectToAction(nameof(ChiTiet), new { id, tab = "thong-tin" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThemThuoc(
        int id,
        [Bind(Prefix = "ThemThuoc")] ThemThuocDonFormViewModel form,
        CancellationToken cancellationToken = default)
    {
        var doctorResult = await ResolveCurrentDoctorIdAsync(cancellationToken);
        if (!doctorResult.Success)
        {
            TempData["Error"] = doctorResult.Error ?? "Không tìm thấy hồ sơ bác sĩ.";
            return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
        }

        if (!ModelState.IsValid)
        {
            var invalidVm = await BuildChiTietViewModelAsync(id, doctorResult.Data, "don-thuoc", cancellationToken);
            if (invalidVm is null)
            {
                return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
            }

            invalidVm.ThemThuoc = form;
            return View("ChiTiet", invalidVm);
        }

        var result = await _phieuKhamService.ThemThuocDonAsync(
            id,
            doctorResult.Data,
            new ThemThuocDonDto
            {
                MedicineId = form.MedicineId,
                SoLuong = form.SoLuong,
                LieuDung = form.LieuDung,
                CachDung = form.CachDung,
                SoNgayDung = form.SoNgayDung,
                GhiChu = form.GhiChu
            },
            cancellationToken);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Không thể thêm thuốc vào đơn.");
            ViewData["DonThuocError"] = result.Error;

            var errorVm = await BuildChiTietViewModelAsync(id, doctorResult.Data, "don-thuoc", cancellationToken);
            if (errorVm is null)
            {
                return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
            }

            errorVm.ThemThuoc = form;
            return View("ChiTiet", errorVm);
        }

        TempData["Success"] = "Đã thêm thuốc vào đơn thuốc.";
        return RedirectToAction(nameof(ChiTiet), new { id, tab = "don-thuoc" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CapNhatDongThuoc(
        int id,
        CapNhatDongDonThuocFormViewModel form,
        CancellationToken cancellationToken = default)
    {
        var doctorResult = await ResolveCurrentDoctorIdAsync(cancellationToken);
        if (!doctorResult.Success)
        {
            TempData["Error"] = doctorResult.Error ?? "Không tìm thấy hồ sơ bác sĩ.";
            return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
        }

        if (!ModelState.IsValid)
        {
            var firstError = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault() ?? "Thông tin thuốc cần cập nhật không hợp lệ.";

            TempData["Error"] = firstError;
            return RedirectToAction(nameof(ChiTiet), new { id, tab = "don-thuoc" });
        }

        var result = await _phieuKhamService.CapNhatDongDonThuocAsync(
            id,
            doctorResult.Data,
            new CapNhatDongDonThuocDto
            {
                ChiTietDonThuocId = form.ChiTietDonThuocId,
                SoLuong = form.SoLuong,
                LieuDung = form.LieuDung,
                CachDung = form.CachDung,
                SoNgayDung = form.SoNgayDung,
                GhiChu = form.GhiChu
            },
            cancellationToken);

        if (!result.Success)
        {
            TempData["Error"] = result.Error ?? "Không thể cập nhật dòng thuốc.";
        }
        else
        {
            TempData["Success"] = "Đã cập nhật thông tin thuốc trong đơn.";
        }

        return RedirectToAction(nameof(ChiTiet), new { id, tab = "don-thuoc" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> XoaDongThuoc(
        int id,
        int chiTietId,
        CancellationToken cancellationToken = default)
    {
        var doctorResult = await ResolveCurrentDoctorIdAsync(cancellationToken);
        if (!doctorResult.Success)
        {
            TempData["Error"] = doctorResult.Error ?? "Không tìm thấy hồ sơ bác sĩ.";
            return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
        }

        var result = await _phieuKhamService.XoaDongDonThuocAsync(
            id,
            doctorResult.Data,
            chiTietId,
            cancellationToken);

        if (!result.Success)
        {
            TempData["Error"] = result.Error ?? "Không thể xóa thuốc khỏi đơn.";
        }
        else
        {
            TempData["Success"] = "Đã xóa thuốc khỏi đơn thuốc.";
        }

        return RedirectToAction(nameof(ChiTiet), new { id, tab = "don-thuoc" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LuuGhiChuDonThuoc(
        int id,
        string? ghiChu,
        CancellationToken cancellationToken = default)
    {
        var doctorResult = await ResolveCurrentDoctorIdAsync(cancellationToken);
        if (!doctorResult.Success)
        {
            TempData["Error"] = doctorResult.Error ?? "Không tìm thấy hồ sơ bác sĩ.";
            return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
        }

        var result = await _phieuKhamService.CapNhatGhiChuDonThuocAsync(
            id,
            doctorResult.Data,
            ghiChu,
            cancellationToken);

        if (!result.Success)
        {
            TempData["Error"] = result.Error ?? "Không thể lưu ghi chú đơn thuốc.";
        }
        else
        {
            TempData["Success"] = "Đã lưu ghi chú đơn thuốc.";
        }

        return RedirectToAction(nameof(ChiTiet), new { id, tab = "don-thuoc" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThemDichVu(
        int id,
        [Bind(Prefix = "ThemDichVu")] ThemChiDinhDichVuFormViewModel form,
        CancellationToken cancellationToken = default)
    {
        var doctorResult = await ResolveCurrentDoctorIdAsync(cancellationToken);
        if (!doctorResult.Success)
        {
            TempData["Error"] = doctorResult.Error ?? "Không tìm thấy hồ sơ bác sĩ.";
            return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
        }

        if (!ModelState.IsValid)
        {
            var invalidVm = await BuildChiTietViewModelAsync(id, doctorResult.Data, "dich-vu", cancellationToken);
            if (invalidVm is null)
            {
                return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
            }

            invalidVm.ThemDichVu = form;
            return View("ChiTiet", invalidVm);
        }

        var result = await _phieuKhamService.ThemChiDinhDichVuAsync(
            id,
            doctorResult.Data,
            new ThemChiDinhDichVuDto
            {
                DichVuId = form.DichVuId,
                SoLuong = form.SoLuong,
                GhiChu = form.GhiChu
            },
            cancellationToken);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Không thể thêm chỉ định dịch vụ.");
            ViewData["DichVuError"] = result.Error;

            var errorVm = await BuildChiTietViewModelAsync(id, doctorResult.Data, "dich-vu", cancellationToken);
            if (errorVm is null)
            {
                return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
            }

            errorVm.ThemDichVu = form;
            return View("ChiTiet", errorVm);
        }

        TempData["Success"] = "Đã thêm chỉ định dịch vụ.";
        return RedirectToAction(nameof(ChiTiet), new { id, tab = "dich-vu" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CapNhatKetQuaDichVu(
        int id,
        CapNhatKetQuaDichVuFormViewModel form,
        CancellationToken cancellationToken = default)
    {
        var doctorResult = await ResolveCurrentDoctorIdAsync(cancellationToken);
        if (!doctorResult.Success)
        {
            TempData["Error"] = doctorResult.Error ?? "Không tìm thấy hồ sơ bác sĩ.";
            return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
        }

        if (!ModelState.IsValid)
        {
            var firstError = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault() ?? "Thông tin kết quả dịch vụ không hợp lệ.";

            TempData["Error"] = firstError;
            return RedirectToAction(nameof(ChiTiet), new { id, tab = "dich-vu" });
        }

        var result = await _phieuKhamService.CapNhatKetQuaDichVuAsync(
            id,
            doctorResult.Data,
            new CapNhatKetQuaDichVuDto
            {
                ChiDinhDichVuId = form.ChiDinhDichVuId,
                KetQua = form.KetQua,
                FileKetQua = form.FileKetQua
            },
            cancellationToken);

        if (!result.Success)
        {
            TempData["Error"] = result.Error ?? "Không thể cập nhật kết quả dịch vụ.";
        }
        else
        {
            TempData["Success"] = "Đã cập nhật kết quả dịch vụ và gửi thông báo cho bệnh nhân.";
        }

        return RedirectToAction(nameof(ChiTiet), new { id, tab = "dich-vu" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> XoaDichVu(
        int id,
        int chiDinhId,
        CancellationToken cancellationToken = default)
    {
        var doctorResult = await ResolveCurrentDoctorIdAsync(cancellationToken);
        if (!doctorResult.Success)
        {
            TempData["Error"] = doctorResult.Error ?? "Không tìm thấy hồ sơ bác sĩ.";
            return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
        }

        var result = await _phieuKhamService.XoaChiDinhDichVuAsync(
            id,
            doctorResult.Data,
            chiDinhId,
            cancellationToken);

        if (!result.Success)
        {
            TempData["Error"] = result.Error ?? "Không thể xóa chỉ định dịch vụ.";
        }
        else
        {
            TempData["Success"] = "Đã xóa chỉ định dịch vụ.";
        }

        return RedirectToAction(nameof(ChiTiet), new { id, tab = "dich-vu" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HoanTat(
        int id,
        CancellationToken cancellationToken = default)
    {
        var doctorResult = await ResolveCurrentDoctorIdAsync(cancellationToken);
        if (!doctorResult.Success)
        {
            TempData["Error"] = doctorResult.Error ?? "Không tìm thấy hồ sơ bác sĩ.";
            return RedirectToAction("Index", "DanhSachCho", new { area = "BacSi" });
        }

        var result = await _phieuKhamService.HoanTatPhieuKhamAsync(id, doctorResult.Data, cancellationToken);
        if (!result.Success)
        {
            TempData["Error"] = result.Error ?? "Không thể hoàn tất phiếu khám.";
            return RedirectToAction(nameof(ChiTiet), new { id, tab = "thong-tin" });
        }

        TempData["Success"] = "Đã hoàn tất khám bệnh, trừ tồn kho thuốc, khóa phiếu khám và tạo hóa đơn.";
        return RedirectToAction(nameof(ChiTiet), new { id, tab = "thong-tin" });
    }

    private async Task<PhongKham.Common.Results.Result<int>> ResolveCurrentDoctorIdAsync(
        CancellationToken cancellationToken)
    {
        var userId = BacSiControllerHelper.GetCurrentUserId(User);
        return await _phieuKhamService.LayDoctorIdTheoUserIdAsync(userId, cancellationToken);
    }

    private async Task<PhieuKhamChiTietViewModel?> BuildChiTietViewModelAsync(
        int phieuKhamId,
        int doctorId,
        string? activeTab,
        CancellationToken cancellationToken)
    {
        var detailResult = await _phieuKhamService.LayChiTietAsync(phieuKhamId, doctorId, cancellationToken);
        if (!detailResult.Success || detailResult.Data is null)
        {
            TempData["Error"] = detailResult.Error ?? "Không tìm thấy phiếu khám.";
            return null;
        }

        var thuocOptions = detailResult.Data.TrangThai == TrangThaiPhieuKham.DangKham
            ? await _phieuKhamService.LayThuocHoatDongAsync(cancellationToken)
            : Array.Empty<ThuocLuaChonDto>();

        var dichVuOptions = detailResult.Data.TrangThai == TrangThaiPhieuKham.DangKham
            ? await _phieuKhamService.LayDichVuHoatDongAsync(cancellationToken)
            : Array.Empty<DichVuLuaChonDto>();

        return BacSiControllerHelper.MapPhieuKhamChiTiet(
            detailResult.Data,
            thuocOptions,
            dichVuOptions,
            activeTab);
    }
}
