namespace PhongKham.Business.DTOs.LichLamViec;

public class VoHieuHoaLichLamViecDto
{
    public int Id { get; set; }

    public int DoctorId { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string SpecialtyName { get; set; } = string.Empty;

    public int CaLamViecId { get; set; }

    public string TenCa { get; set; } = string.Empty;

    public TimeOnly GioBatDau { get; set; }

    public TimeOnly GioKetThuc { get; set; }

    public DateOnly NgayLam { get; set; }

    public int SoBenhNhanToiDa { get; set; }

    public bool ConHieuLuc { get; set; }

    public string? GhiChu { get; set; }

    public IReadOnlyList<LichHenBiAnhHuongDto> LichHenBiAnhHuong { get; set; } = Array.Empty<LichHenBiAnhHuongDto>();
}
