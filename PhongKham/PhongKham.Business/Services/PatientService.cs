using Microsoft.EntityFrameworkCore;
using PhongKham.Business.DTOs.Patients;
using PhongKham.Business.DTOs.PhieuKham;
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

    public async Task<Result<HoSoSucKhoeBenhNhanDto>> LayHoSoSucKhoeBenhNhanAsync(
        int userId,
        string? tuKhoa = null,
        DateOnly? tuNgay = null,
        DateOnly? denNgay = null,
        int page = 1,
        int pageSize = PagedList<PhieuKhamBenhNhanItemDto>.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
        {
            return Result<HoSoSucKhoeBenhNhanDto>.Fail("Không tìm thấy hồ sơ bệnh nhân.");
        }

        var patient = await _unitOfWork.Repository<Patient>().Query()
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .Select(p => new
            {
                p.Id,
                p.PatientCode,
                p.FullName,
                p.DateOfBirth,
                p.Gender,
                p.Phone,
                p.Email,
                p.Address,
                p.IdentityNumber,
                HoSo = p.HoSoBenhAn == null
                    ? null
                    : new
                    {
                        p.HoSoBenhAn.Id,
                        p.HoSoBenhAn.MaHoSo,
                        p.HoSoBenhAn.NhomMau,
                        p.HoSoBenhAn.DiUng,
                        p.HoSoBenhAn.TienSuBenh,
                        p.HoSoBenhAn.BenhManTinh,
                        p.HoSoBenhAn.TienSuGiaDinh,
                        p.HoSoBenhAn.NguoiLienHe,
                        p.HoSoBenhAn.SdtNguoiLienHe,
                        p.HoSoBenhAn.NgayTao,
                        p.HoSoBenhAn.NgayCapNhat
                    }
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (patient is null)
        {
            return Result<HoSoSucKhoeBenhNhanDto>.Fail("Không tìm thấy hồ sơ bệnh nhân.");
        }

        var normalizedPageSize = pageSize < 1 ? PagedList<PhieuKhamBenhNhanItemDto>.DefaultPageSize : pageSize;
        var normalizedPage = page < 1 ? 1 : page;

        var dto = new HoSoSucKhoeBenhNhanDto
        {
            PatientId = patient.Id,
            PatientCode = patient.PatientCode,
            FullName = patient.FullName,
            DateOfBirth = patient.DateOfBirth,
            Gender = patient.Gender,
            Phone = patient.Phone,
            Email = patient.Email,
            Address = patient.Address,
            IdentityNumber = patient.IdentityNumber
        };

        if (patient.HoSo is null)
        {
            dto.LichSuKham = PagedList<PhieuKhamBenhNhanItemDto>.Empty(normalizedPageSize);
            return Result<HoSoSucKhoeBenhNhanDto>.Ok(dto);
        }

        dto.HoSoBenhAnId = patient.HoSo.Id;
        dto.MaHoSo = patient.HoSo.MaHoSo;
        dto.NhomMau = patient.HoSo.NhomMau;
        dto.DiUng = patient.HoSo.DiUng;
        dto.TienSuBenh = patient.HoSo.TienSuBenh;
        dto.BenhManTinh = patient.HoSo.BenhManTinh;
        dto.TienSuGiaDinh = patient.HoSo.TienSuGiaDinh;
        dto.NguoiLienHe = patient.HoSo.NguoiLienHe;
        dto.SdtNguoiLienHe = patient.HoSo.SdtNguoiLienHe;
        dto.NgayTaoHoSo = patient.HoSo.NgayTao;
        dto.NgayCapNhatHoSo = patient.HoSo.NgayCapNhat;

        var baseQuery = _unitOfWork.PhieuKhams.Query()
            .AsNoTracking()
            .Where(pk => pk.HoSoBenhAnId == patient.HoSo.Id);

        dto.TongLuotKham = await baseQuery.CountAsync(cancellationToken);

        var filteredQuery = baseQuery;
        if (tuNgay.HasValue)
        {
            var tuNgayDt = tuNgay.Value.ToDateTime(TimeOnly.MinValue);
            filteredQuery = filteredQuery.Where(pk => pk.NgayKham >= tuNgayDt);
        }

        if (denNgay.HasValue)
        {
            var denNgayExclusive = denNgay.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
            filteredQuery = filteredQuery.Where(pk => pk.NgayKham < denNgayExclusive);
        }

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var keyword = tuKhoa.Trim();
            filteredQuery = filteredQuery.Where(pk =>
                pk.MaPhieuKham.Contains(keyword) ||
                pk.Doctor.FullName.Contains(keyword) ||
                pk.Doctor.Specialty.Name.Contains(keyword) ||
                (pk.ChanDoan != null && pk.ChanDoan.Contains(keyword)) ||
                (pk.TrieuChung != null && pk.TrieuChung.Contains(keyword)));
        }

        var totalCount = await filteredQuery.CountAsync(cancellationToken);
        if (totalCount == 0)
        {
            dto.LichSuKham = PagedList<PhieuKhamBenhNhanItemDto>.Empty(normalizedPageSize);
            return Result<HoSoSucKhoeBenhNhanDto>.Ok(dto);
        }

        var totalPages = (int)Math.Ceiling(totalCount / (double)normalizedPageSize);
        if (normalizedPage > totalPages)
        {
            normalizedPage = totalPages;
        }

        var items = await filteredQuery
            .OrderByDescending(pk => pk.NgayKham)
            .ThenByDescending(pk => pk.Id)
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .Select(pk => new PhieuKhamBenhNhanItemDto
            {
                Id = pk.Id,
                MaPhieuKham = pk.MaPhieuKham,
                NgayKham = pk.NgayKham,
                DoctorId = pk.DoctorId,
                DoctorName = pk.Doctor.FullName,
                DoctorDegree = pk.Doctor.Degree,
                SpecialtyName = pk.Doctor.Specialty.Name,
                TrieuChung = pk.TrieuChung,
                ChanDoan = pk.ChanDoan,
                NgayTaiKham = pk.NgayTaiKham,
                TrangThai = pk.TrangThai,
                LichHenId = pk.LichHenId,
                MaLichHen = pk.LichHen != null ? pk.LichHen.MaLichHen : null,
                SoLoaiThuoc = pk.DonThuocs.SelectMany(dt => dt.ChiTietDonThuocs).Count(),
                SoDichVu = pk.ChiDinhDichVus.Count,
                SoDichVuDaCoKetQua = pk.ChiDinhDichVus.Count(cd => cd.TrangThai == Common.Enums.TrangThaiChiDinh.DaCoKetQua),
                HoaDonId = pk.HoaDon != null ? pk.HoaDon.Id : null,
                MaHoaDon = pk.HoaDon != null ? pk.HoaDon.MaHoaDon : null,
                TrangThaiHoaDon = pk.HoaDon != null ? pk.HoaDon.TrangThai : null
            })
            .ToListAsync(cancellationToken);

        dto.LichSuKham = new PagedList<PhieuKhamBenhNhanItemDto>(
            items,
            totalCount,
            normalizedPage,
            normalizedPageSize);

        return Result<HoSoSucKhoeBenhNhanDto>.Ok(dto);
    }

    public async Task<Result<PhieuKhamBenhNhanChiTietDto>> LayChiTietPhieuKhamBenhNhanAsync(
        int phieuKhamId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (phieuKhamId <= 0 || userId <= 0)
        {
            return Result<PhieuKhamBenhNhanChiTietDto>.Fail("Không tìm thấy phiếu khám hoặc bạn không có quyền truy cập.");
        }

        var patientId = await _unitOfWork.Repository<Patient>().Query()
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .Select(p => (int?)p.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (!patientId.HasValue)
        {
            return Result<PhieuKhamBenhNhanChiTietDto>.Fail("Không tìm thấy hồ sơ bệnh nhân.");
        }

        var phieuKham = await _unitOfWork.PhieuKhams.Query()
            .AsNoTracking()
            .Include(pk => pk.HoSoBenhAn)
                .ThenInclude(hs => hs.Patient)
            .Include(pk => pk.Doctor)
                .ThenInclude(d => d.Specialty)
            .Include(pk => pk.LichHen)
            .Include(pk => pk.DonThuocs)
                .ThenInclude(dt => dt.ChiTietDonThuocs)
                    .ThenInclude(ct => ct.Medicine)
            .Include(pk => pk.ChiDinhDichVus)
                .ThenInclude(cd => cd.DichVu)
            .Include(pk => pk.HoaDon)
            .FirstOrDefaultAsync(
                pk => pk.Id == phieuKhamId && pk.HoSoBenhAn.PatientId == patientId.Value,
                cancellationToken);

        if (phieuKham is null)
        {
            return Result<PhieuKhamBenhNhanChiTietDto>.Fail("Không tìm thấy phiếu khám hoặc bạn không có quyền truy cập.");
        }

        var donThuocEntity = phieuKham.DonThuocs.OrderBy(dt => dt.Id).FirstOrDefault();
        DonThuocDto? donThuocDto = null;
        if (donThuocEntity is not null)
        {
            var chiTietThuoc = donThuocEntity.ChiTietDonThuocs
                .OrderBy(ct => ct.Id)
                .Select(ct => new ChiTietDonThuocItemDto
                {
                    Id = ct.Id,
                    MedicineId = ct.MedicineId,
                    MedicineName = ct.Medicine.Name,
                    ActiveIngredient = ct.Medicine.ActiveIngredient,
                    Unit = ct.Medicine.Unit,
                    StockQuantity = ct.Medicine.StockQuantity,
                    SoLuong = ct.SoLuong,
                    LieuDung = ct.LieuDung,
                    CachDung = ct.CachDung,
                    SoNgayDung = ct.SoNgayDung,
                    DonGia = ct.DonGia,
                    ThanhTien = ct.SoLuong * ct.DonGia,
                    GhiChu = ct.GhiChu
                })
                .ToList();

            donThuocDto = new DonThuocDto
            {
                Id = donThuocEntity.Id,
                PhieuKhamId = donThuocEntity.PhieuKhamId,
                NgayKeDon = donThuocEntity.NgayKeDon,
                GhiChu = donThuocEntity.GhiChu,
                ChiTiet = chiTietThuoc,
                TongTienThuoc = chiTietThuoc.Sum(x => x.ThanhTien)
            };
        }

        var chiDinhList = phieuKham.ChiDinhDichVus
            .OrderBy(cd => cd.Id)
            .Select(cd => new ChiDinhDichVuItemDto
            {
                Id = cd.Id,
                DichVuId = cd.DichVuId,
                MaDichVu = cd.DichVu.MaDichVu,
                TenDichVu = cd.DichVu.TenDichVu,
                LoaiDichVu = cd.DichVu.LoaiDichVu,
                SoLuong = cd.SoLuong,
                DonGia = cd.DonGia,
                ThanhTien = cd.SoLuong * cd.DonGia,
                TrangThai = cd.TrangThai,
                KetQua = cd.KetQua,
                FileKetQua = cd.FileKetQua,
                NgayChiDinh = cd.NgayChiDinh,
                NgayCoKetQua = cd.NgayCoKetQua,
                GhiChu = cd.GhiChu
            })
            .ToList();

        HoaDonTomTatPhieuKhamDto? hoaDonDto = null;
        if (phieuKham.HoaDon is not null)
        {
            hoaDonDto = new HoaDonTomTatPhieuKhamDto
            {
                Id = phieuKham.HoaDon.Id,
                MaHoaDon = phieuKham.HoaDon.MaHoaDon,
                TongTien = phieuKham.HoaDon.TongTien,
                GiamGia = phieuKham.HoaDon.GiamGia,
                ThanhTien = phieuKham.HoaDon.ThanhTien ?? (phieuKham.HoaDon.TongTien - phieuKham.HoaDon.GiamGia),
                TrangThai = phieuKham.HoaDon.TrangThai,
                NgayLap = phieuKham.HoaDon.NgayLap
            };
        }

        return Result<PhieuKhamBenhNhanChiTietDto>.Ok(new PhieuKhamBenhNhanChiTietDto
        {
            Id = phieuKham.Id,
            MaPhieuKham = phieuKham.MaPhieuKham,
            HoSoBenhAnId = phieuKham.HoSoBenhAnId,
            MaHoSo = phieuKham.HoSoBenhAn.MaHoSo,
            PatientCode = phieuKham.HoSoBenhAn.Patient.PatientCode,
            PatientName = phieuKham.HoSoBenhAn.Patient.FullName,
            PatientDateOfBirth = phieuKham.HoSoBenhAn.Patient.DateOfBirth,
            PatientGender = phieuKham.HoSoBenhAn.Patient.Gender,
            PatientPhone = phieuKham.HoSoBenhAn.Patient.Phone,
            LichHenId = phieuKham.LichHenId,
            MaLichHen = phieuKham.LichHen?.MaLichHen,
            NgayHen = phieuKham.LichHen?.NgayHen,
            GioBatDau = phieuKham.LichHen?.GioBatDau,
            GioKetThuc = phieuKham.LichHen?.GioKetThuc,
            DoctorId = phieuKham.DoctorId,
            DoctorName = phieuKham.Doctor.FullName,
            DoctorDegree = phieuKham.Doctor.Degree,
            SpecialtyName = phieuKham.Doctor.Specialty.Name,
            NgayKham = phieuKham.NgayKham,
            TrieuChung = phieuKham.TrieuChung,
            NhietDo = phieuKham.NhietDo,
            Mach = phieuKham.Mach,
            HuyetApTamThu = phieuKham.HuyetApTamThu,
            HuyetApTamTruong = phieuKham.HuyetApTamTruong,
            CanNang = phieuKham.CanNang,
            ChieuCao = phieuKham.ChieuCao,
            ChanDoan = phieuKham.ChanDoan,
            KetLuan = phieuKham.KetLuan,
            LoiDanBacSi = phieuKham.LoiDanBacSi,
            NgayTaiKham = phieuKham.NgayTaiKham,
            TrangThai = phieuKham.TrangThai,
            DonThuoc = donThuocDto,
            ChiDinhDichVus = chiDinhList,
            HoaDon = hoaDonDto
        });
    }
}
