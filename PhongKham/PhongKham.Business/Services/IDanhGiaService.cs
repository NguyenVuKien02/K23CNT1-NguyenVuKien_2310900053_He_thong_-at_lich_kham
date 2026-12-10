using PhongKham.Business.DTOs.DanhGia;
using PhongKham.Common.Results;

namespace PhongKham.Business.Services;

public interface IDanhGiaService
{
    Task<Result<ThongTinTaoDanhGiaDto>> LayThongTinTaoDanhGiaAsync(
        int lichHenId,
        int userId,
        CancellationToken cancellationToken = default);

    Task<Result<int>> TaoDanhGiaAsync(
        TaoDanhGiaDto dto,
        int userId,
        CancellationToken cancellationToken = default);

    Task<DanhSachDanhGiaAdminDto> TimKiemDanhGiaAdminAsync(
        DanhGiaAdminFilterDto filter,
        CancellationToken cancellationToken = default);

    Task<Result> DoiTrangThaiHienThiAsync(
        int danhGiaId,
        bool hienThi,
        CancellationToken cancellationToken = default);
}
