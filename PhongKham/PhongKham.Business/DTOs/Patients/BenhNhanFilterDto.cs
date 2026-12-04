using PhongKham.Common.Helpers;

namespace PhongKham.Business.DTOs.Patients;

public class BenhNhanFilterDto
{
    public string? TuKhoa { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = PagedList<BenhNhanLeTanDto>.DefaultPageSize;
}
