namespace PhongKham.Business.DTOs.PhieuKham;

public class CapNhatPhieuKhamDto
{
    public string? TrieuChung { get; set; }

    public decimal? NhietDo { get; set; }

    public int? Mach { get; set; }

    public int? HuyetApTamThu { get; set; }

    public int? HuyetApTamTruong { get; set; }

    public decimal? CanNang { get; set; }

    public decimal? ChieuCao { get; set; }

    public string? ChanDoan { get; set; }

    public string? KetLuan { get; set; }

    public string? LoiDanBacSi { get; set; }

    public DateOnly? NgayTaiKham { get; set; }
}
