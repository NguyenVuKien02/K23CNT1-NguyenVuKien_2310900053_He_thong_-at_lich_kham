using PhongKham.Common.Helpers;

namespace PhongKham.Business.DTOs.ThongBao;

public class DanhSachThongBaoDto
{
    public PagedList<ThongBaoDto> DanhSach { get; set; } = PagedList<ThongBaoDto>.Empty();

    public int SoChuaDoc { get; set; }

    public int TongTatCa { get; set; }
}
