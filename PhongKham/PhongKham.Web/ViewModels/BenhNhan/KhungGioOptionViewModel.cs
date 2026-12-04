namespace PhongKham.Web.ViewModels.BenhNhan;

public class KhungGioOptionViewModel
{
    public int LichLamViecId { get; set; }

    public int CaLamViecId { get; set; }

    public string TenCa { get; set; } = string.Empty;

    public TimeOnly GioBatDau { get; set; }

    public TimeOnly GioKetThuc { get; set; }

    public string GioBatDauValue => GioBatDau.ToString("HH:mm");

    public string KhungGioHienThi => $"{GioBatDau:HH:mm} - {GioKetThuc:HH:mm}";
}
