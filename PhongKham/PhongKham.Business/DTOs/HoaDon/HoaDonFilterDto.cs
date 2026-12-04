using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;

namespace PhongKham.Business.DTOs.HoaDon;

public class HoaDonFilterDto
{
    public TrangThaiHoaDon? TrangThai { get; set; }

    public DateOnly? TuNgay { get; set; }

    public DateOnly? DenNgay { get; set; }

    public string? TuKhoa { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = PagedList<HoaDonListItemDto>.DefaultPageSize;
}
