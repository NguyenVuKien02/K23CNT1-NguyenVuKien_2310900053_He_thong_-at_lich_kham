namespace PhongKham.Business.DTOs.LichHen;

public class DatLichDto
{
    public int DoctorId { get; set; }

    public int LichLamViecId { get; set; }

    public DateOnly NgayHen { get; set; }

    public TimeOnly GioBatDau { get; set; }

    public string? LyDoKham { get; set; }
}
