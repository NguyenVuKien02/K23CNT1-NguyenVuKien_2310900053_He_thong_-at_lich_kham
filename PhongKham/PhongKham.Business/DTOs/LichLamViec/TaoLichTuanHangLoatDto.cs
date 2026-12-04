namespace PhongKham.Business.DTOs.LichLamViec;

public class TaoLichTuanHangLoatDto
{
    public int DoctorId { get; set; }

    public DateOnly NgayTrongTuan { get; set; }

    public List<DayOfWeek> ThuTrongTuan { get; set; } = new();

    public List<int> CaLamViecIds { get; set; } = new();

    public int SoBenhNhanToiDa { get; set; } = 8;

    public string? GhiChu { get; set; }
}
