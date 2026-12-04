using PhongKham.Business.DTOs.LichHen;

namespace PhongKham.Business.Services;

public interface ILichHenService
{
    Task<IReadOnlyList<KhungGioTrongDto>> LayKhungGioTrongAsync(
        int doctorId,
        DateOnly ngay,
        CancellationToken cancellationToken = default);
}
