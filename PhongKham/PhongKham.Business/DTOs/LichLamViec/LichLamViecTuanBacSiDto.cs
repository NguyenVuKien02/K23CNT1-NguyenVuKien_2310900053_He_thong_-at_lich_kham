namespace PhongKham.Business.DTOs.LichLamViec;

public class LichLamViecTuanBacSiDto
{
    public int DoctorId { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string SpecialtyName { get; set; } = string.Empty;

    public DateOnly TuNgay { get; set; }

    public DateOnly DenNgay { get; set; }

    public IReadOnlyList<LichLamViecItemDto> DanhSach { get; set; } = Array.Empty<LichLamViecItemDto>();
}
