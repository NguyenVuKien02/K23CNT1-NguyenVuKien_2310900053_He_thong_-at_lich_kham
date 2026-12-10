using PhongKham.Common.Helpers;

namespace PhongKham.Business.DTOs.DanhGia;

public class DanhSachDanhGiaAdminDto
{
    public PagedList<DanhGiaAdminDto> DanhSach { get; set; } = PagedList<DanhGiaAdminDto>.Empty();

    public int TongTatCa { get; set; }

    public int TongHienThi { get; set; }

    public int TongAn { get; set; }
}
