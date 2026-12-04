namespace PhongKham.Business.DTOs.LichHen;

public class DoiLichDto
{
    public int LichHenCuId { get; set; }

    public int DoctorId { get; set; }

    public int LichLamViecId { get; set; }

    public DateOnly NgayHen { get; set; }

    public TimeOnly GioBatDau { get; set; }

    public string? LyDoKham { get; set; }

    public string? LyDoDoiLich { get; set; }
}
