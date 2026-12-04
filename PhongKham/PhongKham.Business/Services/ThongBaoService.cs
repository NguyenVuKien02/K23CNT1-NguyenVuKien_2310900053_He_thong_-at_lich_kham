using Microsoft.EntityFrameworkCore;
using PhongKham.Business.DTOs.ThongBao;
using PhongKham.Common.Enums;
using PhongKham.Common.Results;
using PhongKham.Data.Entities;
using PhongKham.Data.Repositories;

namespace PhongKham.Business.Services;

public class ThongBaoService : IThongBaoService
{
    private readonly IUnitOfWork _unitOfWork;

    public ThongBaoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> TaoThongBaoAsync(
        int userId,
        string tieuDe,
        string? noiDung,
        LoaiThongBao loai,
        int? lichHenId = null,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
        {
            return Result.Fail("Không xác định được người nhận thông báo.");
        }

        var normalizedTitle = tieuDe?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(normalizedTitle))
        {
            return Result.Fail("Tiêu đề thông báo không được để trống.");
        }

        var thongBao = new ThongBao
        {
            UserId = userId,
            LichHenId = lichHenId,
            TieuDe = CatChuoi(normalizedTitle, 200),
            NoiDung = string.IsNullOrWhiteSpace(noiDung) ? null : CatChuoi(noiDung.Trim(), 1000),
            LoaiThongBao = loai,
            DaDoc = false,
            DaGuiEmail = false,
            NgayTao = DateTime.Now
        };

        await _unitOfWork.Repository<ThongBao>().AddAsync(thongBao, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }

    public async Task<IReadOnlyList<ThongBaoDto>> LayThongBaoAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
        {
            return Array.Empty<ThongBaoDto>();
        }

        return await _unitOfWork.Repository<ThongBao>().Query()
            .AsNoTracking()
            .Where(tb => tb.UserId == userId)
            .OrderByDescending(tb => tb.NgayTao)
            .ThenByDescending(tb => tb.Id)
            .Select(tb => new ThongBaoDto
            {
                Id = tb.Id,
                UserId = tb.UserId,
                LichHenId = tb.LichHenId,
                TieuDe = tb.TieuDe,
                NoiDung = tb.NoiDung,
                LoaiThongBao = tb.LoaiThongBao,
                DaDoc = tb.DaDoc,
                NgayTao = tb.NgayTao
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<int> DemChuaDocAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
        {
            return 0;
        }

        return await _unitOfWork.Repository<ThongBao>().Query()
            .AsNoTracking()
            .CountAsync(tb => tb.UserId == userId && !tb.DaDoc, cancellationToken);
    }

    public async Task<Result> DanhDauDaDocAsync(
        int thongBaoId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (thongBaoId <= 0 || userId <= 0)
        {
            return Result.Fail("Không tìm thấy thông báo.");
        }

        var repo = _unitOfWork.Repository<ThongBao>();
        var entity = await repo.Query()
            .FirstOrDefaultAsync(tb => tb.Id == thongBaoId, cancellationToken);

        if (entity is null || entity.UserId != userId)
        {
            return Result.Fail("Không tìm thấy thông báo hoặc bạn không có quyền thao tác.");
        }

        if (!entity.DaDoc)
        {
            entity.DaDoc = true;
            repo.Update(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result.Ok();
    }

    private static string CatChuoi(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];
}
