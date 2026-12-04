namespace PhongKham.Business.DTOs.LichLamViec;

public class KetQuaTaoLichHangLoatDto
{
    public int SoLichDaTao { get; set; }

    public int SoLichBoQuaTrung { get; set; }

    public List<string> ChiTietTrung { get; set; } = new();
}
