using PhongKham.Common.Helpers;

namespace PhongKham.Business.DTOs.LichHen;

public class DanhSachTiepDonDto
{
    public DateOnly NgayTiepDon { get; set; }

    public PagedList<LichHenLeTanDto> DanhSach { get; set; } = PagedList<LichHenLeTanDto>.Empty();

    public int SoChoXacNhan { get; set; }

    public int SoChoCheckIn { get; set; }

    public int SoDaCheckIn { get; set; }

    public int SoDangKham { get; set; }

    public int SoHoanThanh { get; set; }

    public int SoVangMat { get; set; }

    public int? SoThuTuCaoNhatCuaBacSi { get; set; }
}
