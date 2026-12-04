using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhongKham.Business.DTOs.LichHen;
using PhongKham.Business.Services;
using PhongKham.Common.Constants;
using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;
using PhongKham.Web.ViewModels.LeTan;

namespace PhongKham.Web.Areas.LeTan.Controllers;

[Area("LeTan")]
[Authorize(Roles = RoleNames.Receptionist)]
public class TiepDonController : Controller
{
    private readonly ILichHenService _lichHenService;
    private readonly ILichLamViecService _lichLamViecService;

    public TiepDonController(
        ILichHenService lichHenService,
        ILichLamViecService lichLamViecService)
    {
        _lichHenService = lichHenService;
        _lichLamViecService = lichLamViecService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        int? doctorId = null,
        TrangThaiLichHen? trangThai = null,
        string? tuKhoa = null,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var dto = await _lichHenService.LayDanhSachTiepDonHomNayAsync(
            doctorId,
            trangThai,
            tuKhoa,
            page,
            PagedList<LichHenLeTanDto>.DefaultPageSize,
            cancellationToken);

        var items = dto.DanhSach.Items
            .Select(LeTanControllerHelper.MapLichHenItem)
            .ToList();

        var viewModel = new TiepDonIndexViewModel
        {
            NgayTiepDon = dto.NgayTiepDon,
            DoctorId = doctorId,
            TrangThai = trangThai,
            TuKhoa = tuKhoa?.Trim(),
            BacSiOptions = await LeTanControllerHelper.LayBacSiOptionsAsync(
                _lichLamViecService,
                doctorId,
                chiHoatDong: true,
                cancellationToken),
            DanhSach = new PagedList<LichHenLeTanItemViewModel>(
                items,
                dto.DanhSach.TotalCount,
                dto.DanhSach.PageIndex,
                dto.DanhSach.PageSize),
            SoChoXacNhan = dto.SoChoXacNhan,
            SoChoCheckIn = dto.SoChoCheckIn,
            SoDaCheckIn = dto.SoDaCheckIn,
            SoDangKham = dto.SoDangKham,
            SoHoanThanh = dto.SoHoanThanh,
            SoVangMat = dto.SoVangMat,
            SoThuTuCaoNhatCuaBacSi = dto.SoThuTuCaoNhatCuaBacSi
        };

        return View(viewModel);
    }
}
