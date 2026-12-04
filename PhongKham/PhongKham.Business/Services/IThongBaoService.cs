using PhongKham.Business.DTOs.ThongBao;
using PhongKham.Common.Enums;
using PhongKham.Common.Results;

namespace PhongKham.Business.Services;

public interface IThongBaoService
{
    Task<Result> TaoThongBaoAsync(
        int userId,
        string tieuDe,
        string? noiDung,
        LoaiThongBao loai,
        int? lichHenId = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ThongBaoDto>> LayThongBaoAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<int> DemChuaDocAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<Result> DanhDauDaDocAsync(
        int thongBaoId,
        int userId,
        CancellationToken cancellationToken = default);
}
