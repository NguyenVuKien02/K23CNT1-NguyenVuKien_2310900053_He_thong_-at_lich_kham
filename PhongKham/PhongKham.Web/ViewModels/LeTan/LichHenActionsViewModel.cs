using PhongKham.Common.Enums;

namespace PhongKham.Web.ViewModels.LeTan;

public class LichHenActionsViewModel
{
    public LichHenLeTanItemViewModel Item { get; set; } = null!;

    public string ReturnTo { get; set; } = "LichHen";

    public DateOnly? FilterNgayHen { get; set; }

    public int? FilterDoctorId { get; set; }

    public TrangThaiLichHen? FilterTrangThai { get; set; }

    public string? FilterTuKhoa { get; set; }

    public int FilterPage { get; set; } = 1;

    public bool FullWidthMobile { get; set; }
}
