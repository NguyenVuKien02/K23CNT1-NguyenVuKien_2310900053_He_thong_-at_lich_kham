using PhongKham.Common.Enums;

namespace PhongKham.Business.DTOs.LichHen;

public class LichSuLichHenDto
{
    public int Id { get; set; }

    public TrangThaiLichHen? TrangThaiCu { get; set; }

    public TrangThaiLichHen TrangThaiMoi { get; set; }

    public string NguoiThayDoi { get; set; } = string.Empty;

    public string? GhiChu { get; set; }

    public DateTime ThoiGian { get; set; }
}
