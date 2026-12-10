namespace PhongKham.Business.DTOs.DanhGia;

public class DanhGiaAdminDto
{
    public int Id { get; set; }

    public int LichHenId { get; set; }

    public string MaLichHen { get; set; } = string.Empty;

    public DateOnly NgayHen { get; set; }

    public int PatientId { get; set; }

    public string PatientCode { get; set; } = string.Empty;

    public string PatientName { get; set; } = string.Empty;

    public int DoctorId { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string? DoctorDegree { get; set; }

    public string SpecialtyName { get; set; } = string.Empty;

    public int SoSao { get; set; }

    public string? NhanXet { get; set; }

    public DateTime NgayDanhGia { get; set; }

    public bool HienThi { get; set; }
}
