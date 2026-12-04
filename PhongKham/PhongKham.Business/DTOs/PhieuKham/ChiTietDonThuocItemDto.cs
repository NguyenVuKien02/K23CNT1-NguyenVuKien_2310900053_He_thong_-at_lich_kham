namespace PhongKham.Business.DTOs.PhieuKham;

public class ChiTietDonThuocItemDto
{
    public int Id { get; set; }

    public int MedicineId { get; set; }

    public string MedicineName { get; set; } = string.Empty;

    public string? ActiveIngredient { get; set; }

    public string Unit { get; set; } = string.Empty;

    public int StockQuantity { get; set; }

    public int SoLuong { get; set; }

    public string? LieuDung { get; set; }

    public string? CachDung { get; set; }

    public int? SoNgayDung { get; set; }

    public decimal DonGia { get; set; }

    public decimal ThanhTien { get; set; }

    public string? GhiChu { get; set; }
}
