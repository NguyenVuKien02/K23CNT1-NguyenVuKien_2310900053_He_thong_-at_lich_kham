using PhongKham.Business.DTOs.PhieuKham;
using PhongKham.Common.Helpers;
using PhongKham.Common.Results;

namespace PhongKham.Business.Services;

public interface IPhieuKhamService
{
    Task<Result<int>> LayDoctorIdTheoUserIdAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DanhSachChoItemDto>> LayLichDaCheckInAsync(
        int doctorId,
        DateOnly ngay,
        CancellationToken cancellationToken = default);

    Task<Result<DanhSachChoBacSiDto>> LayDanhSachChoHomNayAsync(
        int doctorId,
        DateOnly ngay,
        CancellationToken cancellationToken = default);

    Task<Result<PagedList<PhieuKhamListItemDto>>> TimKiemPhieuKhamCuaBacSiAsync(
        int doctorId,
        PhieuKhamFilterDto filter,
        CancellationToken cancellationToken = default);

    Task<Result<int>> BatDauKhamAsync(
        int lichHenId,
        int doctorId,
        CancellationToken cancellationToken = default);

    Task<Result<PhieuKhamChiTietDto>> LayChiTietAsync(
        int phieuKhamId,
        int doctorId,
        CancellationToken cancellationToken = default);

    Task<Result> CapNhatPhieuKhamAsync(
        int phieuKhamId,
        int doctorId,
        CapNhatPhieuKhamDto dto,
        CancellationToken cancellationToken = default);

    Task<Result<int>> ThemThuocDonAsync(
        int phieuKhamId,
        int doctorId,
        ThemThuocDonDto dto,
        CancellationToken cancellationToken = default);

    Task<Result> CapNhatDongDonThuocAsync(
        int phieuKhamId,
        int doctorId,
        CapNhatDongDonThuocDto dto,
        CancellationToken cancellationToken = default);

    Task<Result> XoaDongDonThuocAsync(
        int phieuKhamId,
        int doctorId,
        int chiTietDonThuocId,
        CancellationToken cancellationToken = default);

    Task<Result> CapNhatGhiChuDonThuocAsync(
        int phieuKhamId,
        int doctorId,
        string? ghiChu,
        CancellationToken cancellationToken = default);

    Task<Result<int>> ThemChiDinhDichVuAsync(
        int phieuKhamId,
        int doctorId,
        ThemChiDinhDichVuDto dto,
        CancellationToken cancellationToken = default);

    Task<Result> CapNhatKetQuaDichVuAsync(
        int phieuKhamId,
        int doctorId,
        CapNhatKetQuaDichVuDto dto,
        CancellationToken cancellationToken = default);

    Task<Result> XoaChiDinhDichVuAsync(
        int phieuKhamId,
        int doctorId,
        int chiDinhDichVuId,
        CancellationToken cancellationToken = default);

    Task<Result> HoanTatPhieuKhamAsync(
        int phieuKhamId,
        int doctorId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ThuocLuaChonDto>> LayThuocHoatDongAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DichVuLuaChonDto>> LayDichVuHoatDongAsync(
        CancellationToken cancellationToken = default);
}
