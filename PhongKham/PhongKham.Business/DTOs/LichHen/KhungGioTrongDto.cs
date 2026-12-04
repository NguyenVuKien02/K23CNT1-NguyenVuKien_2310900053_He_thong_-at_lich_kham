namespace PhongKham.Business.DTOs.LichHen;

public class KhungGioTrongDto
{
    public int LichLamViecId { get; set; }

    public int CaLamViecId { get; set; }

    public string TenCa { get; set; } = string.Empty;

    public TimeOnly GioBatDau { get; set; }

    public TimeOnly GioKetThuc { get; set; }
}
