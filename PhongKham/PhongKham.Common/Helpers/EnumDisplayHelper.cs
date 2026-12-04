using PhongKham.Common.Constants;
using PhongKham.Common.Enums;

namespace PhongKham.Common.Helpers;

public static class EnumDisplayHelper
{
    public static string TenLoaiDichVu(LoaiDichVu loai) => loai switch
    {
        LoaiDichVu.Kham => "Khám bệnh",
        LoaiDichVu.XetNghiem => "Xét nghiệm",
        LoaiDichVu.ChanDoanHinhAnh => "Chẩn đoán hình ảnh",
        LoaiDichVu.ThuThuat => "Thủ thuật",
        _ => "Khác"
    };

    public static string TenGioiTinh(GioiTinh? gioiTinh) => gioiTinh switch
    {
        GioiTinh.Nam => "Nam",
        GioiTinh.Nu => "Nữ",
        GioiTinh.Khac => "Khác",
        _ => "Chưa cập nhật"
    };

    public static string TenThuTrongTuan(DayOfWeek dayOfWeek) => dayOfWeek switch
    {
        DayOfWeek.Monday => "Thứ 2",
        DayOfWeek.Tuesday => "Thứ 3",
        DayOfWeek.Wednesday => "Thứ 4",
        DayOfWeek.Thursday => "Thứ 5",
        DayOfWeek.Friday => "Thứ 6",
        DayOfWeek.Saturday => "Thứ 7",
        DayOfWeek.Sunday => "Chủ nhật",
        _ => string.Empty
    };

    public static string TenVaiTro(string? roleName) => roleName switch
    {
        RoleNames.Admin => "Quản trị viên",
        RoleNames.Receptionist => "Lễ tân",
        RoleNames.Doctor => "Bác sĩ",
        RoleNames.Patient => "Bệnh nhân",
        _ => roleName ?? "Chưa xác định"
    };

    public static string TenTrangThaiLichHen(TrangThaiLichHen trangThai) => trangThai switch
    {
        TrangThaiLichHen.ChoXacNhan => "Chờ xác nhận",
        TrangThaiLichHen.DaXacNhan => "Đã xác nhận",
        TrangThaiLichHen.DaCheckIn => "Đã check-in",
        TrangThaiLichHen.DangKham => "Đang khám",
        TrangThaiLichHen.HoanThanh => "Hoàn thành",
        TrangThaiLichHen.DaHuy => "Đã hủy",
        TrangThaiLichHen.VangMat => "Vắng mặt",
        _ => trangThai.ToString()
    };

    public static string TenHinhThucDat(HinhThucDat hinhThucDat) => hinhThucDat switch
    {
        HinhThucDat.Online => "Đặt trực tuyến",
        HinhThucDat.TrucTiep => "Đặt trực tiếp tại quầy",
        _ => hinhThucDat.ToString()
    };

    public static string TenTrangThaiPhieuKham(TrangThaiPhieuKham trangThai) => trangThai switch
    {
        TrangThaiPhieuKham.DangKham => "Đang khám",
        TrangThaiPhieuKham.HoanThanh => "Hoàn thành",
        _ => trangThai.ToString()
    };

    public static string TenTrangThaiChiDinh(TrangThaiChiDinh trangThai) => trangThai switch
    {
        TrangThaiChiDinh.ChoThucHien => "Chờ thực hiện",
        TrangThaiChiDinh.DaCoKetQua => "Đã có kết quả",
        _ => trangThai.ToString()
    };

    public static string TenTrangThaiHoaDon(TrangThaiHoaDon trangThai) => trangThai switch
    {
        TrangThaiHoaDon.ChuaThanhToan => "Chưa thanh toán",
        TrangThaiHoaDon.DaThanhToan => "Đã thanh toán",
        TrangThaiHoaDon.DaHuy => "Đã hủy",
        _ => trangThai.ToString()
    };

    public static string TenPhuongThucThanhToan(PhuongThucThanhToan? phuongThuc) => phuongThuc switch
    {
        PhuongThucThanhToan.TienMat => "Tiền mặt",
        PhuongThucThanhToan.ChuyenKhoan => "Chuyển khoản",
        PhuongThucThanhToan.The => "Thẻ",
        PhuongThucThanhToan.ViDienTu => "Ví điện tử",
        null => "Chưa chọn",
        _ => phuongThuc.ToString() ?? "Chưa chọn"
    };

    public static string TenLoaiMucHoaDon(LoaiMucHoaDon loaiMuc) => loaiMuc switch
    {
        LoaiMucHoaDon.PhiKham => "Phí khám",
        LoaiMucHoaDon.Thuoc => "Thuốc",
        LoaiMucHoaDon.DichVu => "Dịch vụ",
        _ => loaiMuc.ToString()
    };
}
