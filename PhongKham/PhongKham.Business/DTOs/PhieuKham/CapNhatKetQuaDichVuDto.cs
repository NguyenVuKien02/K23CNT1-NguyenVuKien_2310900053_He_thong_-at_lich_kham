namespace PhongKham.Business.DTOs.PhieuKham;

public class CapNhatKetQuaDichVuDto
{
    public int ChiDinhDichVuId { get; set; }

    public string KetQua { get; set; } = string.Empty;

    public string? FileKetQua { get; set; }
}
