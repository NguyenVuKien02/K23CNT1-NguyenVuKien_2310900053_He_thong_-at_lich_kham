namespace PhongKham.Business.DTOs.LichLamViec;

public class LichLamViecTuanAdminDto
{
    public DateOnly TuNgay { get; set; }

    public DateOnly DenNgay { get; set; }

    public int? DoctorId { get; set; }

    public IReadOnlyList<LichLamViecItemDto> DanhSach { get; set; } = Array.Empty<LichLamViecItemDto>();
}
