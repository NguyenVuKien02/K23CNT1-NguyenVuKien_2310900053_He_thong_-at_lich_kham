using PhongKham.Common.Enums;

namespace PhongKham.Business.DTOs.PhieuKham;

public class LichSuKhamTomTatDto
{
    public int PhieuKhamId { get; set; }

    public string MaPhieuKham { get; set; } = string.Empty;

    public DateTime NgayKham { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string SpecialtyName { get; set; } = string.Empty;

    public TrangThaiPhieuKham TrangThai { get; set; }

    public string? TrieuChung { get; set; }

    public string? ChanDoan { get; set; }

    public string? KetLuan { get; set; }

    public string? LoiDanBacSi { get; set; }

    public DateOnly? NgayTaiKham { get; set; }

    public IReadOnlyList<string> DonThuocTomTat { get; set; } = Array.Empty<string>();

    public IReadOnlyList<string> DichVuTomTat { get; set; } = Array.Empty<string>();
}
