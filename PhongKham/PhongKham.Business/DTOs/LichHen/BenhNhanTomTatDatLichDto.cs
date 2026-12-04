namespace PhongKham.Business.DTOs.LichHen;

public class BenhNhanTomTatDatLichDto
{
    public int PatientId { get; set; }

    public string PatientCode { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string? Email { get; set; }
}
