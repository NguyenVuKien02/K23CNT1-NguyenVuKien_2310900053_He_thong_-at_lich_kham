using System.Security.Claims;
using PhongKham.Business.DTOs.PhieuKham;
using PhongKham.Web.ViewModels.BacSi;

namespace PhongKham.Web.Areas.BacSi.Controllers;

internal static class BacSiControllerHelper
{
    public static int GetCurrentUserId(ClaimsPrincipal user)
    {
        var rawId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(rawId, out var userId) ? userId : 0;
    }

    public static string NormalizeTab(string? tab) => tab?.Trim().ToLowerInvariant() switch
    {
        "don-thuoc" => "don-thuoc",
        "dich-vu" => "dich-vu",
        _ => "thong-tin"
    };

    public static DanhSachChoItemViewModel MapDanhSachChoItem(DanhSachChoItemDto dto) => new()
    {
        LichHenId = dto.LichHenId,
        MaLichHen = dto.MaLichHen,
        SoThuTu = dto.SoThuTu,
        NgayHen = dto.NgayHen,
        GioBatDau = dto.GioBatDau,
        GioKetThuc = dto.GioKetThuc,
        TenCa = dto.TenCa,
        PatientId = dto.PatientId,
        PatientCode = dto.PatientCode,
        PatientName = dto.PatientName,
        PatientGender = dto.PatientGender,
        PatientDateOfBirth = dto.PatientDateOfBirth,
        PatientPhone = dto.PatientPhone,
        LyDoKham = dto.LyDoKham,
        TrangThai = dto.TrangThai,
        PhieuKhamId = dto.PhieuKhamId,
        MaPhieuKham = dto.MaPhieuKham
    };

    public static PhieuKhamChiTietViewModel MapPhieuKhamChiTiet(
        PhieuKhamChiTietDto dto,
        IReadOnlyList<ThuocLuaChonDto> thuocOptions,
        IReadOnlyList<DichVuLuaChonDto> dichVuOptions,
        string? activeTab = null) => new()
        {
            Id = dto.Id,
            MaPhieuKham = dto.MaPhieuKham,
            LichHenId = dto.LichHenId,
            MaLichHen = dto.MaLichHen,
            SoThuTu = dto.SoThuTu,
            LyDoKham = dto.LyDoKham,
            NgayHen = dto.NgayHen,
            GioBatDau = dto.GioBatDau,
            GioKetThuc = dto.GioKetThuc,
            DoctorName = dto.DoctorName,
            SpecialtyName = dto.SpecialtyName,
            ConsultationFee = dto.ConsultationFee,
            NgayKham = dto.NgayKham,
            TrangThai = dto.TrangThai,
            ActiveTab = NormalizeTab(activeTab),
            ThongTinKham = new ThongTinKhamFormViewModel
            {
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
                NgayTaiKham = dto.NgayTaiKham
            },
            DonThuoc = dto.DonThuoc,
            ChiDinhDichVus = dto.ChiDinhDichVus,
            HoaDon = dto.HoaDon,
            HoSoBenhAn = dto.HoSoBenhAn,
            LichSuKhamTruoc = dto.LichSuKhamTruoc,
            ThuocOptions = thuocOptions,
            DichVuOptions = dichVuOptions
        };
}
