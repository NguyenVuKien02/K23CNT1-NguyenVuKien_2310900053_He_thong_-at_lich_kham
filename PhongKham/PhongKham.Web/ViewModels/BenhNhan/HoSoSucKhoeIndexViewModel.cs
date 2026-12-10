using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;

namespace PhongKham.Web.ViewModels.BenhNhan;

public class HoSoSucKhoeIndexViewModel
{
    public string PatientCode { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public DateOnly? DateOfBirth { get; set; }

    public GioiTinh? Gender { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? IdentityNumber { get; set; }

    public string MaHoSo { get; set; } = string.Empty;

    public string? NhomMau { get; set; }

    public string? DiUng { get; set; }

    public string? TienSuBenh { get; set; }

    public string? BenhManTinh { get; set; }

    public string? TienSuGiaDinh { get; set; }

    public string? NguoiLienHe { get; set; }

    public string? SdtNguoiLienHe { get; set; }

    public DateTime NgayTaoHoSo { get; set; }

    public DateTime? NgayCapNhatHoSo { get; set; }

    public int TongLuotKham { get; set; }

    public string? TuKhoa { get; set; }

    public DateOnly? TuNgay { get; set; }

    public DateOnly? DenNgay { get; set; }

    public bool CoBoLoc =>
        !string.IsNullOrWhiteSpace(TuKhoa) ||
        TuNgay.HasValue ||
        DenNgay.HasValue;

    public PagedList<PhieuKhamBenhNhanItemViewModel> LichSuKham { get; set; } =
        PagedList<PhieuKhamBenhNhanItemViewModel>.Empty();
}
