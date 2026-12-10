using PhongKham.Common.Helpers;

namespace PhongKham.Business.DTOs.DanhGia;

public class DanhGiaAdminFilterDto
{
    public string? TuKhoa { get; set; }

    public int? DoctorId { get; set; }

    public int? SoSao { get; set; }

    public bool? HienThi { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = PagedList<DanhGiaAdminDto>.DefaultPageSize;
}
