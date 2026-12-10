using PhongKham.Business.DTOs.Patients;
using PhongKham.Common.Helpers;
using PhongKham.Common.Results;

namespace PhongKham.Business.Services;

public interface IPatientService
{
    Task<PagedList<BenhNhanLeTanDto>> TimKiemBenhNhanAsync(
        BenhNhanFilterDto filter,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BenhNhanTimNhanhDto>> TimNhanhBenhNhanAsync(
        string? tuKhoa,
        int maxResults = 10,
        CancellationToken cancellationToken = default);

    Task<Result<BenhNhanChiTietLeTanDto>> LayBenhNhanTheoIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Result<int>> TaoBenhNhanAsync(
        BenhNhanCreateDto dto,
        CancellationToken cancellationToken = default);

    Task<Result> CapNhatBenhNhanAsync(
        BenhNhanUpdateDto dto,
        CancellationToken cancellationToken = default);

    Task<Result<HoSoSucKhoeBenhNhanDto>> LayHoSoSucKhoeBenhNhanAsync(
        int userId,
        string? tuKhoa = null,
        DateOnly? tuNgay = null,
        DateOnly? denNgay = null,
        int page = 1,
        int pageSize = PagedList<PhieuKhamBenhNhanItemDto>.DefaultPageSize,
        CancellationToken cancellationToken = default);

    Task<Result<PhieuKhamBenhNhanChiTietDto>> LayChiTietPhieuKhamBenhNhanAsync(
        int phieuKhamId,
        int userId,
        CancellationToken cancellationToken = default);
}
