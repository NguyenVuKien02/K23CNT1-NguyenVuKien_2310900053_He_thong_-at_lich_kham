using PhongKham.Common.Enums;

namespace PhongKham.Business.DTOs.LichHen;

public class DatLichTrucTiepDto
{
    public int? PatientId { get; set; }

    public string? FullName { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public GioiTinh? Gender { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? IdentityNumber { get; set; }

    public int DoctorId { get; set; }

    public int LichLamViecId { get; set; }

    public DateOnly NgayHen { get; set; }

    public TimeOnly GioBatDau { get; set; }

    public string? LyDoKham { get; set; }

    public bool CheckInNgay { get; set; }
}
