using PhongKham.Business.DTOs.LichHen;
using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;
using PhongKham.Common.Results;

namespace PhongKham.Business.Services;

public interface ILichHenService
{
    Task<IReadOnlyList<KhungGioTrongDto>> LayKhungGioTrongAsync(
        int doctorId,
        DateOnly ngay,
        CancellationToken cancellationToken = default);

    Task<Result<int>> DatLichAsync(
        DatLichDto dto,
        int userId,
        CancellationToken cancellationToken = default);

    Task<Result> HuyLichAsync(
        int lichHenId,
        int userId,
        string lyDo,
        CancellationToken cancellationToken = default);

    Task<Result<int>> DoiLichAsync(
        DoiLichDto dto,
        int userId,
        CancellationToken cancellationToken = default);

    Task<Result<DanhSachLichHenBenhNhanDto>> LayLichCuaBenhNhanAsync(
        int userId,
        TrangThaiLichHen? trangThai = null,
        int page = 1,
        int pageSize = PagedList<LichHenBenhNhanDto>.DefaultPageSize,
        CancellationToken cancellationToken = default);

    Task<Result<LichHenChiTietBenhNhanDto>> LayChiTietCuaBenhNhanAsync(
        int lichHenId,
        int userId,
        CancellationToken cancellationToken = default);

    Task<Result<BenhNhanTomTatDatLichDto>> LayThongTinBenhNhanDatLichAsync(
        int userId,
        CancellationToken cancellationToken = default);

    // Receptionist (LeTan)
    Task<DanhSachLichHenLeTanDto> TimKiemAsync(
        LichHenFilterDto filter,
        int page = 1,
        int pageSize = PagedList<LichHenLeTanDto>.DefaultPageSize,
        CancellationToken cancellationToken = default);

    Task<Result<LichHenChiTietLeTanDto>> LayChiTietLeTanAsync(
        int lichHenId,
        CancellationToken cancellationToken = default);

    Task<DanhSachTiepDonDto> LayDanhSachTiepDonHomNayAsync(
        int? doctorId = null,
        TrangThaiLichHen? trangThai = null,
        string? tuKhoa = null,
        int page = 1,
        int pageSize = PagedList<LichHenLeTanDto>.DefaultPageSize,
        CancellationToken cancellationToken = default);

    Task<Result> XacNhanAsync(
        int lichHenId,
        int userId,
        CancellationToken cancellationToken = default);

    Task<Result> TuChoiAsync(
        int lichHenId,
        int userId,
        string lyDo,
        CancellationToken cancellationToken = default);

    Task<Result<int>> CheckInAsync(
        int lichHenId,
        int userId,
        CancellationToken cancellationToken = default);

    Task<Result> DanhDauVangMatAsync(
        int lichHenId,
        int userId,
        CancellationToken cancellationToken = default);

    Task<Result<KetQuaDatLichTrucTiepDto>> DatLichTrucTiepAsync(
        DatLichTrucTiepDto dto,
        int userId,
        CancellationToken cancellationToken = default);
}
