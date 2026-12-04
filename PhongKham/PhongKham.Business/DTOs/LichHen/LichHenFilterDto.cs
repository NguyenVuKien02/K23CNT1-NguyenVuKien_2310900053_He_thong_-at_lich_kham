using PhongKham.Common.Enums;

namespace PhongKham.Business.DTOs.LichHen;

public class LichHenFilterDto
{
    public DateOnly? NgayHen { get; set; }

    public int? DoctorId { get; set; }

    public TrangThaiLichHen? TrangThai { get; set; }

    public string? TuKhoa { get; set; }
}
