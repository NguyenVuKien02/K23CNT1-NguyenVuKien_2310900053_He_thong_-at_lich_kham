using PhongKham.Common.Enums;

namespace PhongKham.Business.DTOs.PhieuKham;

public class DichVuLuaChonDto
{
    public int Id { get; set; }

    public string MaDichVu { get; set; } = string.Empty;

    public string TenDichVu { get; set; } = string.Empty;

    public LoaiDichVu LoaiDichVu { get; set; }

    public decimal DonGia { get; set; }
}
