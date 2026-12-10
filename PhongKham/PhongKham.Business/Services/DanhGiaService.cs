using Microsoft.EntityFrameworkCore;
using PhongKham.Business.DTOs.DanhGia;
using PhongKham.Business.Helpers;
using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;
using PhongKham.Common.Results;
using PhongKham.Data.Entities;
using PhongKham.Data.Repositories;

namespace PhongKham.Business.Services;

public class DanhGiaService : IDanhGiaService
{
    private readonly IUnitOfWork _unitOfWork;

    public DanhGiaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ThongTinTaoDanhGiaDto>> LayThongTinTaoDanhGiaAsync(
        int lichHenId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (lichHenId <= 0 || userId <= 0)
        {
            return Result<ThongTinTaoDanhGiaDto>.Fail("Không tìm thấy lịch hẹn hoặc bạn không có quyền đánh giá.");
        }

        var patientId = await LayPatientIdTheoUserIdAsync(userId, cancellationToken);
        if (!patientId.HasValue)
        {
            return Result<ThongTinTaoDanhGiaDto>.Fail("Không tìm thấy hồ sơ bệnh nhân.");
        }

        var lichHen = await _unitOfWork.LichHens.Query()
            .AsNoTracking()
            .Where(lh => lh.Id == lichHenId && lh.PatientId == patientId.Value)
            .Select(lh => new
            {
                lh.Id,
                lh.MaLichHen,
                lh.DoctorId,
                DoctorName = lh.Doctor.FullName,
                DoctorDegree = lh.Doctor.Degree,
                DoctorAvatarUrl = lh.Doctor.AvatarUrl,
                SpecialtyName = lh.Doctor.Specialty.Name,
                lh.NgayHen,
                lh.GioBatDau,
                lh.GioKetThuc,
                lh.TrangThai,
                DaDanhGia = lh.DanhGium != null
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (lichHen is null)
        {
            return Result<ThongTinTaoDanhGiaDto>.Fail("Không tìm thấy lịch hẹn hoặc bạn không có quyền đánh giá lịch hẹn này.");
        }

        if (lichHen.TrangThai != TrangThaiLichHen.HoanThanh)
        {
            return Result<ThongTinTaoDanhGiaDto>.Fail("Chỉ có thể đánh giá bác sĩ sau khi lịch hẹn đã hoàn thành.");
        }

        if (lichHen.DaDanhGia)
        {
            return Result<ThongTinTaoDanhGiaDto>.Fail("Bạn đã đánh giá bác sĩ cho lịch hẹn này rồi.");
        }

        return Result<ThongTinTaoDanhGiaDto>.Ok(new ThongTinTaoDanhGiaDto
        {
            LichHenId = lichHen.Id,
            MaLichHen = lichHen.MaLichHen,
            DoctorId = lichHen.DoctorId,
            DoctorName = lichHen.DoctorName,
            DoctorDegree = lichHen.DoctorDegree,
            DoctorAvatarUrl = lichHen.DoctorAvatarUrl,
            SpecialtyName = lichHen.SpecialtyName,
            NgayHen = lichHen.NgayHen,
            GioBatDau = lichHen.GioBatDau,
            GioKetThuc = lichHen.GioKetThuc
        });
    }

    public async Task<Result<int>> TaoDanhGiaAsync(
        TaoDanhGiaDto dto,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (dto is null || dto.LichHenId <= 0 || userId <= 0)
        {
            return Result<int>.Fail("Thông tin đánh giá không hợp lệ.");
        }

        if (dto.SoSao is < 1 or > 5)
        {
            return Result<int>.Fail("Vui lòng chọn mức đánh giá từ 1 đến 5 sao.");
        }

        var nhanXet = BusinessValidationHelper.TrimOrNull(dto.NhanXet);
        if (nhanXet is not null && nhanXet.Length > 1000)
        {
            return Result<int>.Fail("Nhận xét không được vượt quá 1000 ký tự.");
        }

        var patientId = await LayPatientIdTheoUserIdAsync(userId, cancellationToken);
        if (!patientId.HasValue)
        {
            return Result<int>.Fail("Không tìm thấy hồ sơ bệnh nhân.");
        }

        var lichHen = await _unitOfWork.LichHens.Query()
            .Where(lh => lh.Id == dto.LichHenId && lh.PatientId == patientId.Value)
            .Select(lh => new
            {
                lh.Id,
                lh.PatientId,
                lh.DoctorId,
                lh.TrangThai,
                DaDanhGia = lh.DanhGium != null
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (lichHen is null)
        {
            return Result<int>.Fail("Không tìm thấy lịch hẹn hoặc bạn không có quyền đánh giá lịch hẹn này.");
        }

        if (lichHen.TrangThai != TrangThaiLichHen.HoanThanh)
        {
            return Result<int>.Fail("Chỉ có thể đánh giá bác sĩ sau khi lịch hẹn đã hoàn thành.");
        }

        if (lichHen.DaDanhGia)
        {
            return Result<int>.Fail("Bạn đã đánh giá bác sĩ cho lịch hẹn này rồi.");
        }

        var danhGia = new DanhGium
        {
            LichHenId = lichHen.Id,
            PatientId = lichHen.PatientId,
            DoctorId = lichHen.DoctorId,
            SoSao = (byte)dto.SoSao,
            NhanXet = nhanXet,
            NgayDanhGia = DateTime.Now,
            HienThi = true
        };

        try
        {
            await _unitOfWork.Repository<DanhGium>().AddAsync(danhGia, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<int>.Ok(danhGia.Id);
        }
        catch (DbUpdateException ex) when (BusinessValidationHelper.IsUniqueConstraintViolation(ex))
        {
            return Result<int>.Fail("Bạn đã đánh giá bác sĩ cho lịch hẹn này rồi.");
        }
    }

    public async Task<DanhSachDanhGiaAdminDto> TimKiemDanhGiaAdminAsync(
        DanhGiaAdminFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        filter ??= new DanhGiaAdminFilterDto();
        var normalizedPageSize = filter.PageSize < 1 ? PagedList<DanhGiaAdminDto>.DefaultPageSize : filter.PageSize;
        var normalizedPage = filter.Page < 1 ? 1 : filter.Page;

        var baseQuery = _unitOfWork.Repository<DanhGium>().Query().AsNoTracking();

        var totalAll = await baseQuery.CountAsync(cancellationToken);
        var totalVisible = await baseQuery.CountAsync(dg => dg.HienThi, cancellationToken);
        var totalHidden = totalAll - totalVisible;

        var query = baseQuery;

        if (filter.DoctorId.HasValue && filter.DoctorId.Value > 0)
        {
            var doctorId = filter.DoctorId.Value;
            query = query.Where(dg => dg.DoctorId == doctorId);
        }

        if (filter.SoSao is >= 1 and <= 5)
        {
            var soSao = (byte)filter.SoSao.Value;
            query = query.Where(dg => dg.SoSao == soSao);
        }

        if (filter.HienThi.HasValue)
        {
            var hienThi = filter.HienThi.Value;
            query = query.Where(dg => dg.HienThi == hienThi);
        }

        if (!string.IsNullOrWhiteSpace(filter.TuKhoa))
        {
            var keyword = filter.TuKhoa.Trim();
            query = query.Where(dg =>
                dg.LichHen.MaLichHen.Contains(keyword) ||
                dg.Doctor.FullName.Contains(keyword) ||
                dg.Doctor.Specialty.Name.Contains(keyword) ||
                dg.Patient.FullName.Contains(keyword) ||
                dg.Patient.PatientCode.Contains(keyword) ||
                (dg.NhanXet != null && dg.NhanXet.Contains(keyword)));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0)
        {
            return new DanhSachDanhGiaAdminDto
            {
                DanhSach = PagedList<DanhGiaAdminDto>.Empty(normalizedPageSize),
                TongTatCa = totalAll,
                TongHienThi = totalVisible,
                TongAn = totalHidden
            };
        }

        var totalPages = (int)Math.Ceiling(totalCount / (double)normalizedPageSize);
        if (normalizedPage > totalPages)
        {
            normalizedPage = totalPages;
        }

        var items = await query
            .OrderByDescending(dg => dg.NgayDanhGia)
            .ThenByDescending(dg => dg.Id)
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .Select(dg => new DanhGiaAdminDto
            {
                Id = dg.Id,
                LichHenId = dg.LichHenId,
                MaLichHen = dg.LichHen.MaLichHen,
                NgayHen = dg.LichHen.NgayHen,
                PatientId = dg.PatientId,
                PatientCode = dg.Patient.PatientCode,
                PatientName = dg.Patient.FullName,
                DoctorId = dg.DoctorId,
                DoctorName = dg.Doctor.FullName,
                DoctorDegree = dg.Doctor.Degree,
                SpecialtyName = dg.Doctor.Specialty.Name,
                SoSao = dg.SoSao,
                NhanXet = dg.NhanXet,
                NgayDanhGia = dg.NgayDanhGia,
                HienThi = dg.HienThi
            })
            .ToListAsync(cancellationToken);

        return new DanhSachDanhGiaAdminDto
        {
            DanhSach = new PagedList<DanhGiaAdminDto>(items, totalCount, normalizedPage, normalizedPageSize),
            TongTatCa = totalAll,
            TongHienThi = totalVisible,
            TongAn = totalHidden
        };
    }

    public async Task<Result> DoiTrangThaiHienThiAsync(
        int danhGiaId,
        bool hienThi,
        CancellationToken cancellationToken = default)
    {
        if (danhGiaId <= 0)
        {
            return Result.Fail("Không tìm thấy đánh giá.");
        }

        var repo = _unitOfWork.Repository<DanhGium>();
        var entity = await repo.Query()
            .FirstOrDefaultAsync(dg => dg.Id == danhGiaId, cancellationToken);

        if (entity is null)
        {
            return Result.Fail("Không tìm thấy đánh giá.");
        }

        entity.HienThi = hienThi;
        repo.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }

    private async Task<int?> LayPatientIdTheoUserIdAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        return await _unitOfWork.Repository<Patient>().Query()
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .Select(p => (int?)p.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
