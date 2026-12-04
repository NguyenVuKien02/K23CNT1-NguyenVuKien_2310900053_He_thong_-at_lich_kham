using Microsoft.EntityFrameworkCore;
using PhongKham.Business.DTOs.PhieuKham;
using PhongKham.Business.Helpers;
using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;
using PhongKham.Common.Results;
using PhongKham.Data.Entities;
using PhongKham.Data.Repositories;

namespace PhongKham.Business.Services;

public class PhieuKhamService : IPhieuKhamService
{
    private const string LoiKhongCoQuyenPhieuKham =
        "Không tìm thấy phiếu khám hoặc bạn không có quyền thao tác trên phiếu khám này.";

    private const string LoiPhieuKhamDaKhoa =
        "Phiếu khám đã hoàn tất và bị khóa, không thể chỉnh sửa.";

    private readonly IUnitOfWork _unitOfWork;
    private readonly IThongBaoService _thongBaoService;

    public PhieuKhamService(IUnitOfWork unitOfWork, IThongBaoService thongBaoService)
    {
        _unitOfWork = unitOfWork;
        _thongBaoService = thongBaoService;
    }

    public async Task<Result<int>> LayDoctorIdTheoUserIdAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
        {
            return Result<int>.Fail("Không xác định được tài khoản bác sĩ.");
        }

        var doctorId = await _unitOfWork.Repository<Doctor>().Query()
            .AsNoTracking()
            .Where(d => d.UserId == userId)
            .Select(d => (int?)d.Id)
            .FirstOrDefaultAsync(cancellationToken);

