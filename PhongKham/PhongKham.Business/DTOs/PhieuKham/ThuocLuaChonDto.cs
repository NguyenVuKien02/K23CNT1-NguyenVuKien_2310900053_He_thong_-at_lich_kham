namespace PhongKham.Business.DTOs.PhieuKham;

public class ThuocLuaChonDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? ActiveIngredient { get; set; }

    public string Unit { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public string CategoryName { get; set; } = string.Empty;
}
