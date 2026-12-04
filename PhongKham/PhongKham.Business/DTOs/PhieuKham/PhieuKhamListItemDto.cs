using PhongKham.Common.Enums;

namespace PhongKham.Business.DTOs.PhieuKham;

public class PhieuKhamListItemDto
{
    public int Id { get; set; }

    public string MaPhieuKham { get; set; } = string.Empty;

    public DateTime NgayKham { get; set; }

    public TrangThaiPhieuKham TrangThai { get; set; }

    public int? LichHenId { get; set; }

    public string? MaLichHen { get; set; }

    public int? SoThuTu { get; set; }

    public int PatientId { get; set; }

    public string PatientCode { get; set; } = string.Empty;

    public string PatientName { get; set; } = string.Empty;

    public string? PatientPhone { get; set; }

    public string? ChanDoan { get; set; }

    public bool CoDonThuoc { get; set; }

    public int SoDichVu { get; set; }

    public string? MaHoaDon { get; set; }
}
