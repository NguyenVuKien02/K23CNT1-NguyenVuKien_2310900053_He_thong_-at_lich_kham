using Microsoft.EntityFrameworkCore;
using PhongKham.Business.DTOs.Patients;
using PhongKham.Business.Helpers;
using PhongKham.Common.Helpers;
using PhongKham.Common.Results;
using PhongKham.Data.Entities;
using PhongKham.Data.Repositories;

namespace PhongKham.Business.Services;

public class PatientService : IPatientService
{
    private readonly IUnitOfWork _unitOfWork;

    public PatientService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedList<BenhNhanLeTanDto>> TimKiemBenhNhanAsync(
        BenhNhanFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        filter ??= new BenhNhanFilterDto();
        var normalizedPageSize = filter.PageSize < 1 ? PagedList<BenhNhanLeTanDto>.DefaultPageSize : filter.PageSize;
        var normalizedPage = filter.Page < 1 ? 1 : filter.Page;

        var query = ApDungBoLocTuKhoa(
            _unitOfWork.Repository<Patient>().Query().AsNoTracking(),
            filter.TuKhoa);

        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0)
        {
            return PagedList<BenhNhanLeTanDto>.Empty(normalizedPageSize);
        }

        var totalPages = (int)Math.Ceiling(totalCount / (double)normalizedPageSize);
        if (normalizedPage > totalPages)
        {
            normalizedPage = totalPages;
        }

        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .Select(p => new BenhNhanLeTanDto
            {
                Id = p.Id,
                UserId = p.UserId,
                PatientCode = p.PatientCode,
                MaHoSo = p.HoSoBenhAn != null ? p.HoSoBenhAn.MaHoSo : null,
                FullName = p.FullName,
                DateOfBirth = p.DateOfBirth,
                Gender = p.Gender,
                Phone = p.Phone,
                Email = p.Email,
                Address = p.Address,
                IdentityNumber = p.IdentityNumber,
                CreatedAt = p.CreatedAt,
                SoLichHen = p.LichHens.Count
            })
            .ToListAsync(cancellationToken);

