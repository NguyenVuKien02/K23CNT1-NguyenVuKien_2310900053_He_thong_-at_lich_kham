using PhongKham.Common.Enums;

namespace PhongKham.Business.DTOs.LichHen;

public class KetQuaDatLichTrucTiepDto
{
    public int LichHenId { get; set; }

    public string MaLichHen { get; set; } = string.Empty;

    public int PatientId { get; set; }

    public string PatientCode { get; set; } = string.Empty;

    public string PatientName { get; set; } = string.Empty;

    public TrangThaiLichHen TrangThai { get; set; }

    public int? SoThuTu { get; set; }
}
