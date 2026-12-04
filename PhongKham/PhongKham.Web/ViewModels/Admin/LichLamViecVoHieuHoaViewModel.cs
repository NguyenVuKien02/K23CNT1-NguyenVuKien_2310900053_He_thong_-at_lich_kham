namespace PhongKham.Web.ViewModels.Admin;

public class LichLamViecVoHieuHoaViewModel
{
    public int Id { get; set; }

    public int DoctorId { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string SpecialtyName { get; set; } = string.Empty;

    public string TenCa { get; set; } = string.Empty;

    public TimeOnly GioBatDau { get; set; }

    public TimeOnly GioKetThuc { get; set; }

    public DateOnly NgayLam { get; set; }

    public int SoBenhNhanToiDa { get; set; }

    public string? GhiChu { get; set; }

    public DateOnly? ReturnNgay { get; set; }

    public int? FilterDoctorId { get; set; }

    public List<LichHenBiAnhHuongViewModel> LichHenBiAnhHuong { get; set; } = new();
}
