using PhongKham.Common.Enums;

namespace PhongKham.Business.DTOs.PhieuKham;

public class PhieuKhamChiTietDto
{
    public int Id { get; set; }

    public string MaPhieuKham { get; set; } = string.Empty;

    public int HoSoBenhAnId { get; set; }

    public int? LichHenId { get; set; }

    public string? MaLichHen { get; set; }

    public int? SoThuTu { get; set; }

    public string? LyDoKham { get; set; }

    public DateOnly? NgayHen { get; set; }

    public TimeOnly? GioBatDau { get; set; }

    public TimeOnly? GioKetThuc { get; set; }

    public int DoctorId { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string SpecialtyName { get; set; } = string.Empty;

    public decimal ConsultationFee { get; set; }

    public DateTime NgayKham { get; set; }

    public string? TrieuChung { get; set; }

    public decimal? NhietDo { get; set; }

    public int? Mach { get; set; }

    public int? HuyetApTamThu { get; set; }

    public int? HuyetApTamTruong { get; set; }

    public decimal? CanNang { get; set; }

    public decimal? ChieuCao { get; set; }

    public string? ChanDoan { get; set; }

    public string? KetLuan { get; set; }

    public string? LoiDanBacSi { get; set; }

    public DateOnly? NgayTaiKham { get; set; }

    public TrangThaiPhieuKham TrangThai { get; set; }

    public DonThuocDto? DonThuoc { get; set; }

    public IReadOnlyList<ChiDinhDichVuItemDto> ChiDinhDichVus { get; set; } = Array.Empty<ChiDinhDichVuItemDto>();

    public HoaDonTomTatPhieuKhamDto? HoaDon { get; set; }

    public HoSoBenhAnTomTatDto HoSoBenhAn { get; set; } = new();

    public IReadOnlyList<LichSuKhamTomTatDto> LichSuKhamTruoc { get; set; } = Array.Empty<LichSuKhamTomTatDto>();
}
