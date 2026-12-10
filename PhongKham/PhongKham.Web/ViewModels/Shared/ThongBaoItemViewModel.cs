using PhongKham.Common.Enums;

namespace PhongKham.Web.ViewModels.Shared;

public class ThongBaoItemViewModel
{
    public int Id { get; set; }

    public int? LichHenId { get; set; }

    public string TieuDe { get; set; } = string.Empty;

    public string? NoiDung { get; set; }

    public LoaiThongBao LoaiThongBao { get; set; }

    public bool DaDoc { get; set; }

    public DateTime NgayTao { get; set; }
}
