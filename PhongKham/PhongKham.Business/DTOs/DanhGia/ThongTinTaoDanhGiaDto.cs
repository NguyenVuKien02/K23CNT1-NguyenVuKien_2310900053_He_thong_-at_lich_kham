namespace PhongKham.Business.DTOs.DanhGia;

public class ThongTinTaoDanhGiaDto
{
    public int LichHenId { get; set; }

    public string MaLichHen { get; set; } = string.Empty;

    public int DoctorId { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string? DoctorDegree { get; set; }

    public string? DoctorAvatarUrl { get; set; }

    public string SpecialtyName { get; set; } = string.Empty;

    public DateOnly NgayHen { get; set; }

    public TimeOnly GioBatDau { get; set; }

    public TimeOnly GioKetThuc { get; set; }
}
