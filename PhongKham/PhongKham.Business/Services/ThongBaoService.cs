using Microsoft.EntityFrameworkCore;
using PhongKham.Business.DTOs.ThongBao;
using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;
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

    public async Task<DanhSachThongBaoDto> LayThongBaoPhanTrangAsync(
        int userId,
        bool chiChuaDoc = false,
        int page = 1,
        int pageSize = PagedList<ThongBaoDto>.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var normalizedPageSize = pageSize < 1 ? PagedList<ThongBaoDto>.DefaultPageSize : pageSize;
        var normalizedPage = page < 1 ? 1 : page;

        if (userId <= 0)
        {
            return new DanhSachThongBaoDto
            {
                DanhSach = PagedList<ThongBaoDto>.Empty(normalizedPageSize)
            };
        }

        var baseQuery = _unitOfWork.Repository<ThongBao>().Query()
            .AsNoTracking()
            .Where(tb => tb.UserId == userId);

        var tongTatCa = await baseQuery.CountAsync(cancellationToken);
        var soChuaDoc = await baseQuery.CountAsync(tb => !tb.DaDoc, cancellationToken);

        var query = chiChuaDoc
            ? baseQuery.Where(tb => !tb.DaDoc)
            : baseQuery;

        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0)
        {
            return new DanhSachThongBaoDto
            {
                DanhSach = PagedList<ThongBaoDto>.Empty(normalizedPageSize),
                SoChuaDoc = soChuaDoc,
                TongTatCa = tongTatCa
            };
        }

        var totalPages = (int)Math.Ceiling(totalCount / (double)normalizedPageSize);
        if (normalizedPage > totalPages)
        {
            normalizedPage = totalPages;
        }

        var items = await query
            .OrderBy(tb => tb.DaDoc)
            .ThenByDescending(tb => tb.NgayTao)
            .ThenByDescending(tb => tb.Id)
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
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

        return new DanhSachThongBaoDto
        {
            DanhSach = new PagedList<ThongBaoDto>(items, totalCount, normalizedPage, normalizedPageSize),
            SoChuaDoc = soChuaDoc,
            TongTatCa = tongTatCa
        };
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

    public async Task<Result<int>> DanhDauTatCaDaDocAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
        {
            return Result<int>.Fail("Không xác định được tài khoản người dùng.");
        }

        var repo = _unitOfWork.Repository<ThongBao>();
        var unreadList = await repo.Query()
            .Where(tb => tb.UserId == userId && !tb.DaDoc)
            .ToListAsync(cancellationToken);

        if (unreadList.Count == 0)
        {
            return Result<int>.Ok(0);
        }

        foreach (var item in unreadList)
        {
            item.DaDoc = true;
            repo.Update(item);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<int>.Ok(unreadList.Count);
    }

    private static string CatChuoi(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];
}
