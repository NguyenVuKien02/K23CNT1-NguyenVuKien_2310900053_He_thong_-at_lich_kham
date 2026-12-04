using PhongKham.Common.Enums;

namespace PhongKham.Business.DTOs.PhieuKham;

public class ChiDinhDichVuItemDto
{
    public int Id { get; set; }

    public int DichVuId { get; set; }

    public string MaDichVu { get; set; } = string.Empty;

    public string TenDichVu { get; set; } = string.Empty;

    public LoaiDichVu LoaiDichVu { get; set; }

    public int SoLuong { get; set; }

    public decimal DonGia { get; set; }

    public decimal ThanhTien { get; set; }

    public TrangThaiChiDinh TrangThai { get; set; }

    public string? KetQua { get; set; }

    public string? FileKetQua { get; set; }

    public DateTime NgayChiDinh { get; set; }

    public DateTime? NgayCoKetQua { get; set; }

    public string? GhiChu { get; set; }
}