        return new PagedList<BenhNhanLeTanDto>(items, totalCount, normalizedPage, normalizedPageSize);
    }

    public async Task<IReadOnlyList<BenhNhanTimNhanhDto>> TimNhanhBenhNhanAsync(
        string? tuKhoa,
        int maxResults = 10,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(tuKhoa))
        {
            return Array.Empty<BenhNhanTimNhanhDto>();
        }

        var limit = maxResults < 1 ? 10 : Math.Min(maxResults, 20);
        var query = ApDungBoLocTuKhoa(
            _unitOfWork.Repository<Patient>().Query().AsNoTracking(),
            tuKhoa);

        return await query
            .OrderBy(p => p.FullName)
            .ThenByDescending(p => p.Id)
            .Take(limit)
            .Select(p => new BenhNhanTimNhanhDto
            {
                Id = p.Id,
                PatientCode = p.PatientCode,
                MaHoSo = p.HoSoBenhAn != null ? p.HoSoBenhAn.MaHoSo : null,
                FullName = p.FullName,
                DateOfBirth = p.DateOfBirth,
                Gender = p.Gender,
                Phone = p.Phone,
                IdentityNumber = p.IdentityNumber,
                Address = p.Address,
                CoTaiKhoan = p.UserId != null
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<Result<BenhNhanChiTietLeTanDto>> LayBenhNhanTheoIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return Result<BenhNhanChiTietLeTanDto>.Fail("Không tìm thấy thông tin bệnh nhân.");
        }

        var item = await _unitOfWork.Repository<Patient>().Query()
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new BenhNhanChiTietLeTanDto
            {
                Id = p.Id,
                UserId = p.UserId,
                PatientCode = p.PatientCode,
                FullName = p.FullName,
                DateOfBirth = p.DateOfBirth,
                Gender = p.Gender,
                Phone = p.Phone,
                Email = p.Email,
                Address = p.Address,
                IdentityNumber = p.IdentityNumber,
                CreatedAt = p.CreatedAt,
                MaHoSo = p.HoSoBenhAn != null ? p.HoSoBenhAn.MaHoSo : null,
                NhomMau = p.HoSoBenhAn != null ? p.HoSoBenhAn.NhomMau : null,
                DiUng = p.HoSoBenhAn != null ? p.HoSoBenhAn.DiUng : null,
                TienSuBenh = p.HoSoBenhAn != null ? p.HoSoBenhAn.TienSuBenh : null,
                BenhManTinh = p.HoSoBenhAn != null ? p.HoSoBenhAn.BenhManTinh : null,
                NguoiLienHe = p.HoSoBenhAn != null ? p.HoSoBenhAn.NguoiLienHe : null,
                SdtNguoiLienHe = p.HoSoBenhAn != null ? p.HoSoBenhAn.SdtNguoiLienHe : null,
                SoLichHen = p.LichHens.Count
            })
            .FirstOrDefaultAsync(cancellationToken);

        return item is null
            ? Result<BenhNhanChiTietLeTanDto>.Fail("Không tìm thấy thông tin bệnh nhân.")
            : Result<BenhNhanChiTietLeTanDto>.Ok(item);
    }

    public async Task<Result<int>> TaoBenhNhanAsync(
        BenhNhanCreateDto dto,
        CancellationToken cancellationToken = default)
    {
        if (dto is null)
        {
            return Result<int>.Fail("Thông tin bệnh nhân không hợp lệ.");
        }

        var fieldValidation = PatientProfileHelper.KiemTraThongTinBenhNhan(
            dto.FullName,
            dto.DateOfBirth,
            dto.Phone,
            dto.Email,
            dto.Address,
            dto.IdentityNumber,
            out var fields);

        if (!fieldValidation.Success)
        {
            return Result<int>.Fail(fieldValidation.Error!);
        }

        var contactValidation = KiemTraNguoiLienHe(
            dto.NguoiLienHe,
            dto.SdtNguoiLienHe,
            out var nguoiLienHe,
            out var sdtNguoiLienHe);

        if (!contactValidation.Success)
        {
            return Result<int>.Fail(contactValidation.Error!);
        }

        if (fields.IdentityNumber is not null)
        {
            var duplicateIdentity = await _unitOfWork.Repository<Patient>().Query()
                .AsNoTracking()
                .AnyAsync(p => p.IdentityNumber == fields.IdentityNumber, cancellationToken);

            if (duplicateIdentity)
            {
                return Result<int>.Fail("Số CCCD/CMND này đã tồn tại trên hệ thống.");
            }
        }

        var now = DateTime.Now;
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var patient = PatientProfileHelper.TaoBenhNhanMoi(fields, dto.Gender, now);
            var hoSo = PatientProfileHelper.TaoHoSoBenhAnMoi(patient, now, nguoiLienHe, sdtNguoiLienHe);

            await _unitOfWork.Repository<Patient>().AddAsync(patient, cancellationToken);
            await _unitOfWork.Repository<HoSoBenhAn>().AddAsync(hoSo, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            patient.PatientCode = $"BN{patient.Id:D6}";
            hoSo.MaHoSo = $"HS{hoSo.Id:D6}";

            _unitOfWork.Repository<Patient>().Update(patient);
            _unitOfWork.Repository<HoSoBenhAn>().Update(hoSo);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _unitOfWork.CommitAsync(cancellationToken);
            return Result<int>.Ok(patient.Id);
        }
        catch (DbUpdateException ex) when (BusinessValidationHelper.IsUniqueConstraintViolation(ex))
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            return Result<int>.Fail("Không thể tạo bệnh nhân do trùng mã dữ liệu. Vui lòng thử lại.");
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result> CapNhatBenhNhanAsync(
        BenhNhanUpdateDto dto,
        CancellationToken cancellationToken = default)
    {
        if (dto is null || dto.Id <= 0)
        {
            return Result.Fail("Không tìm thấy thông tin bệnh nhân.");
        }

        var fieldValidation = PatientProfileHelper.KiemTraThongTinBenhNhan(
            dto.FullName,
            dto.DateOfBirth,
            dto.Phone,
            dto.Email,
            dto.Address,
            dto.IdentityNumber,
            out var fields);

        if (!fieldValidation.Success)
        {
            return fieldValidation;
        }

        var contactValidation = KiemTraNguoiLienHe(
            dto.NguoiLienHe,
            dto.SdtNguoiLienHe,
            out var nguoiLienHe,
            out var sdtNguoiLienHe);

        if (!contactValidation.Success)
        {
            return contactValidation;
        }

        var patientRepo = _unitOfWork.Repository<Patient>();
        var patient = await patientRepo.Query()
            .Include(p => p.HoSoBenhAn)
            .FirstOrDefaultAsync(p => p.Id == dto.Id, cancellationToken);

        if (patient is null)
        {
            return Result.Fail("Không tìm thấy thông tin bệnh nhân.");
        }

        if (fields.IdentityNumber is not null)
        {
            var duplicateIdentity = await patientRepo.Query()
                .AsNoTracking()
                .AnyAsync(p => p.Id != dto.Id && p.IdentityNumber == fields.IdentityNumber, cancellationToken);

            if (duplicateIdentity)
            {
                return Result.Fail("Số CCCD/CMND này đã thuộc về một bệnh nhân khác.");
            }
        }

        var now = DateTime.Now;
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            patient.FullName = fields.FullName;
            patient.DateOfBirth = fields.DateOfBirth;
            patient.Gender = dto.Gender;
            patient.Phone = fields.Phone;
            patient.Email = fields.Email;
            patient.Address = fields.Address;
            patient.IdentityNumber = fields.IdentityNumber;
            patientRepo.Update(patient);

            if (patient.HoSoBenhAn is null)
            {
                var hoSo = PatientProfileHelper.TaoHoSoBenhAnMoi(patient, now, nguoiLienHe, sdtNguoiLienHe);
                await _unitOfWork.Repository<HoSoBenhAn>().AddAsync(hoSo, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                hoSo.MaHoSo = $"HS{hoSo.Id:D6}";
                _unitOfWork.Repository<HoSoBenhAn>().Update(hoSo);
            }
            else
            {
                patient.HoSoBenhAn.NguoiLienHe = nguoiLienHe;
                patient.HoSoBenhAn.SdtNguoiLienHe = sdtNguoiLienHe;
                patient.HoSoBenhAn.NgayCapNhat = now;
                _unitOfWork.Repository<HoSoBenhAn>().Update(patient.HoSoBenhAn);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Result.Ok();
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static IQueryable<Patient> ApDungBoLocTuKhoa(IQueryable<Patient> query, string? tuKhoa)
    {
        if (string.IsNullOrWhiteSpace(tuKhoa))
        {
            return query;
        }

        var keyword = tuKhoa.Trim();
        return query.Where(p =>
            p.FullName.Contains(keyword) ||
            p.PatientCode.Contains(keyword) ||
            (p.Phone != null && p.Phone.Contains(keyword)) ||
            (p.IdentityNumber != null && p.IdentityNumber.Contains(keyword)));
    }

    private static Result KiemTraNguoiLienHe(
        string? nguoiLienHeRaw,
        string? sdtRaw,
        out string? nguoiLienHe,
        out string? sdtNguoiLienHe)
    {
        nguoiLienHe = BusinessValidationHelper.TrimOrNull(nguoiLienHeRaw);
        sdtNguoiLienHe = BusinessValidationHelper.TrimOrNull(sdtRaw);

        if (nguoiLienHe is not null && nguoiLienHe.Length > 100)
        {
            return Result.Fail("Tên người liên hệ khẩn cấp không được vượt quá 100 ký tự.");
        }

        if (sdtNguoiLienHe is not null)
        {
            if (sdtNguoiLienHe.Length > 15)
            {
                return Result.Fail("Số điện thoại người liên hệ không được vượt quá 15 ký tự.");
            }

            if (sdtNguoiLienHe.Length < 8 || !sdtNguoiLienHe.All(c => char.IsDigit(c) || c is '+' or ' ' or '-'))
            {
                return Result.Fail("Số điện thoại người liên hệ không hợp lệ.");
            }
        }

        return Result.Ok();
    }
}
