using PhongKham.Business.DTOs.HoaDon;
using PhongKham.Common.Enums;
using PhongKham.Common.Results;

namespace PhongKham.Business.Services;

public interface IHoaDonService
{
    Task<Result<int>> LayStaffIdTheoUserIdAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<Result<int>> TaoHoaDonTuPhieuKhamAsync(
        int phieuKhamId,
        CancellationToken cancellationToken = default);

    Task<Result<HoaDonChiTietDto>> LayChiTietAsync(
        int hoaDonId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HoaDonListItemDto>> LayDanhSachChuaThanhToanAsync(
        CancellationToken cancellationToken = default);

    Task<DanhSachHoaDonLeTanDto> TimKiemAsync(
        HoaDonFilterDto filter,
        CancellationToken cancellationToken = default);

    Task<Result> ApDungGiamGiaAsync(
        int hoaDonId,
        decimal giamGia,
        CancellationToken cancellationToken = default);

    Task<Result> ThanhToanAsync(
        int hoaDonId,
        PhuongThucThanhToan phuongThuc,
        int staffId,
        CancellationToken cancellationToken = default);

    Task<Result> HuyHoaDonAsync(
        int hoaDonId,
        string? lyDo = null,
        CancellationToken cancellationToken = default);

    Task<Result<DanhSachHoaDonBenhNhanDto>> LayDanhSachCuaBenhNhanAsync(
        int userId,
        HoaDonFilterDto filter,
        CancellationToken cancellationToken = default);

    Task<Result<HoaDonChiTietDto>> LayChiTietCuaBenhNhanAsync(
        int hoaDonId,
        int userId,
        CancellationToken cancellationToken = default);
}
