namespace PhongKham.Business.DTOs.LichLamViec;

public class TaoLichLamViecDto
{
    public int DoctorId { get; set; }

    public int CaLamViecId { get; set; }

    public DateOnly NgayLam { get; set; }

    public int SoBenhNhanToiDa { get; set; } = 8;

    public string? GhiChu { get; set; }
}
