namespace PhongKham.Business.DTOs.PhieuKham;

public class DanhSachChoBacSiDto
{
    public int DoctorId { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string SpecialtyName { get; set; } = string.Empty;

    public DateOnly Ngay { get; set; }

    public IReadOnlyList<DanhSachChoItemDto> DanhSachCho { get; set; } = Array.Empty<DanhSachChoItemDto>();

    public IReadOnlyList<DanhSachChoItemDto> DanhSachDangKham { get; set; } = Array.Empty<DanhSachChoItemDto>();
}
