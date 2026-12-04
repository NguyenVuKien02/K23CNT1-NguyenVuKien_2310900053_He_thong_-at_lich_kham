using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;

namespace PhongKham.Business.DTOs.LichHen;

public class DanhSachLichHenLeTanDto
{
    public PagedList<LichHenLeTanDto> DanhSach { get; set; } = PagedList<LichHenLeTanDto>.Empty();

    public IReadOnlyDictionary<TrangThaiLichHen, int> DemTheoTrangThai { get; set; } =
        new Dictionary<TrangThaiLichHen, int>();

    public int TongTatCa { get; set; }
}
