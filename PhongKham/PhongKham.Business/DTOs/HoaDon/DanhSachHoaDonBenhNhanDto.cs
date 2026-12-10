using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;

namespace PhongKham.Business.DTOs.HoaDon;

public class DanhSachHoaDonBenhNhanDto
{
    public PagedList<HoaDonListItemDto> DanhSach { get; set; } = PagedList<HoaDonListItemDto>.Empty();

    public IReadOnlyDictionary<TrangThaiHoaDon, int> DemTheoTrangThai { get; set; } =
        new Dictionary<TrangThaiHoaDon, int>();

    public int TongTatCa { get; set; }
}
