using PhongKham.Business.DTOs.PhieuKham;
using PhongKham.Common.Enums;

namespace PhongKham.Web.ViewModels.BacSi;

public class PhieuKhamChiTietViewModel
{
    public int Id { get; set; }

    public string MaPhieuKham { get; set; } = string.Empty;

    public int? LichHenId { get; set; }

    public string? MaLichHen { get; set; }

    public int? SoThuTu { get; set; }

    public string? LyDoKham { get; set; }

    public DateOnly? NgayHen { get; set; }

    public TimeOnly? GioBatDau { get; set; }

    public TimeOnly? GioKetThuc { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string SpecialtyName { get; set; } = string.Empty;

    public decimal ConsultationFee { get; set; }

    public DateTime NgayKham { get; set; }

    public TrangThaiPhieuKham TrangThai { get; set; }

    public bool IsReadOnly => TrangThai != TrangThaiPhieuKham.DangKham;

    public string ActiveTab { get; set; } = "thong-tin";

    public ThongTinKhamFormViewModel ThongTinKham { get; set; } = new();

    public DonThuocDto? DonThuoc { get; set; }

    public ThemThuocDonFormViewModel ThemThuoc { get; set; } = new();

    public IReadOnlyList<ChiDinhDichVuItemDto> ChiDinhDichVus { get; set; } = Array.Empty<ChiDinhDichVuItemDto>();

    public ThemChiDinhDichVuFormViewModel ThemDichVu { get; set; } = new();

    public HoaDonTomTatPhieuKhamDto? HoaDon { get; set; }

    public HoSoBenhAnTomTatDto HoSoBenhAn { get; set; } = new();

    public IReadOnlyList<LichSuKhamTomTatDto> LichSuKhamTruoc { get; set; } = Array.Empty<LichSuKhamTomTatDto>();

    public IReadOnlyList<ThuocLuaChonDto> ThuocOptions { get; set; } = Array.Empty<ThuocLuaChonDto>();

    public IReadOnlyList<DichVuLuaChonDto> DichVuOptions { get; set; } = Array.Empty<DichVuLuaChonDto>();
}
