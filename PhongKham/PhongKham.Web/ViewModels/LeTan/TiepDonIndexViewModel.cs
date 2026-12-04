using Microsoft.AspNetCore.Mvc.Rendering;
using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;

namespace PhongKham.Web.ViewModels.LeTan;

public class TiepDonIndexViewModel
{
    public DateOnly NgayTiepDon { get; set; }

    public int? DoctorId { get; set; }

    public TrangThaiLichHen? TrangThai { get; set; }

    public string? TuKhoa { get; set; }

    public IReadOnlyList<SelectListItem> BacSiOptions { get; set; } = Array.Empty<SelectListItem>();

    public PagedList<LichHenLeTanItemViewModel> DanhSach { get; set; } = PagedList<LichHenLeTanItemViewModel>.Empty();

    public int SoChoXacNhan { get; set; }

    public int SoChoCheckIn { get; set; }

    public int SoDaCheckIn { get; set; }

    public int SoDangKham { get; set; }

    public int SoHoanThanh { get; set; }

    public int SoVangMat { get; set; }

    public int? SoThuTuCaoNhatCuaBacSi { get; set; }

    public bool CoBoLoc =>
        DoctorId.HasValue ||
        TrangThai.HasValue ||
        !string.IsNullOrWhiteSpace(TuKhoa);
}
