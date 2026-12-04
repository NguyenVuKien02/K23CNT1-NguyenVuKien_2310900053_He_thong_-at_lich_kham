using PhongKham.Common.Enums;

namespace PhongKham.Business.DTOs.LichLamViec;

public class LichHenBiAnhHuongDto
{
    public int Id { get; set; }

    public string MaLichHen { get; set; } = string.Empty;

    public string PatientName { get; set; } = string.Empty;

    public string? PatientPhone { get; set; }

    public DateOnly NgayHen { get; set; }

    public TimeOnly GioBatDau { get; set; }

    public TimeOnly GioKetThuc { get; set; }

    public TrangThaiLichHen TrangThai { get; set; }

    public int? SoThuTu { get; set; }
}
