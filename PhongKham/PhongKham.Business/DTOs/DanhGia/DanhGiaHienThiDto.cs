namespace PhongKham.Business.DTOs.DanhGia;

public class DanhGiaHienThiDto
{
    public int Id { get; set; }

    public int SoSao { get; set; }

    public string? NhanXet { get; set; }

    public DateTime NgayDanhGia { get; set; }

    public bool HienThi { get; set; }
}
