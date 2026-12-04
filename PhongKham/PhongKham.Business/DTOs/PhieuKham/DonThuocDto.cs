namespace PhongKham.Business.DTOs.PhieuKham;

public class DonThuocDto
{
    public int Id { get; set; }

    public int PhieuKhamId { get; set; }

    public DateTime NgayKeDon { get; set; }

    public string? GhiChu { get; set; }

    public IReadOnlyList<ChiTietDonThuocItemDto> ChiTiet { get; set; } = Array.Empty<ChiTietDonThuocItemDto>();

    public decimal TongTienThuoc { get; set; }
}
