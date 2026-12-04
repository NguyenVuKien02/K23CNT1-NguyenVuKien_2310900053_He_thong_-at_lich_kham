using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhongKham.Business.DTOs.Patients;
using PhongKham.Business.Services;
using PhongKham.Common.Constants;
using PhongKham.Common.Helpers;
using PhongKham.Web.ViewModels.LeTan;

namespace PhongKham.Web.Areas.LeTan.Controllers;

[Area("LeTan")]
[Authorize(Roles = RoleNames.Receptionist)]
public class BenhNhanController : Controller
{
    private readonly IPatientService _patientService;

    public BenhNhanController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? tuKhoa = null,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var paged = await _patientService.TimKiemBenhNhanAsync(
            new BenhNhanFilterDto
            {
                TuKhoa = tuKhoa,
                Page = page,
                PageSize = PagedList<BenhNhanLeTanDto>.DefaultPageSize
            },
            cancellationToken);

        var items = paged.Items
            .Select(p => new BenhNhanLeTanItemViewModel
            {
                Id = p.Id,
                UserId = p.UserId,
                PatientCode = p.PatientCode,
                MaHoSo = p.MaHoSo,
                FullName = p.FullName,
                DateOfBirth = p.DateOfBirth,
                Gender = p.Gender,
                Phone = p.Phone,
                Email = p.Email,
                Address = p.Address,
                IdentityNumber = p.IdentityNumber,
                CreatedAt = p.CreatedAt,
                SoLichHen = p.SoLichHen
            })
            .ToList();

        var viewModel = new BenhNhanLeTanIndexViewModel
        {
            TuKhoa = tuKhoa?.Trim(),
            DanhSach = new PagedList<BenhNhanLeTanItemViewModel>(
                items,
                paged.TotalCount,
                paged.PageIndex,
                paged.PageSize)
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var result = await _patientService.LayBenhNhanTheoIdAsync(id, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.Error ?? "Không tìm thấy thông tin bệnh nhân.";
            return RedirectToAction(nameof(Index));
        }

        var d = result.Data;
        var viewModel = new BenhNhanChiTietLeTanViewModel
        {
            Id = d.Id,
            UserId = d.UserId,
            PatientCode = d.PatientCode,
            FullName = d.FullName,
            DateOfBirth = d.DateOfBirth,
            Gender = d.Gender,
            Phone = d.Phone,
            Email = d.Email,
            Address = d.Address,
            IdentityNumber = d.IdentityNumber,
            CreatedAt = d.CreatedAt,
            MaHoSo = d.MaHoSo,
            NhomMau = d.NhomMau,
            DiUng = d.DiUng,
            TienSuBenh = d.TienSuBenh,
            BenhManTinh = d.BenhManTinh,
            NguoiLienHe = d.NguoiLienHe,
            SdtNguoiLienHe = d.SdtNguoiLienHe,
            SoLichHen = d.SoLichHen
        };

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new BenhNhanFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        BenhNhanFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _patientService.TaoBenhNhanAsync(
            new BenhNhanCreateDto
            {
                FullName = model.FullName,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Phone = model.Phone,
                Email = model.Email,
                Address = model.Address,
                IdentityNumber = model.IdentityNumber,
                NguoiLienHe = model.NguoiLienHe,
                SdtNguoiLienHe = model.SdtNguoiLienHe
            },
            cancellationToken);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Không thể thêm bệnh nhân.");
            return View(model);
        }

        TempData["Success"] = "Thêm bệnh nhân và khởi tạo hồ sơ bệnh án thành công!";
        return RedirectToAction(nameof(Details), new { id = result.Data });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var result = await _patientService.LayBenhNhanTheoIdAsync(id, cancellationToken);
        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.Error ?? "Không tìm thấy thông tin bệnh nhân.";
            return RedirectToAction(nameof(Index));
        }

        var d = result.Data;
        var viewModel = new BenhNhanFormViewModel
        {
            Id = d.Id,
            PatientCode = d.PatientCode,
            MaHoSo = d.MaHoSo,
            CoTaiKhoan = d.UserId.HasValue,
            FullName = d.FullName,
            DateOfBirth = d.DateOfBirth,
            Gender = d.Gender,
            Phone = d.Phone,
            Email = d.Email,
            Address = d.Address,
            IdentityNumber = d.IdentityNumber,
            NguoiLienHe = d.NguoiLienHe,
            SdtNguoiLienHe = d.SdtNguoiLienHe
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        BenhNhanFormViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _patientService.CapNhatBenhNhanAsync(
            new BenhNhanUpdateDto
            {
                Id = model.Id,
                FullName = model.FullName,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Phone = model.Phone,
                Email = model.Email,
                Address = model.Address,
                IdentityNumber = model.IdentityNumber,
                NguoiLienHe = model.NguoiLienHe,
                SdtNguoiLienHe = model.SdtNguoiLienHe
            },
            cancellationToken);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Không thể cập nhật thông tin bệnh nhân.");
            return View(model);
        }

        TempData["Success"] = "Cập nhật thông tin bệnh nhân thành công!";
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }
}
