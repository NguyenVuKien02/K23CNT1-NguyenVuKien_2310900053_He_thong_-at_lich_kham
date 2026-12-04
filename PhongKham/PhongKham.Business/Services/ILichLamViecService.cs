using PhongKham.Business.DTOs.LichLamViec;
using PhongKham.Common.Results;

namespace PhongKham.Business.Services;

public interface ILichLamViecService
{
    Task<LichLamViecTuanAdminDto> LayLichTuanAdminAsync(
        DateOnly ngayTrongTuan,
        int? doctorId = null,
        CancellationToken cancellationToken = default);

    Task<Result<LichLamViecTuanBacSiDto>> LayLichTuanCuaBacSiAsync(
        int userId,
        DateOnly ngayTrongTuan,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BacSiLuaChonDto>> LayDanhSachBacSiLuaChonAsync(
        bool chiHoatDong = false,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CaLamViecLuaChonDto>> LayDanhSachCaLamViecLuaChonAsync(
        CancellationToken cancellationToken = default);

    Task<Result<int>> TaoLichLamViecAsync(
        TaoLichLamViecDto dto,
        CancellationToken cancellationToken = default);

    Task<Result<KetQuaTaoLichHangLoatDto>> TaoLichTuanHangLoatAsync(
        TaoLichTuanHangLoatDto dto,
        CancellationToken cancellationToken = default);

    Task<Result<VoHieuHoaLichLamViecDto>> LayThongTinVoHieuHoaAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Result<int>> VoHieuHoaAsync(
        int id,
        bool xacNhanKhiCoLichHen,
        CancellationToken cancellationToken = default);
}
