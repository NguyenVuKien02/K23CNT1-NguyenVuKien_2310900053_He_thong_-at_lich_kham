using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;

namespace PhongKham.Business.DTOs.LichHen;

public class DanhSachLichHenBenhNhanDto
{
    public PagedList<LichHenBenhNhanDto> DanhSach { get; set; } = PagedList<LichHenBenhNhanDto>.Empty();

    public IReadOnlyDictionary<TrangThaiLichHen, int> DemTheoTrangThai { get; set; } =
        new Dictionary<TrangThaiLichHen, int>();

    public int TongTatCa { get; set; }
}