        return doctorId.HasValue
            ? Result<int>.Ok(doctorId.Value)
            : Result<int>.Fail("Không tìm thấy hồ sơ bác sĩ.");
    }

    public async Task<IReadOnlyList<DanhSachChoItemDto>> LayLichDaCheckInAsync(
        int doctorId,
        DateOnly ngay,
        CancellationToken cancellationToken = default)
    {
        if (doctorId <= 0)
        {
            return Array.Empty<DanhSachChoItemDto>();
        }

        return await LayLichTheoTrangThaiAsync(
            doctorId,
            ngay,
            TrangThaiLichHen.DaCheckIn,
            cancellationToken);
    }

    public async Task<Result<DanhSachChoBacSiDto>> LayDanhSachChoHomNayAsync(
        int doctorId,
        DateOnly ngay,
        CancellationToken cancellationToken = default)
    {
        if (doctorId <= 0)
        {
            return Result<DanhSachChoBacSiDto>.Fail("Không xác định được thông tin bác sĩ.");
        }

        var doctor = await _unitOfWork.Repository<Doctor>().Query()
            .AsNoTracking()
            .Where(d => d.Id == doctorId)
            .Select(d => new
            {
                d.Id,
                d.FullName,
                SpecialtyName = d.Specialty.Name
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (doctor is null)
        {
            return Result<DanhSachChoBacSiDto>.Fail("Không tìm thấy hồ sơ bác sĩ.");
        }

        var danhSachCho = await LayLichDaCheckInAsync(doctorId, ngay, cancellationToken);
        var danhSachDangKham = await LayLichTheoTrangThaiAsync(
            doctorId,
            ngay,
            TrangThaiLichHen.DangKham,
            cancellationToken);

        return Result<DanhSachChoBacSiDto>.Ok(new DanhSachChoBacSiDto
        {
            DoctorId = doctor.Id,
            DoctorName = doctor.FullName,
            SpecialtyName = doctor.SpecialtyName,
            Ngay = ngay,
            DanhSachCho = danhSachCho,
            DanhSachDangKham = danhSachDangKham
        });
    }

    public async Task<Result<PagedList<PhieuKhamListItemDto>>> TimKiemPhieuKhamCuaBacSiAsync(
        int doctorId,
        PhieuKhamFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        if (doctorId <= 0)
        {
            return Result<PagedList<PhieuKhamListItemDto>>.Fail("Không xác định được thông tin bác sĩ.");
        }

        filter ??= new PhieuKhamFilterDto();
        var normalizedPageSize = filter.PageSize < 1 ? PagedList<PhieuKhamListItemDto>.DefaultPageSize : filter.PageSize;
        var normalizedPage = filter.Page < 1 ? 1 : filter.Page;

        var query = _unitOfWork.PhieuKhams.Query()
            .AsNoTracking()
            .Where(pk => pk.DoctorId == doctorId);

        if (filter.TrangThai.HasValue)
        {
            var trangThai = filter.TrangThai.Value;
            query = query.Where(pk => pk.TrangThai == trangThai);
        }

        if (filter.TuNgay.HasValue)
        {
            var tuNgayDt = filter.TuNgay.Value.ToDateTime(TimeOnly.MinValue);
            query = query.Where(pk => pk.NgayKham >= tuNgayDt);
        }

        if (filter.DenNgay.HasValue)
        {
            var denNgayExclusive = filter.DenNgay.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
            query = query.Where(pk => pk.NgayKham < denNgayExclusive);
        }

        if (!string.IsNullOrWhiteSpace(filter.TuKhoa))
        {
            var keyword = filter.TuKhoa.Trim();
            query = query.Where(pk =>
                pk.MaPhieuKham.Contains(keyword) ||
                (pk.LichHen != null && pk.LichHen.MaLichHen.Contains(keyword)) ||
                pk.HoSoBenhAn.Patient.FullName.Contains(keyword) ||
                pk.HoSoBenhAn.Patient.PatientCode.Contains(keyword) ||
                (pk.HoSoBenhAn.Patient.Phone != null && pk.HoSoBenhAn.Patient.Phone.Contains(keyword)) ||
                (pk.ChanDoan != null && pk.ChanDoan.Contains(keyword)));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0)
        {
            return Result<PagedList<PhieuKhamListItemDto>>.Ok(
                PagedList<PhieuKhamListItemDto>.Empty(normalizedPageSize));
        }

        var totalPages = (int)Math.Ceiling(totalCount / (double)normalizedPageSize);
        if (normalizedPage > totalPages)
        {
            normalizedPage = totalPages;
        }

        var items = await query
            .OrderBy(pk => pk.TrangThai)
            .ThenByDescending(pk => pk.NgayKham)
            .ThenByDescending(pk => pk.Id)
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .Select(pk => new PhieuKhamListItemDto
            {
                Id = pk.Id,
                MaPhieuKham = pk.MaPhieuKham,
                NgayKham = pk.NgayKham,
                TrangThai = pk.TrangThai,
                LichHenId = pk.LichHenId,
                MaLichHen = pk.LichHen != null ? pk.LichHen.MaLichHen : null,
                SoThuTu = pk.LichHen != null ? pk.LichHen.SoThuTu : null,
                PatientId = pk.HoSoBenhAn.PatientId,
                PatientCode = pk.HoSoBenhAn.Patient.PatientCode,
                PatientName = pk.HoSoBenhAn.Patient.FullName,
                PatientPhone = pk.HoSoBenhAn.Patient.Phone,
                ChanDoan = pk.ChanDoan,
                CoDonThuoc = pk.DonThuocs.Any(dt => dt.ChiTietDonThuocs.Any()),
                SoDichVu = pk.ChiDinhDichVus.Count,
                MaHoaDon = pk.HoaDon != null ? pk.HoaDon.MaHoaDon : null
            })
            .ToListAsync(cancellationToken);

        return Result<PagedList<PhieuKhamListItemDto>>.Ok(
            new PagedList<PhieuKhamListItemDto>(items, totalCount, normalizedPage, normalizedPageSize));
    }

    public async Task<Result<int>> BatDauKhamAsync(
        int lichHenId,
        int doctorId,
        CancellationToken cancellationToken = default)
    {
        if (lichHenId <= 0 || doctorId <= 0)
        {
            return Result<int>.Fail("Thông tin lịch hẹn không hợp lệ.");
        }

        var lichHen = await _unitOfWork.LichHens.Query()
            .Include(lh => lh.Patient)
                .ThenInclude(p => p.HoSoBenhAn)
            .Include(lh => lh.Doctor)
            .Include(lh => lh.PhieuKham)
            .FirstOrDefaultAsync(lh => lh.Id == lichHenId, cancellationToken);

        if (lichHen is null)
        {
            return Result<int>.Fail("Không tìm thấy lịch hẹn.");
        }

        if (lichHen.DoctorId != doctorId)
        {
            return Result<int>.Fail("Bạn không có quyền khám lịch hẹn của bác sĩ khác.");
        }

        var now = DateTime.Now;

        if (lichHen.PhieuKham is not null)
        {
            if (lichHen.PhieuKham.DoctorId != doctorId)
            {
                return Result<int>.Fail("Bạn không có quyền mở phiếu khám của bác sĩ khác.");
            }

            if (lichHen.TrangThai == TrangThaiLichHen.DaCheckIn)
            {
                var trangThaiCu = lichHen.TrangThai;
                var reopenTransition = lichHen.ChuyenTrangThai(TrangThaiLichHen.DangKham);
                if (!reopenTransition.Success)
                {
                    return Result<int>.Fail(reopenTransition.Error!);
                }

                await _unitOfWork.BeginTransactionAsync(cancellationToken);
                try
                {
                    _unitOfWork.LichHens.Update(lichHen);
                    await _unitOfWork.Repository<LichSuLichHen>().AddAsync(new LichSuLichHen
                    {
                        LichHenId = lichHen.Id,
                        TrangThaiCu = trangThaiCu,
                        TrangThaiMoi = TrangThaiLichHen.DangKham,
                        NguoiThayDoiId = lichHen.Doctor.UserId,
                        GhiChu = $"Mở lại phiếu khám {lichHen.PhieuKham.MaPhieuKham}",
                        ThoiGian = now
                    }, cancellationToken);

                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                    await _unitOfWork.CommitAsync(cancellationToken);
                }
                catch
                {
                    await _unitOfWork.RollbackAsync(cancellationToken);
                    throw;
                }
            }

            return Result<int>.Ok(lichHen.PhieuKham.Id);
        }

        if (lichHen.TrangThai != TrangThaiLichHen.DaCheckIn)
        {
            return Result<int>.Fail(
                $"Chỉ có thể bắt đầu khám cho lịch hẹn ở trạng thái \"{EnumDisplayHelper.TenTrangThaiLichHen(TrangThaiLichHen.DaCheckIn)}\" " +
                $"(trạng thái hiện tại: {EnumDisplayHelper.TenTrangThaiLichHen(lichHen.TrangThai)}).");
        }

        var transition = lichHen.ChuyenTrangThai(TrangThaiLichHen.DangKham);
        if (!transition.Success)
        {
            return Result<int>.Fail(transition.Error!);
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var hoSoBenhAn = lichHen.Patient.HoSoBenhAn;
            if (hoSoBenhAn is null)
            {
                hoSoBenhAn = PatientProfileHelper.TaoHoSoBenhAnMoi(lichHen.Patient, now);
                await _unitOfWork.Repository<HoSoBenhAn>().AddAsync(hoSoBenhAn, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                hoSoBenhAn.MaHoSo = $"HS{hoSoBenhAn.Id:D6}";
                _unitOfWork.Repository<HoSoBenhAn>().Update(hoSoBenhAn);
            }

            _unitOfWork.LichHens.Update(lichHen);

            await _unitOfWork.Repository<LichSuLichHen>().AddAsync(new LichSuLichHen
            {
                LichHenId = lichHen.Id,
                TrangThaiCu = TrangThaiLichHen.DaCheckIn,
                TrangThaiMoi = TrangThaiLichHen.DangKham,
                NguoiThayDoiId = lichHen.Doctor.UserId,
                GhiChu = "Bác sĩ bắt đầu khám bệnh",
                ThoiGian = now
            }, cancellationToken);

            var phieuKham = new PhieuKham
            {
                MaPhieuKham = BusinessValidationHelper.TaoMaTam("PK"),
                HoSoBenhAnId = hoSoBenhAn.Id,
                LichHenId = lichHen.Id,
                DoctorId = doctorId,
                NgayKham = now,
                TrangThai = TrangThaiPhieuKham.DangKham
            };

            await _unitOfWork.PhieuKhams.AddAsync(phieuKham, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            phieuKham.MaPhieuKham = $"PK{phieuKham.Id:D6}";
            _unitOfWork.PhieuKhams.Update(phieuKham);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _unitOfWork.CommitAsync(cancellationToken);
            return Result<int>.Ok(phieuKham.Id);
        }
        catch (DbUpdateException ex) when (BusinessValidationHelper.IsUniqueConstraintViolation(ex))
        {
            await _unitOfWork.RollbackAsync(cancellationToken);

            var existing = await _unitOfWork.PhieuKhams.Query()
                .AsNoTracking()
                .Where(pk => pk.LichHenId == lichHenId && pk.DoctorId == doctorId)
                .Select(pk => (int?)pk.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (existing.HasValue)
            {
                return Result<int>.Ok(existing.Value);
            }

            return Result<int>.Fail("Không thể mở phiếu khám lúc này, vui lòng thử lại.");
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result<PhieuKhamChiTietDto>> LayChiTietAsync(
        int phieuKhamId,
        int doctorId,
        CancellationToken cancellationToken = default)
    {
        if (phieuKhamId <= 0 || doctorId <= 0)
        {
            return Result<PhieuKhamChiTietDto>.Fail(LoiKhongCoQuyenPhieuKham);
        }

        var phieuKham = await _unitOfWork.PhieuKhams.GetWithChiTietAsync(phieuKhamId, cancellationToken);
        if (phieuKham is null || phieuKham.DoctorId != doctorId)
        {
            return Result<PhieuKhamChiTietDto>.Fail(LoiKhongCoQuyenPhieuKham);
        }

        var lichSuEntities = await _unitOfWork.PhieuKhams.GetLichSuKhamAsync(
            phieuKham.HoSoBenhAnId,
            cancellationToken);

        var donThuocEntity = phieuKham.DonThuocs
            .OrderBy(dt => dt.Id)
            .FirstOrDefault();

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

        var hoSo = phieuKham.HoSoBenhAn;
        var patient = hoSo.Patient;

        var lichSuTruoc = lichSuEntities
            .Where(pk => pk.Id != phieuKham.Id)
            .OrderByDescending(pk => pk.NgayKham)
            .ThenByDescending(pk => pk.Id)
            .Select(pk => new LichSuKhamTomTatDto
            {
                PhieuKhamId = pk.Id,
                MaPhieuKham = pk.MaPhieuKham,
                NgayKham = pk.NgayKham,
                DoctorName = pk.Doctor.FullName,
                SpecialtyName = pk.Doctor.Specialty.Name,
                TrangThai = pk.TrangThai,
                TrieuChung = pk.TrieuChung,
                ChanDoan = pk.ChanDoan,
                KetLuan = pk.KetLuan,
                LoiDanBacSi = pk.LoiDanBacSi,
                NgayTaiKham = pk.NgayTaiKham,
                DonThuocTomTat = pk.DonThuocs
                    .SelectMany(dt => dt.ChiTietDonThuocs)
                    .OrderBy(ct => ct.Id)
                    .Select(ct => $"{ct.Medicine.Name} ({ct.SoLuong} {ct.Medicine.Unit})")
                    .ToList(),
                DichVuTomTat = pk.ChiDinhDichVus
                    .OrderBy(cd => cd.Id)
                    .Select(cd => string.IsNullOrWhiteSpace(cd.KetQua)
                        ? cd.DichVu.TenDichVu
                        : $"{cd.DichVu.TenDichVu}: {cd.KetQua}")
                    .ToList()
            })
            .ToList();

        return Result<PhieuKhamChiTietDto>.Ok(new PhieuKhamChiTietDto
        {
            Id = phieuKham.Id,
            MaPhieuKham = phieuKham.MaPhieuKham,
            HoSoBenhAnId = phieuKham.HoSoBenhAnId,
            LichHenId = phieuKham.LichHenId,
            MaLichHen = phieuKham.LichHen?.MaLichHen,
            SoThuTu = phieuKham.LichHen?.SoThuTu,
            LyDoKham = phieuKham.LichHen?.LyDoKham,
            NgayHen = phieuKham.LichHen?.NgayHen,
            GioBatDau = phieuKham.LichHen?.GioBatDau,
            GioKetThuc = phieuKham.LichHen?.GioKetThuc,
            DoctorId = phieuKham.DoctorId,
            DoctorName = phieuKham.Doctor.FullName,
            SpecialtyName = phieuKham.Doctor.Specialty.Name,
            ConsultationFee = phieuKham.Doctor.ConsultationFee,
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
            HoaDon = hoaDonDto,
            HoSoBenhAn = new HoSoBenhAnTomTatDto
            {
                HoSoBenhAnId = hoSo.Id,
                MaHoSo = hoSo.MaHoSo,
                PatientId = patient.Id,
                PatientCode = patient.PatientCode,
                FullName = patient.FullName,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                Phone = patient.Phone,
                IdentityNumber = patient.IdentityNumber,
                Address = patient.Address,
                NhomMau = hoSo.NhomMau,
                DiUng = hoSo.DiUng,
                TienSuBenh = hoSo.TienSuBenh,
                BenhManTinh = hoSo.BenhManTinh,
                TienSuGiaDinh = hoSo.TienSuGiaDinh,
                NguoiLienHe = hoSo.NguoiLienHe,
                SdtNguoiLienHe = hoSo.SdtNguoiLienHe
            },
            LichSuKhamTruoc = lichSuTruoc
        });
    }

    public async Task<Result> CapNhatPhieuKhamAsync(
        int phieuKhamId,
        int doctorId,
        CapNhatPhieuKhamDto dto,
        CancellationToken cancellationToken = default)
    {
        if (dto is null)
        {
            return Result.Fail("Dữ liệu cập nhật phiếu khám không hợp lệ.");
        }

        var checkResult = await LayPhieuKhamDeChinhSuaAsync(phieuKhamId, doctorId, cancellationToken);
        if (!checkResult.Success || checkResult.Data is null)
        {
            return Result.Fail(checkResult.Error!);
        }

        var validation = KiemTraThongTinKham(dto, checkResult.Data.NgayKham);
        if (!validation.Success)
        {
            return validation;
        }

        var phieuKham = checkResult.Data;
        phieuKham.TrieuChung = BusinessValidationHelper.TrimOrNull(dto.TrieuChung);
        phieuKham.NhietDo = dto.NhietDo;
        phieuKham.Mach = dto.Mach;
        phieuKham.HuyetApTamThu = dto.HuyetApTamThu;
        phieuKham.HuyetApTamTruong = dto.HuyetApTamTruong;
        phieuKham.CanNang = dto.CanNang;
        phieuKham.ChieuCao = dto.ChieuCao;
        phieuKham.ChanDoan = BusinessValidationHelper.TrimOrNull(dto.ChanDoan);
        phieuKham.KetLuan = BusinessValidationHelper.TrimOrNull(dto.KetLuan);
        phieuKham.LoiDanBacSi = BusinessValidationHelper.TrimOrNull(dto.LoiDanBacSi);
        phieuKham.NgayTaiKham = dto.NgayTaiKham;

        _unitOfWork.PhieuKhams.Update(phieuKham);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }

    public async Task<Result<int>> ThemThuocDonAsync(
        int phieuKhamId,
        int doctorId,
        ThemThuocDonDto dto,
        CancellationToken cancellationToken = default)
    {
        if (dto is null || dto.MedicineId <= 0)
        {
            return Result<int>.Fail("Vui lòng chọn thuốc hợp lệ.");
        }

        var checkResult = await LayPhieuKhamDeChinhSuaAsync(phieuKhamId, doctorId, cancellationToken);
        if (!checkResult.Success || checkResult.Data is null)
        {
            return Result<int>.Fail(checkResult.Error!);
        }

        var lineValidation = KiemTraDongDonThuoc(dto.SoLuong, dto.LieuDung, dto.CachDung, dto.SoNgayDung, dto.GhiChu);
        if (!lineValidation.Success)
        {
            return Result<int>.Fail(lineValidation.Error!);
        }

        var medicine = await _unitOfWork.Repository<Medicine>().Query()
            .FirstOrDefaultAsync(m => m.Id == dto.MedicineId && m.IsActive, cancellationToken);

        if (medicine is null)
        {
            return Result<int>.Fail("Không tìm thấy thuốc hoặc thuốc đã ngừng sử dụng.");
        }

        var phieuKham = checkResult.Data;
        var donThuoc = phieuKham.DonThuocs.OrderBy(dt => dt.Id).FirstOrDefault();

        if (donThuoc is not null &&
            donThuoc.ChiTietDonThuocs.Any(ct => ct.MedicineId == dto.MedicineId))
        {
            return Result<int>.Fail(
                $"Thuốc \"{medicine.Name}\" đã có trong đơn thuốc. Vui lòng cập nhật hoặc xóa dòng cũ.");
        }

        if (dto.SoLuong > medicine.StockQuantity)
        {
            return Result<int>.Fail(
                $"Thuốc \"{medicine.Name}\" không đủ tồn kho (còn {medicine.StockQuantity} {medicine.Unit}, yêu cầu {dto.SoLuong}).");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            if (donThuoc is null)
            {
                donThuoc = new DonThuoc
                {
                    PhieuKhamId = phieuKham.Id,
                    NgayKeDon = DateTime.Now
                };
                await _unitOfWork.Repository<DonThuoc>().AddAsync(donThuoc, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            var chiTiet = new ChiTietDonThuoc
            {
                DonThuocId = donThuoc.Id,
                MedicineId = medicine.Id,
                SoLuong = dto.SoLuong,
                LieuDung = BusinessValidationHelper.TrimOrNull(dto.LieuDung),
                CachDung = BusinessValidationHelper.TrimOrNull(dto.CachDung),
                SoNgayDung = dto.SoNgayDung,
                DonGia = medicine.Price,
                GhiChu = BusinessValidationHelper.TrimOrNull(dto.GhiChu)
            };

            await _unitOfWork.Repository<ChiTietDonThuoc>().AddAsync(chiTiet, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return Result<int>.Ok(chiTiet.Id);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result> CapNhatDongDonThuocAsync(
        int phieuKhamId,
        int doctorId,
        CapNhatDongDonThuocDto dto,
        CancellationToken cancellationToken = default)
    {
        if (dto is null || dto.ChiTietDonThuocId <= 0)
        {
            return Result.Fail("Không tìm thấy dòng thuốc cần cập nhật.");
        }

        var checkResult = await LayPhieuKhamDeChinhSuaAsync(phieuKhamId, doctorId, cancellationToken);
        if (!checkResult.Success || checkResult.Data is null)
        {
            return Result.Fail(checkResult.Error!);
        }

        var lineValidation = KiemTraDongDonThuoc(dto.SoLuong, dto.LieuDung, dto.CachDung, dto.SoNgayDung, dto.GhiChu);
        if (!lineValidation.Success)
        {
            return lineValidation;
        }

        var chiTiet = checkResult.Data.DonThuocs
            .SelectMany(dt => dt.ChiTietDonThuocs)
            .FirstOrDefault(ct => ct.Id == dto.ChiTietDonThuocId);

        if (chiTiet is null)
        {
            return Result.Fail("Không tìm thấy dòng thuốc trong phiếu khám này.");
        }

        var medicine = chiTiet.Medicine;
        if (dto.SoLuong > medicine.StockQuantity)
        {
            return Result.Fail(
                $"Thuốc \"{medicine.Name}\" không đủ tồn kho (còn {medicine.StockQuantity} {medicine.Unit}, yêu cầu {dto.SoLuong}).");
        }

        chiTiet.SoLuong = dto.SoLuong;
        chiTiet.LieuDung = BusinessValidationHelper.TrimOrNull(dto.LieuDung);
        chiTiet.CachDung = BusinessValidationHelper.TrimOrNull(dto.CachDung);
        chiTiet.SoNgayDung = dto.SoNgayDung;
        chiTiet.GhiChu = BusinessValidationHelper.TrimOrNull(dto.GhiChu);
        chiTiet.DonGia = medicine.Price;

        _unitOfWork.Repository<ChiTietDonThuoc>().Update(chiTiet);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }

    public async Task<Result> XoaDongDonThuocAsync(
        int phieuKhamId,
        int doctorId,
        int chiTietDonThuocId,
        CancellationToken cancellationToken = default)
    {
        if (chiTietDonThuocId <= 0)
        {
            return Result.Fail("Không tìm thấy dòng thuốc cần xóa.");
        }

        var checkResult = await LayPhieuKhamDeChinhSuaAsync(phieuKhamId, doctorId, cancellationToken);
        if (!checkResult.Success || checkResult.Data is null)
        {
            return Result.Fail(checkResult.Error!);
        }

        var chiTiet = checkResult.Data.DonThuocs
            .SelectMany(dt => dt.ChiTietDonThuocs)
            .FirstOrDefault(ct => ct.Id == chiTietDonThuocId);

        if (chiTiet is null)
        {
            return Result.Fail("Không tìm thấy dòng thuốc trong phiếu khám này.");
        }

        _unitOfWork.Repository<ChiTietDonThuoc>().Remove(chiTiet);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }

    public async Task<Result> CapNhatGhiChuDonThuocAsync(
        int phieuKhamId,
        int doctorId,
        string? ghiChu,
        CancellationToken cancellationToken = default)
    {
        var checkResult = await LayPhieuKhamDeChinhSuaAsync(phieuKhamId, doctorId, cancellationToken);
        if (!checkResult.Success || checkResult.Data is null)
        {
            return Result.Fail(checkResult.Error!);
        }

        var normalizedNote = BusinessValidationHelper.TrimOrNull(ghiChu);
        if (normalizedNote is not null && normalizedNote.Length > 500)
        {
            return Result.Fail("Ghi chú đơn thuốc không được vượt quá 500 ký tự.");
        }

        var phieuKham = checkResult.Data;
        var donThuoc = phieuKham.DonThuocs.OrderBy(dt => dt.Id).FirstOrDefault();

        if (donThuoc is null)
        {
            if (normalizedNote is null)
            {
                return Result.Ok();
            }

            donThuoc = new DonThuoc
            {
                PhieuKhamId = phieuKham.Id,
                NgayKeDon = DateTime.Now,
                GhiChu = normalizedNote
            };
            await _unitOfWork.Repository<DonThuoc>().AddAsync(donThuoc, cancellationToken);
        }
        else
        {
            donThuoc.GhiChu = normalizedNote;
            _unitOfWork.Repository<DonThuoc>().Update(donThuoc);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok();
    }

    public async Task<Result<int>> ThemChiDinhDichVuAsync(
        int phieuKhamId,
        int doctorId,
        ThemChiDinhDichVuDto dto,
        CancellationToken cancellationToken = default)
    {
        if (dto is null || dto.DichVuId <= 0)
        {
            return Result<int>.Fail("Vui lòng chọn dịch vụ hợp lệ.");
        }

        var checkResult = await LayPhieuKhamDeChinhSuaAsync(phieuKhamId, doctorId, cancellationToken);
        if (!checkResult.Success || checkResult.Data is null)
        {
            return Result<int>.Fail(checkResult.Error!);
        }

        if (dto.SoLuong < 1 || dto.SoLuong > 100)
        {
            return Result<int>.Fail("Số lượng chỉ định dịch vụ phải từ 1 đến 100.");
        }

        var ghiChu = BusinessValidationHelper.TrimOrNull(dto.GhiChu);
        if (ghiChu is not null && ghiChu.Length > 300)
        {
            return Result<int>.Fail("Ghi chú chỉ định không được vượt quá 300 ký tự.");
        }

        var dichVu = await _unitOfWork.Repository<DichVu>().Query()
            .FirstOrDefaultAsync(dv => dv.Id == dto.DichVuId && dv.ConHieuLuc, cancellationToken);

        if (dichVu is null)
        {
            return Result<int>.Fail("Không tìm thấy dịch vụ hoặc dịch vụ đã ngừng áp dụng.");
        }

        var chiDinh = new ChiDinhDichVu
        {
            PhieuKhamId = checkResult.Data.Id,
            DichVuId = dichVu.Id,
            SoLuong = dto.SoLuong,
            DonGia = dichVu.DonGia,
            TrangThai = TrangThaiChiDinh.ChoThucHien,
            NgayChiDinh = DateTime.Now,
            GhiChu = ghiChu
        };

        await _unitOfWork.Repository<ChiDinhDichVu>().AddAsync(chiDinh, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<int>.Ok(chiDinh.Id);
    }

    public async Task<Result> CapNhatKetQuaDichVuAsync(
        int phieuKhamId,
        int doctorId,
        CapNhatKetQuaDichVuDto dto,
        CancellationToken cancellationToken = default)
    {
        if (dto is null || dto.ChiDinhDichVuId <= 0)
        {
            return Result.Fail("Không tìm thấy chỉ định dịch vụ.");
        }

        var checkResult = await LayPhieuKhamDeChinhSuaAsync(phieuKhamId, doctorId, cancellationToken);
        if (!checkResult.Success || checkResult.Data is null)
        {
            return Result.Fail(checkResult.Error!);
        }

        var ketQua = BusinessValidationHelper.TrimOrNull(dto.KetQua);
        if (string.IsNullOrWhiteSpace(ketQua))
        {
            return Result.Fail("Vui lòng nhập nội dung kết quả dịch vụ.");
        }

        if (ketQua.Length > 2000)
        {
            return Result.Fail("Kết quả dịch vụ không được vượt quá 2000 ký tự.");
        }

        var fileKetQua = BusinessValidationHelper.TrimOrNull(dto.FileKetQua);
        if (fileKetQua is not null)
        {
            if (fileKetQua.Length > 300)
            {
                return Result.Fail("Đường dẫn tệp kết quả không được vượt quá 300 ký tự.");
            }

            if (fileKetQua.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase) ||
                fileKetQua.StartsWith("data:", StringComparison.OrdinalIgnoreCase) ||
                fileKetQua.StartsWith("vbscript:", StringComparison.OrdinalIgnoreCase))
            {
                return Result.Fail("Đường dẫn tệp kết quả không hợp lệ.");
            }
        }

        var phieuKham = checkResult.Data;
        var chiDinh = phieuKham.ChiDinhDichVus.FirstOrDefault(cd => cd.Id == dto.ChiDinhDichVuId);
        if (chiDinh is null)
        {
            return Result.Fail("Không tìm thấy chỉ định dịch vụ trong phiếu khám này.");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            chiDinh.KetQua = ketQua;
            chiDinh.FileKetQua = fileKetQua;
            chiDinh.TrangThai = TrangThaiChiDinh.DaCoKetQua;
            chiDinh.NgayCoKetQua = DateTime.Now;

            _unitOfWork.Repository<ChiDinhDichVu>().Update(chiDinh);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var patientUserId = phieuKham.HoSoBenhAn.Patient.UserId;
            if (patientUserId.HasValue)
            {
                await _thongBaoService.TaoThongBaoAsync(
                    patientUserId.Value,
                    $"Đã có kết quả dịch vụ ({chiDinh.DichVu.TenDichVu})",
                    $"Kết quả dịch vụ \"{chiDinh.DichVu.TenDichVu}\" trong phiếu khám {phieuKham.MaPhieuKham} đã được cập nhật.",
                    LoaiThongBao.HeThong,
                    phieuKham.LichHenId,
                    cancellationToken);
            }

            await _unitOfWork.CommitAsync(cancellationToken);
            return Result.Ok();
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result> XoaChiDinhDichVuAsync(
        int phieuKhamId,
        int doctorId,
        int chiDinhDichVuId,
        CancellationToken cancellationToken = default)
    {
        if (chiDinhDichVuId <= 0)
        {
            return Result.Fail("Không tìm thấy chỉ định dịch vụ cần xóa.");
        }

        var checkResult = await LayPhieuKhamDeChinhSuaAsync(phieuKhamId, doctorId, cancellationToken);
        if (!checkResult.Success || checkResult.Data is null)
        {
            return Result.Fail(checkResult.Error!);
        }

        var chiDinh = checkResult.Data.ChiDinhDichVus.FirstOrDefault(cd => cd.Id == chiDinhDichVuId);
        if (chiDinh is null)
        {
            return Result.Fail("Không tìm thấy chỉ định dịch vụ trong phiếu khám này.");
        }

        _unitOfWork.Repository<ChiDinhDichVu>().Remove(chiDinh);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }

    public async Task<Result> HoanTatPhieuKhamAsync(
        int phieuKhamId,
        int doctorId,
        CancellationToken cancellationToken = default)
    {
        if (phieuKhamId <= 0 || doctorId <= 0)
        {
            return Result.Fail(LoiKhongCoQuyenPhieuKham);
        }

        var phieuKham = await _unitOfWork.PhieuKhams.GetWithChiTietAsync(phieuKhamId, cancellationToken);
        if (phieuKham is null || phieuKham.DoctorId != doctorId)
        {
            return Result.Fail(LoiKhongCoQuyenPhieuKham);
        }

        if (phieuKham.TrangThai != TrangThaiPhieuKham.DangKham)
        {
            return Result.Fail(LoiPhieuKhamDaKhoa);
        }

        if (string.IsNullOrWhiteSpace(phieuKham.ChanDoan))
        {
            return Result.Fail("Vui lòng nhập chẩn đoán và lưu thông tin khám trước khi hoàn tất khám.");
        }

        if (phieuKham.HoaDon is not null)
        {
            return Result.Fail("Phiếu khám này đã được lập hóa đơn.");
        }

        var now = DateTime.Now;
        var prescriptionLines = phieuKham.DonThuocs
            .SelectMany(dt => dt.ChiTietDonThuocs)
            .OrderBy(ct => ct.Id)
            .ToList();

        var serviceLines = phieuKham.ChiDinhDichVus
            .OrderBy(cd => cd.Id)
            .ToList();

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            // Kiểm tra lại tồn kho và trừ tồn kho cho từng loại thuốc trong đơn
            var groupedMedicineUsage = prescriptionLines
                .GroupBy(ct => ct.MedicineId)
                .ToList();

            foreach (var group in groupedMedicineUsage)
            {
                var medicine = await _unitOfWork.Repository<Medicine>().Query()
                    .FirstOrDefaultAsync(m => m.Id == group.Key, cancellationToken);

                if (medicine is null)
                {
                    await _unitOfWork.RollbackAsync(cancellationToken);
                    return Result.Fail("Có thuốc trong đơn không còn tồn tại trong hệ thống.");
                }

                var totalRequired = group.Sum(x => x.SoLuong);
                if (totalRequired > medicine.StockQuantity)
                {
                    await _unitOfWork.RollbackAsync(cancellationToken);
                    return Result.Fail(
                        $"Thuốc \"{medicine.Name}\" không đủ tồn kho (còn {medicine.StockQuantity} {medicine.Unit}, cần {totalRequired}).");
                }

                medicine.StockQuantity -= totalRequired;
                _unitOfWork.Repository<Medicine>().Update(medicine);
            }

            // Khóa phiếu khám
            phieuKham.TrangThai = TrangThaiPhieuKham.HoanThanh;
            _unitOfWork.PhieuKhams.Update(phieuKham);

            // Chuyển trạng thái lịch hẹn sang Hoàn thành + ghi lịch sử
            if (phieuKham.LichHen is not null)
            {
                var trangThaiCu = phieuKham.LichHen.TrangThai;
                var transition = phieuKham.LichHen.ChuyenTrangThai(TrangThaiLichHen.HoanThanh);
                if (!transition.Success)
                {
                    await _unitOfWork.RollbackAsync(cancellationToken);
                    return Result.Fail(transition.Error!);
                }

                _unitOfWork.LichHens.Update(phieuKham.LichHen);

                await _unitOfWork.Repository<LichSuLichHen>().AddAsync(new LichSuLichHen
                {
                    LichHenId = phieuKham.LichHen.Id,
                    TrangThaiCu = trangThaiCu,
                    TrangThaiMoi = TrangThaiLichHen.HoanThanh,
                    NguoiThayDoiId = phieuKham.Doctor.UserId,
                    GhiChu = $"Hoàn tất khám bệnh ({phieuKham.MaPhieuKham})",
                    ThoiGian = now
                }, cancellationToken);
            }

            // Tạo hóa đơn và chi tiết hóa đơn (không gán cột ThanhTien vì là computed persisted)
            var chiTietHoaDons = new List<ChiTietHoaDon>
            {
                new()
                {
                    LoaiMuc = LoaiMucHoaDon.PhiKham,
                    TenMuc = CatChuoi(
                        $"Phí khám - BS. {phieuKham.Doctor.FullName} ({phieuKham.Doctor.Specialty.Name})",
                        200),
                    SoLuong = 1,
                    DonGia = phieuKham.Doctor.ConsultationFee
                }
            };

            foreach (var ct in prescriptionLines)
            {
                chiTietHoaDons.Add(new ChiTietHoaDon
                {
                    LoaiMuc = LoaiMucHoaDon.Thuoc,
                    TenMuc = CatChuoi($"{ct.Medicine.Name} ({ct.Medicine.Unit})", 200),
                    SoLuong = ct.SoLuong,
                    DonGia = ct.DonGia
                });
            }

            foreach (var cd in serviceLines)
            {
                chiTietHoaDons.Add(new ChiTietHoaDon
                {
                    LoaiMuc = LoaiMucHoaDon.DichVu,
                    TenMuc = CatChuoi(cd.DichVu.TenDichVu, 200),
                    SoLuong = cd.SoLuong,
                    DonGia = cd.DonGia
                });
            }

            var tongTien = chiTietHoaDons.Sum(x => x.SoLuong * x.DonGia);

            var hoaDon = new HoaDon
            {
                MaHoaDon = BusinessValidationHelper.TaoMaTam("HD"),
                PhieuKhamId = phieuKham.Id,
                PatientId = phieuKham.HoSoBenhAn.PatientId,
                NguoiLapId = null,
                TongTien = tongTien,
                GiamGia = 0m,
                TrangThai = TrangThaiHoaDon.ChuaThanhToan,
                NgayLap = now,
                ChiTietHoaDons = chiTietHoaDons
            };

            await _unitOfWork.HoaDons.AddAsync(hoaDon, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            hoaDon.MaHoaDon = $"HD{hoaDon.Id:D6}";
            _unitOfWork.HoaDons.Update(hoaDon);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Thông báo cho bệnh nhân (nếu có tài khoản)
            var patientUserId = phieuKham.HoSoBenhAn.Patient.UserId;
            if (patientUserId.HasValue)
            {
                await _thongBaoService.TaoThongBaoAsync(
                    patientUserId.Value,
                    $"Hoàn tất khám bệnh ({phieuKham.MaPhieuKham})",
                    $"BS. {phieuKham.Doctor.FullName} đã hoàn tất buổi khám. " +
                    $"Chẩn đoán: {phieuKham.ChanDoan}. " +
                    $"Hóa đơn {hoaDon.MaHoaDon} với tổng tiền {tongTien:N0} đ đã sẵn sàng thanh toán.",
                    LoaiThongBao.HeThong,
                    phieuKham.LichHenId,
                    cancellationToken);
            }

            await _unitOfWork.CommitAsync(cancellationToken);
            return Result.Ok();
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<IReadOnlyList<ThuocLuaChonDto>> LayThuocHoatDongAsync(
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.Repository<Medicine>().Query()
            .AsNoTracking()
            .Where(m => m.IsActive)
            .OrderBy(m => m.Name)
            .Select(m => new ThuocLuaChonDto
            {
                Id = m.Id,
                Name = m.Name,
                ActiveIngredient = m.ActiveIngredient,
                Unit = m.Unit,
                Price = m.Price,
                StockQuantity = m.StockQuantity,
                CategoryName = m.MedicineCategory.Name
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<DichVuLuaChonDto>> LayDichVuHoatDongAsync(
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.Repository<DichVu>().Query()
            .AsNoTracking()
            .Where(dv => dv.ConHieuLuc)
            .OrderBy(dv => dv.LoaiDichVu)
            .ThenBy(dv => dv.TenDichVu)
            .Select(dv => new DichVuLuaChonDto
            {
                Id = dv.Id,
                MaDichVu = dv.MaDichVu,
                TenDichVu = dv.TenDichVu,
                LoaiDichVu = dv.LoaiDichVu,
                DonGia = dv.DonGia
            })
            .ToListAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<DanhSachChoItemDto>> LayLichTheoTrangThaiAsync(
        int doctorId,
        DateOnly ngay,
        TrangThaiLichHen trangThai,
        CancellationToken cancellationToken)
    {
        return await _unitOfWork.LichHens.Query()
            .AsNoTracking()
            .Where(lh =>
                lh.DoctorId == doctorId &&
                lh.NgayHen == ngay &&
                lh.TrangThai == trangThai)
            .OrderBy(lh => lh.SoThuTu ?? int.MaxValue)
            .ThenBy(lh => lh.GioBatDau)
            .ThenBy(lh => lh.Id)
            .Select(lh => new DanhSachChoItemDto
            {
                LichHenId = lh.Id,
                MaLichHen = lh.MaLichHen,
                SoThuTu = lh.SoThuTu,
                NgayHen = lh.NgayHen,
                GioBatDau = lh.GioBatDau,
                GioKetThuc = lh.GioKetThuc,
                TenCa = lh.LichLamViec.CaLamViec.TenCa,
                PatientId = lh.PatientId,
                PatientCode = lh.Patient.PatientCode,
                PatientName = lh.Patient.FullName,
                PatientGender = lh.Patient.Gender,
                PatientDateOfBirth = lh.Patient.DateOfBirth,
                PatientPhone = lh.Patient.Phone,
                LyDoKham = lh.LyDoKham,
                TrangThai = lh.TrangThai,
                PhieuKhamId = lh.PhieuKham != null ? (int?)lh.PhieuKham.Id : null,
                MaPhieuKham = lh.PhieuKham != null ? lh.PhieuKham.MaPhieuKham : null
            })
            .ToListAsync(cancellationToken);
    }

    private async Task<Result<PhieuKham>> LayPhieuKhamDeChinhSuaAsync(
        int phieuKhamId,
        int doctorId,
        CancellationToken cancellationToken)
    {
        if (phieuKhamId <= 0 || doctorId <= 0)
        {
            return Result<PhieuKham>.Fail(LoiKhongCoQuyenPhieuKham);
        }

        var phieuKham = await _unitOfWork.PhieuKhams.GetWithChiTietAsync(phieuKhamId, cancellationToken);
        if (phieuKham is null || phieuKham.DoctorId != doctorId)
        {
            return Result<PhieuKham>.Fail(LoiKhongCoQuyenPhieuKham);
        }

        if (phieuKham.TrangThai != TrangThaiPhieuKham.DangKham)
        {
            return Result<PhieuKham>.Fail(LoiPhieuKhamDaKhoa);
        }

        return Result<PhieuKham>.Ok(phieuKham);
    }

    private static Result KiemTraThongTinKham(CapNhatPhieuKhamDto dto, DateTime ngayKham)
    {
        var trieuChung = BusinessValidationHelper.TrimOrNull(dto.TrieuChung);
        if (trieuChung is not null && trieuChung.Length > 1000)
        {
            return Result.Fail("Triệu chứng không được vượt quá 1000 ký tự.");
        }

        var chanDoan = BusinessValidationHelper.TrimOrNull(dto.ChanDoan);
        if (chanDoan is not null && chanDoan.Length > 1000)
        {
            return Result.Fail("Chẩn đoán không được vượt quá 1000 ký tự.");
        }

        var ketLuan = BusinessValidationHelper.TrimOrNull(dto.KetLuan);
        if (ketLuan is not null && ketLuan.Length > 1000)
        {
            return Result.Fail("Kết luận không được vượt quá 1000 ký tự.");
        }

        var loiDan = BusinessValidationHelper.TrimOrNull(dto.LoiDanBacSi);
        if (loiDan is not null && loiDan.Length > 1000)
        {
            return Result.Fail("Lời dặn bác sĩ không được vượt quá 1000 ký tự.");
        }

        if (dto.NhietDo.HasValue && (dto.NhietDo.Value < 30m || dto.NhietDo.Value > 45m))
        {
            return Result.Fail("Nhiệt độ phải nằm trong khoảng 30 – 45 °C.");
        }

        if (dto.Mach.HasValue && (dto.Mach.Value < 20 || dto.Mach.Value > 250))
        {
            return Result.Fail("Mạch phải nằm trong khoảng 20 – 250 lần/phút.");
        }

        if (dto.HuyetApTamThu.HasValue && (dto.HuyetApTamThu.Value < 40 || dto.HuyetApTamThu.Value > 300))
        {
            return Result.Fail("Huyết áp tâm thu phải nằm trong khoảng 40 – 300 mmHg.");
        }

        if (dto.HuyetApTamTruong.HasValue && (dto.HuyetApTamTruong.Value < 20 || dto.HuyetApTamTruong.Value > 200))
        {
            return Result.Fail("Huyết áp tâm trương phải nằm trong khoảng 20 – 200 mmHg.");
        }

        if (dto.CanNang.HasValue && (dto.CanNang.Value < 0.5m || dto.CanNang.Value > 500m))
        {
            return Result.Fail("Cân nặng phải nằm trong khoảng 0,5 – 500 kg.");
        }

        if (dto.ChieuCao.HasValue && (dto.ChieuCao.Value < 20m || dto.ChieuCao.Value > 250m))
        {
            return Result.Fail("Chiều cao phải nằm trong khoảng 20 – 250 cm.");
        }

        if (dto.NgayTaiKham.HasValue && dto.NgayTaiKham.Value < DateOnly.FromDateTime(ngayKham))
        {
            return Result.Fail("Ngày tái khám không được nhỏ hơn ngày khám.");
        }

        return Result.Ok();
    }

    private static Result KiemTraDongDonThuoc(
        int soLuong,
        string? lieuDung,
        string? cachDung,
        int? soNgayDung,
        string? ghiChu)
    {
        if (soLuong <= 0)
        {
            return Result.Fail("Số lượng thuốc phải lớn hơn 0.");
        }

        var normalizedLieuDung = BusinessValidationHelper.TrimOrNull(lieuDung);
        if (normalizedLieuDung is not null && normalizedLieuDung.Length > 100)
        {
            return Result.Fail("Liều dùng không được vượt quá 100 ký tự.");
        }

        var normalizedCachDung = BusinessValidationHelper.TrimOrNull(cachDung);
        if (normalizedCachDung is not null && normalizedCachDung.Length > 200)
        {
            return Result.Fail("Cách dùng không được vượt quá 200 ký tự.");
        }

        if (soNgayDung.HasValue && (soNgayDung.Value <= 0 || soNgayDung.Value > 365))
        {
            return Result.Fail("Số ngày dùng phải từ 1 đến 365 ngày.");
        }

        var normalizedGhiChu = BusinessValidationHelper.TrimOrNull(ghiChu);
        if (normalizedGhiChu is not null && normalizedGhiChu.Length > 300)
        {
            return Result.Fail("Ghi chú dòng thuốc không được vượt quá 300 ký tự.");
        }

        return Result.Ok();
    }

    private static string CatChuoi(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];
}
