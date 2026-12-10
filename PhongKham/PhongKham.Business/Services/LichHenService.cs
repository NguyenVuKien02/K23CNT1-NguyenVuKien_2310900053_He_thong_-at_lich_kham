using Microsoft.EntityFrameworkCore;
using PhongKham.Business.DTOs.DanhGia;
using PhongKham.Business.DTOs.LichHen;
using PhongKham.Business.Helpers;
using PhongKham.Common.Constants;
using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;
using PhongKham.Common.Results;
using PhongKham.Data.Entities;
using PhongKham.Data.Repositories;

namespace PhongKham.Business.Services;

public class LichHenService : ILichHenService
{
    private const string LoiTrungKhungGio = "Khung giờ vừa được người khác đặt";

    private readonly IUnitOfWork _unitOfWork;
    private readonly IThongBaoService _thongBaoService;

    public LichHenService(IUnitOfWork unitOfWork, IThongBaoService thongBaoService)
    {
        _unitOfWork = unitOfWork;
        _thongBaoService = thongBaoService;
    }

    public async Task<IReadOnlyList<KhungGioTrongDto>> LayKhungGioTrongAsync(
        int doctorId,
        DateOnly ngay,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.Now;
        var today = DateOnly.FromDateTime(now);

        if (doctorId <= 0 || ngay < today)
        {
            return Array.Empty<KhungGioTrongDto>();
        }

        var doctorActive = await _unitOfWork.Repository<Doctor>().Query()
            .AsNoTracking()
            .AnyAsync(
                d => d.Id == doctorId && d.IsActive && d.User.IsActive && d.Specialty.IsActive,
                cancellationToken);

        if (!doctorActive)
        {
            return Array.Empty<KhungGioTrongDto>();
        }

        var activeSchedules = await LayCaLamViecHoatDongAsync(doctorId, ngay, cancellationToken);
        if (activeSchedules.Count == 0)
        {
            return Array.Empty<KhungGioTrongDto>();
        }

        var activeAppointments = await _unitOfWork.LichHens.Query()
            .AsNoTracking()
            .Where(lh =>
                lh.DoctorId == doctorId &&
                lh.NgayHen == ngay &&
                lh.TrangThai < TrangThaiLichHen.DaHuy)
            .Select(lh => new AppointmentSlotSnapshot(lh.LichLamViecId, lh.GioBatDau, lh.GioKetThuc))
            .ToListAsync(cancellationToken);

        var nowTime = TimeOnly.FromDateTime(now);
        var slots = new List<KhungGioTrongDto>();
        var addedStartTimes = new HashSet<TimeOnly>();

        foreach (var schedule in activeSchedules)
        {
            if (schedule.ThoiLuongKhungGio <= 0 || schedule.SoBenhNhanToiDa <= 0)
            {
                continue;
            }

            var activeCountInShift = activeAppointments.Count(lh => lh.LichLamViecId == schedule.Id);
            if (activeCountInShift >= schedule.SoBenhNhanToiDa)
            {
                continue;
            }

            foreach (var slot in TaoDanhSachKhungGioChoCa(schedule))
            {
                if (ngay == today && slot.GioBatDau <= nowTime)
                {
                    continue;
                }

                var hasBookedAppointment = activeAppointments.Any(lh =>
                    lh.GioBatDau < slot.GioKetThuc && lh.GioKetThuc > slot.GioBatDau);

                if (hasBookedAppointment || !addedStartTimes.Add(slot.GioBatDau))
                {
                    continue;
                }

                slots.Add(slot);
            }
        }

        return slots
            .OrderBy(s => s.GioBatDau)
            .ThenBy(s => s.GioKetThuc)
            .ToList();
    }

    public async Task<Result<int>> DatLichAsync(
        DatLichDto dto,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (dto is null)
        {
            return Result<int>.Fail("Thông tin đặt lịch không hợp lệ.");
        }

        var lyDoKham = BusinessValidationHelper.TrimOrNull(dto.LyDoKham);
        if (lyDoKham is not null && lyDoKham.Length > 500)
        {
            return Result<int>.Fail("Lý do khám không được vượt quá 500 ký tự.");
        }

        var patient = await LayBenhNhanTheoUserIdAsync(userId, cancellationToken);
        if (patient is null)
        {
            return Result<int>.Fail("Chỉ bệnh nhân đã đăng nhập mới có thể đặt lịch khám.");
        }

        var slotValidation = await XacThucKhungGioDatAsync(
            patient.PatientId,
            dto.DoctorId,
            dto.LichLamViecId,
            dto.NgayHen,
            dto.GioBatDau,
            excludeLichHenId: null,
            cancellationToken);

        if (!slotValidation.Success || slotValidation.Data is null)
        {
            return Result<int>.Fail(slotValidation.Error ?? "Khung giờ không hợp lệ.");
        }

        var validatedSlot = slotValidation.Data;
        var now = DateTime.Now;

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var lichHen = new LichHen
            {
                MaLichHen = BusinessValidationHelper.TaoMaTam("LH"),
                PatientId = patient.PatientId,
                DoctorId = validatedSlot.DoctorId,
                LichLamViecId = validatedSlot.LichLamViecId,
                NgayHen = dto.NgayHen,
                GioBatDau = validatedSlot.GioBatDau,
                GioKetThuc = validatedSlot.GioKetThuc,
                LyDoKham = lyDoKham,
                HinhThucDat = HinhThucDat.Online,
                TrangThai = TrangThaiLichHen.ChoXacNhan,
                NguoiTaoId = userId,
                NgayTao = now
            };

            await _unitOfWork.LichHens.AddAsync(lichHen, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            lichHen.MaLichHen = $"LH{lichHen.Id:D6}";
            _unitOfWork.LichHens.Update(lichHen);

            await _unitOfWork.Repository<LichSuLichHen>().AddAsync(new LichSuLichHen
            {
                LichHenId = lichHen.Id,
                TrangThaiCu = null,
                TrangThaiMoi = TrangThaiLichHen.ChoXacNhan,
                NguoiThayDoiId = userId,
                GhiChu = "Bệnh nhân đặt lịch khám trực tuyến",
                ThoiGian = now
            }, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _thongBaoService.TaoThongBaoAsync(
                userId,
                $"Đặt lịch khám thành công ({lichHen.MaLichHen})",
                $"Lịch hẹn khám với BS. {validatedSlot.DoctorName} ({validatedSlot.SpecialtyName}) " +
                $"lúc {validatedSlot.GioBatDau:HH:mm} - {validatedSlot.GioKetThuc:HH:mm} ngày {dto.NgayHen:dd/MM/yyyy} " +
                $"đã được ghi nhận và đang chờ lễ tân xác nhận.",
                LoaiThongBao.HeThong,
                lichHen.Id,
                cancellationToken);

            await ThongBaoLeTanAsync(
                $"Lịch hẹn mới cần xác nhận ({lichHen.MaLichHen})",
                $"Bệnh nhân {patient.FullName} vừa đặt lịch khám với BS. {validatedSlot.DoctorName} " +
                $"lúc {validatedSlot.GioBatDau:HH:mm} ngày {dto.NgayHen:dd/MM/yyyy}.",
                LoaiThongBao.HeThong,
                lichHen.Id,
                cancellationToken);

            await _unitOfWork.CommitAsync(cancellationToken);
            return Result<int>.Ok(lichHen.Id);
        }
        catch (DbUpdateException ex) when (BusinessValidationHelper.IsUniqueConstraintViolation(ex))
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            return Result<int>.Fail(LoiTrungKhungGio);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result> HuyLichAsync(
        int lichHenId,
        int userId,
        string lyDo,
        CancellationToken cancellationToken = default)
    {
        if (lichHenId <= 0 || userId <= 0)
        {
            return Result.Fail("Không tìm thấy lịch hẹn.");
        }

        var lyDoHuy = BusinessValidationHelper.TrimOrNull(lyDo);
        if (string.IsNullOrWhiteSpace(lyDoHuy))
        {
            return Result.Fail("Vui lòng nhập lý do hủy lịch hẹn.");
        }

        if (lyDoHuy.Length > 300)
        {
            return Result.Fail("Lý do hủy không được vượt quá 300 ký tự.");
        }

        var patient = await LayBenhNhanTheoUserIdAsync(userId, cancellationToken);
        if (patient is null)
        {
            return Result.Fail("Không tìm thấy hồ sơ bệnh nhân.");
        }

        var lichHen = await _unitOfWork.LichHens.Query()
            .Include(lh => lh.Doctor)
            .FirstOrDefaultAsync(lh => lh.Id == lichHenId, cancellationToken);

        if (lichHen is null || lichHen.PatientId != patient.PatientId)
        {
            return Result.Fail("Không tìm thấy lịch hẹn hoặc bạn không có quyền hủy lịch hẹn này.");
        }

        if (lichHen.TrangThai is not (TrangThaiLichHen.ChoXacNhan or TrangThaiLichHen.DaXacNhan))
        {
            return Result.Fail("Chỉ có thể hủy lịch hẹn đang ở trạng thái Chờ xác nhận hoặc Đã xác nhận.");
        }

        var now = DateTime.Now;
        if (!lichHen.CoTheHuy(now, QuyDinh.GioHuyToiThieu))
        {
            return Result.Fail(
                $"Chỉ được hủy lịch hẹn trước giờ khám ít nhất {QuyDinh.GioHuyToiThieu} giờ.");
        }

        var trangThaiCu = lichHen.TrangThai;
        var transition = lichHen.ChuyenTrangThai(TrangThaiLichHen.DaHuy);
        if (!transition.Success)
        {
            return Result.Fail(transition.Error!);
        }

        lichHen.LyDoHuy = lyDoHuy;

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            _unitOfWork.LichHens.Update(lichHen);

            await _unitOfWork.Repository<LichSuLichHen>().AddAsync(new LichSuLichHen
            {
                LichHenId = lichHen.Id,
                TrangThaiCu = trangThaiCu,
                TrangThaiMoi = TrangThaiLichHen.DaHuy,
                NguoiThayDoiId = userId,
                GhiChu = CatChuoi($"Bệnh nhân hủy lịch: {lyDoHuy}", 300),
                ThoiGian = now
            }, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await ThongBaoLeTanAsync(
                $"Bệnh nhân hủy lịch hẹn ({lichHen.MaLichHen})",
                $"Bệnh nhân {patient.FullName} đã hủy lịch khám BS. {lichHen.Doctor.FullName} " +
                $"lúc {lichHen.GioBatDau:HH:mm} ngày {lichHen.NgayHen:dd/MM/yyyy}. Lý do: {lyDoHuy}.",
                LoaiThongBao.Huy,
                lichHen.Id,
                cancellationToken);

            await _unitOfWork.CommitAsync(cancellationToken);
            return Result.Ok();
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result<int>> DoiLichAsync(
        DoiLichDto dto,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (dto is null || dto.LichHenCuId <= 0)
        {
            return Result<int>.Fail("Thông tin đổi lịch không hợp lệ.");
        }

        var lyDoKhamMoi = BusinessValidationHelper.TrimOrNull(dto.LyDoKham);
        if (lyDoKhamMoi is not null && lyDoKhamMoi.Length > 500)
        {
            return Result<int>.Fail("Lý do khám không được vượt quá 500 ký tự.");
        }

        var lyDoDoiLich = BusinessValidationHelper.TrimOrNull(dto.LyDoDoiLich) ?? "Bệnh nhân đổi lịch khám";
        if (lyDoDoiLich.Length > 300)
        {
            return Result<int>.Fail("Lý do đổi lịch không được vượt quá 300 ký tự.");
        }

        var patient = await LayBenhNhanTheoUserIdAsync(userId, cancellationToken);
        if (patient is null)
        {
            return Result<int>.Fail("Không tìm thấy hồ sơ bệnh nhân.");
        }

        var oldLichHen = await _unitOfWork.LichHens.Query()
            .Include(lh => lh.Doctor)
            .FirstOrDefaultAsync(lh => lh.Id == dto.LichHenCuId, cancellationToken);

        if (oldLichHen is null || oldLichHen.PatientId != patient.PatientId)
        {
            return Result<int>.Fail("Không tìm thấy lịch hẹn hoặc bạn không có quyền đổi lịch hẹn này.");
        }

        if (oldLichHen.TrangThai is not (TrangThaiLichHen.ChoXacNhan or TrangThaiLichHen.DaXacNhan))
        {
            return Result<int>.Fail("Chỉ có thể đổi lịch hẹn đang ở trạng thái Chờ xác nhận hoặc Đã xác nhận.");
        }

        var now = DateTime.Now;
        if (!oldLichHen.CoTheHuy(now, QuyDinh.GioHuyToiThieu))
        {
            return Result<int>.Fail(
                $"Chỉ được đổi lịch hẹn trước giờ khám ít nhất {QuyDinh.GioHuyToiThieu} giờ.");
        }

        if (oldLichHen.DoctorId == dto.DoctorId &&
            oldLichHen.NgayHen == dto.NgayHen &&
            oldLichHen.GioBatDau == dto.GioBatDau)
        {
            return Result<int>.Fail("Vui lòng chọn khung giờ hoặc bác sĩ khác với lịch hẹn hiện tại.");
        }

        var slotValidation = await XacThucKhungGioDatAsync(
            patient.PatientId,
            dto.DoctorId,
            dto.LichLamViecId,
            dto.NgayHen,
            dto.GioBatDau,
            excludeLichHenId: oldLichHen.Id,
            cancellationToken);

        if (!slotValidation.Success || slotValidation.Data is null)
        {
            return Result<int>.Fail(slotValidation.Error ?? "Khung giờ mới không hợp lệ.");
        }

        var validatedSlot = slotValidation.Data;
        var oldTrangThai = oldLichHen.TrangThai;
        var oldLyDoHuy = oldLichHen.LyDoHuy;

        var transition = oldLichHen.ChuyenTrangThai(TrangThaiLichHen.DaHuy);
        if (!transition.Success)
        {
            return Result<int>.Fail(transition.Error!);
        }

        oldLichHen.LyDoHuy = CatChuoi(lyDoDoiLich, 300);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            _unitOfWork.LichHens.Update(oldLichHen);

            var oldHistory = new LichSuLichHen
            {
                LichHenId = oldLichHen.Id,
                TrangThaiCu = oldTrangThai,
                TrangThaiMoi = TrangThaiLichHen.DaHuy,
                NguoiThayDoiId = userId,
                GhiChu = CatChuoi($"Đổi lịch khám: {lyDoDoiLich}", 300),
                ThoiGian = now
            };
            await _unitOfWork.Repository<LichSuLichHen>().AddAsync(oldHistory, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var newLichHen = new LichHen
            {
                MaLichHen = BusinessValidationHelper.TaoMaTam("LH"),
                PatientId = patient.PatientId,
                DoctorId = validatedSlot.DoctorId,
                LichLamViecId = validatedSlot.LichLamViecId,
                NgayHen = dto.NgayHen,
                GioBatDau = validatedSlot.GioBatDau,
                GioKetThuc = validatedSlot.GioKetThuc,
                LyDoKham = lyDoKhamMoi ?? oldLichHen.LyDoKham,
                HinhThucDat = HinhThucDat.Online,
                TrangThai = TrangThaiLichHen.ChoXacNhan,
                NguoiTaoId = userId,
                NgayTao = now
            };

            await _unitOfWork.LichHens.AddAsync(newLichHen, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            newLichHen.MaLichHen = $"LH{newLichHen.Id:D6}";
            _unitOfWork.LichHens.Update(newLichHen);

            oldHistory.GhiChu = CatChuoi($"Đổi sang lịch hẹn {newLichHen.MaLichHen}: {lyDoDoiLich}", 300);
            _unitOfWork.Repository<LichSuLichHen>().Update(oldHistory);

            await _unitOfWork.Repository<LichSuLichHen>().AddAsync(new LichSuLichHen
            {
                LichHenId = newLichHen.Id,
                TrangThaiCu = null,
                TrangThaiMoi = TrangThaiLichHen.ChoXacNhan,
                NguoiThayDoiId = userId,
                GhiChu = CatChuoi($"Đổi từ lịch hẹn {oldLichHen.MaLichHen}", 300),
                ThoiGian = now
            }, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _thongBaoService.TaoThongBaoAsync(
                userId,
                $"Đổi lịch khám thành công ({newLichHen.MaLichHen})",
                $"Lịch hẹn cũ {oldLichHen.MaLichHen} ({oldLichHen.GioBatDau:HH:mm} {oldLichHen.NgayHen:dd/MM/yyyy}) đã được hủy. " +
                $"Lịch hẹn mới với BS. {validatedSlot.DoctorName} lúc {validatedSlot.GioBatDau:HH:mm} - {validatedSlot.GioKetThuc:HH:mm} " +
                $"ngày {dto.NgayHen:dd/MM/yyyy} đang chờ lễ tân xác nhận.",
                LoaiThongBao.HeThong,
                newLichHen.Id,
                cancellationToken);

            await ThongBaoLeTanAsync(
                $"Bệnh nhân đổi lịch hẹn ({oldLichHen.MaLichHen} → {newLichHen.MaLichHen})",
                $"Bệnh nhân {patient.FullName} đã đổi từ lịch {oldLichHen.MaLichHen} sang lịch mới {newLichHen.MaLichHen} " +
                $"với BS. {validatedSlot.DoctorName} lúc {validatedSlot.GioBatDau:HH:mm} ngày {dto.NgayHen:dd/MM/yyyy}.",
                LoaiThongBao.HeThong,
                newLichHen.Id,
                cancellationToken);

            await _unitOfWork.CommitAsync(cancellationToken);
            return Result<int>.Ok(newLichHen.Id);
        }
        catch (DbUpdateException ex) when (BusinessValidationHelper.IsUniqueConstraintViolation(ex))
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            oldLichHen.TrangThai = oldTrangThai;
            oldLichHen.LyDoHuy = oldLyDoHuy;
            return Result<int>.Fail(LoiTrungKhungGio);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            oldLichHen.TrangThai = oldTrangThai;
            oldLichHen.LyDoHuy = oldLyDoHuy;
            throw;
        }
    }

    public async Task<Result<DanhSachLichHenBenhNhanDto>> LayLichCuaBenhNhanAsync(
        int userId,
        TrangThaiLichHen? trangThai = null,
        int page = 1,
        int pageSize = PagedList<LichHenBenhNhanDto>.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var patient = await LayBenhNhanTheoUserIdAsync(userId, cancellationToken);
        if (patient is null)
        {
            return Result<DanhSachLichHenBenhNhanDto>.Fail("Không tìm thấy hồ sơ bệnh nhân.");
        }

        var normalizedPageSize = pageSize < 1 ? PagedList<LichHenBenhNhanDto>.DefaultPageSize : pageSize;
        var normalizedPage = page < 1 ? 1 : page;

        var baseQuery = _unitOfWork.LichHens.Query()
            .AsNoTracking()
            .Where(lh => lh.PatientId == patient.PatientId);

        var statusCounts = await baseQuery
            .GroupBy(lh => lh.TrangThai)
            .Select(g => new { TrangThai = g.Key, SoLuong = g.Count() })
            .ToListAsync(cancellationToken);

        var countDict = statusCounts.ToDictionary(x => x.TrangThai, x => x.SoLuong);
        var totalAll = statusCounts.Sum(x => x.SoLuong);

        var filteredQuery = trangThai.HasValue
            ? baseQuery.Where(lh => lh.TrangThai == trangThai.Value)
            : baseQuery;

        var totalCount = await filteredQuery.CountAsync(cancellationToken);
        if (totalCount == 0)
        {
            return Result<DanhSachLichHenBenhNhanDto>.Ok(new DanhSachLichHenBenhNhanDto
            {
                DanhSach = PagedList<LichHenBenhNhanDto>.Empty(normalizedPageSize),
                DemTheoTrangThai = countDict,
                TongTatCa = totalAll
            });
        }

        var totalPages = (int)Math.Ceiling(totalCount / (double)normalizedPageSize);
        if (normalizedPage > totalPages)
        {
            normalizedPage = totalPages;
        }

        var rawItems = await filteredQuery
            .OrderByDescending(lh => lh.NgayHen)
            .ThenByDescending(lh => lh.GioBatDau)
            .ThenByDescending(lh => lh.Id)
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .Select(lh => new
            {
                lh.Id,
                lh.MaLichHen,
                lh.DoctorId,
                DoctorName = lh.Doctor.FullName,
                DoctorDegree = lh.Doctor.Degree,
                DoctorAvatarUrl = lh.Doctor.AvatarUrl,
                SpecialtyId = lh.Doctor.SpecialtyId,
                SpecialtyName = lh.Doctor.Specialty.Name,
                ConsultationFee = lh.Doctor.ConsultationFee,
                TenCa = lh.LichLamViec.CaLamViec.TenCa,
                lh.NgayHen,
                lh.GioBatDau,
                lh.GioKetThuc,
                lh.LyDoKham,
                lh.LyDoHuy,
                lh.HinhThucDat,
                lh.TrangThai,
                lh.SoThuTu,
                lh.NgayTao,
                CoPhieuKham = lh.PhieuKham != null,
                CoDanhGia = lh.DanhGium != null
            })
            .ToListAsync(cancellationToken);

        var now = DateTime.Now;
        var items = rawItems
            .Select(x =>
            {
                var coTheHuy = KiemTraCoTheHuy(x.TrangThai, x.NgayHen, x.GioBatDau, now);
                return new LichHenBenhNhanDto
                {
                    Id = x.Id,
                    MaLichHen = x.MaLichHen,
                    DoctorId = x.DoctorId,
                    DoctorName = x.DoctorName,
                    DoctorDegree = x.DoctorDegree,
                    DoctorAvatarUrl = x.DoctorAvatarUrl,
                    SpecialtyId = x.SpecialtyId,
                    SpecialtyName = x.SpecialtyName,
                    ConsultationFee = x.ConsultationFee,
                    TenCa = x.TenCa,
                    NgayHen = x.NgayHen,
                    GioBatDau = x.GioBatDau,
                    GioKetThuc = x.GioKetThuc,
                    LyDoKham = x.LyDoKham,
                    LyDoHuy = x.LyDoHuy,
                    HinhThucDat = x.HinhThucDat,
                    TrangThai = x.TrangThai,
                    SoThuTu = x.SoThuTu,
                    NgayTao = x.NgayTao,
                    CoPhieuKham = x.CoPhieuKham,
                    CoDanhGia = x.CoDanhGia,
                    CoTheHuy = coTheHuy,
                    CoTheDoiLich = coTheHuy
                };
            })
            .ToList();

        return Result<DanhSachLichHenBenhNhanDto>.Ok(new DanhSachLichHenBenhNhanDto
        {
            DanhSach = new PagedList<LichHenBenhNhanDto>(items, totalCount, normalizedPage, normalizedPageSize),
            DemTheoTrangThai = countDict,
            TongTatCa = totalAll
        });
    }

    public async Task<Result<LichHenChiTietBenhNhanDto>> LayChiTietCuaBenhNhanAsync(
        int lichHenId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (lichHenId <= 0 || userId <= 0)
        {
            return Result<LichHenChiTietBenhNhanDto>.Fail("Không tìm thấy lịch hẹn.");
        }

        var patient = await LayBenhNhanTheoUserIdAsync(userId, cancellationToken);
        if (patient is null)
        {
            return Result<LichHenChiTietBenhNhanDto>.Fail("Không tìm thấy hồ sơ bệnh nhân.");
        }

        var detail = await _unitOfWork.LichHens.Query()
            .AsNoTracking()
            .Where(lh => lh.Id == lichHenId && lh.PatientId == patient.PatientId)
            .Select(lh => new
            {
                lh.Id,
                lh.MaLichHen,
                lh.PatientId,
                PatientCode = lh.Patient.PatientCode,
                PatientName = lh.Patient.FullName,
                PatientPhone = lh.Patient.Phone,
                lh.DoctorId,
                DoctorName = lh.Doctor.FullName,
                DoctorDegree = lh.Doctor.Degree,
                DoctorAvatarUrl = lh.Doctor.AvatarUrl,
                SpecialtyId = lh.Doctor.SpecialtyId,
                SpecialtyName = lh.Doctor.Specialty.Name,
                ConsultationFee = lh.Doctor.ConsultationFee,
                lh.LichLamViecId,
                TenCa = lh.LichLamViec.CaLamViec.TenCa,
                lh.NgayHen,
                lh.GioBatDau,
                lh.GioKetThuc,
                lh.LyDoKham,
                lh.LyDoHuy,
                lh.HinhThucDat,
                lh.TrangThai,
                lh.SoThuTu,
                lh.NgayTao,
                PhieuKhamId = lh.PhieuKham != null ? (int?)lh.PhieuKham.Id : null,
                CoDanhGia = lh.DanhGium != null,
                DanhGia = lh.DanhGium == null
                    ? null
                    : new DanhGiaHienThiDto
                    {
                        Id = lh.DanhGium.Id,
                        SoSao = lh.DanhGium.SoSao,
                        NhanXet = lh.DanhGium.NhanXet,
                        NgayDanhGia = lh.DanhGium.NgayDanhGia,
                        HienThi = lh.DanhGium.HienThi
                    },
                LichSu = lh.LichSuLichHens
                    .OrderByDescending(ls => ls.ThoiGian)
                    .ThenByDescending(ls => ls.Id)
                    .Select(ls => new
                    {
                        ls.Id,
                        ls.TrangThaiCu,
                        ls.TrangThaiMoi,
                        ls.NguoiThayDoiId,
                        RoleName = ls.NguoiThayDoi != null ? ls.NguoiThayDoi.Role.Name : null,
                        ls.GhiChu,
                        ls.ThoiGian
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (detail is null)
        {
            return Result<LichHenChiTietBenhNhanDto>.Fail(
                "Không tìm thấy lịch hẹn hoặc bạn không có quyền xem lịch hẹn này.");
        }

        var now = DateTime.Now;
        var coTheHuy = KiemTraCoTheHuy(detail.TrangThai, detail.NgayHen, detail.GioBatDau, now);
        string? lyDoKhongTheHuy = null;

        if (!coTheHuy && detail.TrangThai is TrangThaiLichHen.ChoXacNhan or TrangThaiLichHen.DaXacNhan)
        {
            lyDoKhongTheHuy =
                $"Chỉ được hủy hoặc đổi lịch trước giờ khám ít nhất {QuyDinh.GioHuyToiThieu} giờ.";
        }

        return Result<LichHenChiTietBenhNhanDto>.Ok(new LichHenChiTietBenhNhanDto
        {
            Id = detail.Id,
            MaLichHen = detail.MaLichHen,
            PatientId = detail.PatientId,
            PatientCode = detail.PatientCode,
            PatientName = detail.PatientName,
            PatientPhone = detail.PatientPhone,
            DoctorId = detail.DoctorId,
            DoctorName = detail.DoctorName,
            DoctorDegree = detail.DoctorDegree,
            DoctorAvatarUrl = detail.DoctorAvatarUrl,
            SpecialtyId = detail.SpecialtyId,
            SpecialtyName = detail.SpecialtyName,
            ConsultationFee = detail.ConsultationFee,
            LichLamViecId = detail.LichLamViecId,
            TenCa = detail.TenCa,
            NgayHen = detail.NgayHen,
            GioBatDau = detail.GioBatDau,
            GioKetThuc = detail.GioKetThuc,
            LyDoKham = detail.LyDoKham,
            LyDoHuy = detail.LyDoHuy,
            HinhThucDat = detail.HinhThucDat,
            TrangThai = detail.TrangThai,
            SoThuTu = detail.SoThuTu,
            NgayTao = detail.NgayTao,
            CoPhieuKham = detail.PhieuKhamId.HasValue,
            PhieuKhamId = detail.PhieuKhamId,
            CoDanhGia = detail.CoDanhGia,
            DanhGia = detail.DanhGia,
            CoTheHuy = coTheHuy,
            CoTheDoiLich = coTheHuy,
            LyDoKhongTheHuy = lyDoKhongTheHuy,
            LichSu = detail.LichSu
                .Select(ls => new LichSuLichHenDto
                {
                    Id = ls.Id,
                    TrangThaiCu = ls.TrangThaiCu,
                    TrangThaiMoi = ls.TrangThaiMoi,
                    NguoiThayDoi = ls.NguoiThayDoiId == userId
                        ? "Bạn"
                        : EnumDisplayHelper.TenVaiTro(ls.RoleName),
                    GhiChu = ls.GhiChu,
                    ThoiGian = ls.ThoiGian
                })
                .ToList()
        });
    }

    public async Task<Result<BenhNhanTomTatDatLichDto>> LayThongTinBenhNhanDatLichAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        var patient = await LayBenhNhanTheoUserIdAsync(userId, cancellationToken);
        if (patient is null)
        {
            return Result<BenhNhanTomTatDatLichDto>.Fail("Không tìm thấy hồ sơ bệnh nhân.");
        }

        return Result<BenhNhanTomTatDatLichDto>.Ok(patient);
    }

    public async Task<DanhSachLichHenLeTanDto> TimKiemAsync(
        LichHenFilterDto filter,
        int page = 1,
        int pageSize = PagedList<LichHenLeTanDto>.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        filter ??= new LichHenFilterDto();
        var normalizedPageSize = pageSize < 1 ? PagedList<LichHenLeTanDto>.DefaultPageSize : pageSize;
        var normalizedPage = page < 1 ? 1 : page;

        var baseQuery = ApDungBoLocLeTan(
            _unitOfWork.LichHens.Query().AsNoTracking(),
            filter.NgayHen,
            filter.DoctorId,
            filter.TuKhoa);

        var statusCounts = await baseQuery
            .GroupBy(lh => lh.TrangThai)
            .Select(g => new { TrangThai = g.Key, SoLuong = g.Count() })
            .ToListAsync(cancellationToken);

        var countDict = statusCounts.ToDictionary(x => x.TrangThai, x => x.SoLuong);
        var totalAll = statusCounts.Sum(x => x.SoLuong);

        var filteredQuery = filter.TrangThai.HasValue
            ? baseQuery.Where(lh => lh.TrangThai == filter.TrangThai.Value)
            : baseQuery;

        var totalCount = await filteredQuery.CountAsync(cancellationToken);
        if (totalCount == 0)
        {
            return new DanhSachLichHenLeTanDto
            {
                DanhSach = PagedList<LichHenLeTanDto>.Empty(normalizedPageSize),
                DemTheoTrangThai = countDict,
                TongTatCa = totalAll
            };
        }

        var totalPages = (int)Math.Ceiling(totalCount / (double)normalizedPageSize);
        if (normalizedPage > totalPages)
        {
            normalizedPage = totalPages;
        }

        var orderedQuery = filter.NgayHen.HasValue
            ? filteredQuery
                .OrderBy(lh => lh.GioBatDau)
                .ThenBy(lh => lh.Id)
            : filteredQuery
                .OrderByDescending(lh => lh.NgayHen)
                .ThenBy(lh => lh.GioBatDau)
                .ThenByDescending(lh => lh.Id);

        var items = await DocTrangLichHenLeTanAsync(orderedQuery, normalizedPage, normalizedPageSize, cancellationToken);

        return new DanhSachLichHenLeTanDto
        {
            DanhSach = new PagedList<LichHenLeTanDto>(items, totalCount, normalizedPage, normalizedPageSize),
            DemTheoTrangThai = countDict,
            TongTatCa = totalAll
        };
    }

    public async Task<Result<LichHenChiTietLeTanDto>> LayChiTietLeTanAsync(
        int lichHenId,
        CancellationToken cancellationToken = default)
    {
        if (lichHenId <= 0)
        {
            return Result<LichHenChiTietLeTanDto>.Fail("Không tìm thấy lịch hẹn.");
        }

        var detail = await _unitOfWork.LichHens.Query()
            .AsNoTracking()
            .Where(lh => lh.Id == lichHenId)
            .Select(lh => new
            {
                lh.Id,
                lh.MaLichHen,
                lh.PatientId,
                PatientCode = lh.Patient.PatientCode,
                PatientName = lh.Patient.FullName,
                PatientDateOfBirth = lh.Patient.DateOfBirth,
                PatientGender = lh.Patient.Gender,
                PatientPhone = lh.Patient.Phone,
                PatientEmail = lh.Patient.Email,
                PatientAddress = lh.Patient.Address,
                PatientIdentityNumber = lh.Patient.IdentityNumber,
                MaHoSo = lh.Patient.HoSoBenhAn != null ? lh.Patient.HoSoBenhAn.MaHoSo : null,
                PatientHasAccount = lh.Patient.UserId != null,
                lh.DoctorId,
                DoctorName = lh.Doctor.FullName,
                DoctorDegree = lh.Doctor.Degree,
                SpecialtyName = lh.Doctor.Specialty.Name,
                ConsultationFee = lh.Doctor.ConsultationFee,
                TenCa = lh.LichLamViec.CaLamViec.TenCa,
                lh.NgayHen,
                lh.GioBatDau,
                lh.GioKetThuc,
                lh.LyDoKham,
                lh.LyDoHuy,
                lh.HinhThucDat,
                lh.TrangThai,
                lh.SoThuTu,
                lh.NgayTao,
                LichSu = lh.LichSuLichHens
                    .OrderByDescending(ls => ls.ThoiGian)
                    .ThenByDescending(ls => ls.Id)
                    .Select(ls => new
                    {
                        ls.Id,
                        ls.TrangThaiCu,
                        ls.TrangThaiMoi,
                        RoleName = ls.NguoiThayDoi != null ? ls.NguoiThayDoi.Role.Name : null,
                        TenNguoiThayDoi = ls.NguoiThayDoi != null
                            ? (ls.NguoiThayDoi.Staff != null
                                ? ls.NguoiThayDoi.Staff.FullName
                                : ls.NguoiThayDoi.Doctor != null
                                    ? ls.NguoiThayDoi.Doctor.FullName
                                    : ls.NguoiThayDoi.Patient != null
                                        ? ls.NguoiThayDoi.Patient.FullName
                                        : ls.NguoiThayDoi.Email)
                            : null,
                        ls.GhiChu,
                        ls.ThoiGian
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (detail is null)
        {
            return Result<LichHenChiTietLeTanDto>.Fail("Không tìm thấy lịch hẹn.");
        }

        var now = DateTime.Now;
        var today = DateOnly.FromDateTime(now);
        var (coTheXacNhan, coTheTuChoi, coTheCheckIn, coTheDanhDauVangMat) =
            TinhQuyenThaoTacLeTan(detail.TrangThai, detail.NgayHen, detail.GioBatDau, today, now);

        return Result<LichHenChiTietLeTanDto>.Ok(new LichHenChiTietLeTanDto
        {
            Id = detail.Id,
            MaLichHen = detail.MaLichHen,
            PatientId = detail.PatientId,
            PatientCode = detail.PatientCode,
            PatientName = detail.PatientName,
            PatientDateOfBirth = detail.PatientDateOfBirth,
            PatientGender = detail.PatientGender,
            PatientPhone = detail.PatientPhone,
            PatientEmail = detail.PatientEmail,
            PatientAddress = detail.PatientAddress,
            PatientIdentityNumber = detail.PatientIdentityNumber,
            MaHoSo = detail.MaHoSo,
            PatientHasAccount = detail.PatientHasAccount,
            DoctorId = detail.DoctorId,
            DoctorName = detail.DoctorName,
            DoctorDegree = detail.DoctorDegree,
            SpecialtyName = detail.SpecialtyName,
            ConsultationFee = detail.ConsultationFee,
            TenCa = detail.TenCa,
            NgayHen = detail.NgayHen,
            GioBatDau = detail.GioBatDau,
            GioKetThuc = detail.GioKetThuc,
            LyDoKham = detail.LyDoKham,
            LyDoHuy = detail.LyDoHuy,
            HinhThucDat = detail.HinhThucDat,
            TrangThai = detail.TrangThai,
            SoThuTu = detail.SoThuTu,
            NgayTao = detail.NgayTao,
            CoTheXacNhan = coTheXacNhan,
            CoTheTuChoi = coTheTuChoi,
            CoTheCheckIn = coTheCheckIn,
            CoTheDanhDauVangMat = coTheDanhDauVangMat,
            LichSu = detail.LichSu
                .Select(ls => new LichSuLichHenDto
                {
                    Id = ls.Id,
                    TrangThaiCu = ls.TrangThaiCu,
                    TrangThaiMoi = ls.TrangThaiMoi,
                    NguoiThayDoi = string.IsNullOrWhiteSpace(ls.TenNguoiThayDoi)
                        ? EnumDisplayHelper.TenVaiTro(ls.RoleName)
                        : $"{ls.TenNguoiThayDoi} ({EnumDisplayHelper.TenVaiTro(ls.RoleName)})",
                    GhiChu = ls.GhiChu,
                    ThoiGian = ls.ThoiGian
                })
                .ToList()
        });
    }

    public async Task<DanhSachTiepDonDto> LayDanhSachTiepDonHomNayAsync(
        int? doctorId = null,
        TrangThaiLichHen? trangThai = null,
        string? tuKhoa = null,
        int page = 1,
        int pageSize = PagedList<LichHenLeTanDto>.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var normalizedPageSize = pageSize < 1 ? PagedList<LichHenLeTanDto>.DefaultPageSize : pageSize;
        var normalizedPage = page < 1 ? 1 : page;

        var baseQuery = ApDungBoLocLeTan(
            _unitOfWork.LichHens.Query().AsNoTracking(),
            today,
            doctorId,
            tuKhoa);

        var statusCounts = await baseQuery
            .GroupBy(lh => lh.TrangThai)
            .Select(g => new { TrangThai = g.Key, SoLuong = g.Count() })
            .ToListAsync(cancellationToken);

        var countDict = statusCounts.ToDictionary(x => x.TrangThai, x => x.SoLuong);

        int? maxSoThuTuCuaBacSi = null;
        if (doctorId is > 0)
        {
            maxSoThuTuCuaBacSi = await _unitOfWork.LichHens.Query()
                .AsNoTracking()
                .Where(lh => lh.DoctorId == doctorId.Value && lh.NgayHen == today && lh.SoThuTu.HasValue)
                .MaxAsync(lh => (int?)lh.SoThuTu, cancellationToken) ?? 0;
        }

        var filteredQuery = trangThai.HasValue
            ? baseQuery.Where(lh => lh.TrangThai == trangThai.Value)
            : baseQuery.Where(lh => lh.TrangThai != TrangThaiLichHen.DaHuy);

        var totalCount = await filteredQuery.CountAsync(cancellationToken);
        if (totalCount == 0)
        {
            return new DanhSachTiepDonDto
            {
                NgayTiepDon = today,
                DanhSach = PagedList<LichHenLeTanDto>.Empty(normalizedPageSize),
                SoChoXacNhan = countDict.GetValueOrDefault(TrangThaiLichHen.ChoXacNhan),
                SoChoCheckIn = countDict.GetValueOrDefault(TrangThaiLichHen.DaXacNhan),
                SoDaCheckIn = countDict.GetValueOrDefault(TrangThaiLichHen.DaCheckIn),
                SoDangKham = countDict.GetValueOrDefault(TrangThaiLichHen.DangKham),
                SoHoanThanh = countDict.GetValueOrDefault(TrangThaiLichHen.HoanThanh),
                SoVangMat = countDict.GetValueOrDefault(TrangThaiLichHen.VangMat),
                SoThuTuCaoNhatCuaBacSi = maxSoThuTuCuaBacSi
            };
        }

        var totalPages = (int)Math.Ceiling(totalCount / (double)normalizedPageSize);
        if (normalizedPage > totalPages)
        {
            normalizedPage = totalPages;
        }

        var orderedQuery = filteredQuery
            .OrderBy(lh =>
                lh.TrangThai == TrangThaiLichHen.DaXacNhan ? 0 :
                lh.TrangThai == TrangThaiLichHen.DaCheckIn ? 1 :
                lh.TrangThai == TrangThaiLichHen.ChoXacNhan ? 2 :
                lh.TrangThai == TrangThaiLichHen.DangKham ? 3 :
                lh.TrangThai == TrangThaiLichHen.HoanThanh ? 4 : 5)
            .ThenBy(lh => lh.SoThuTu ?? int.MaxValue)
            .ThenBy(lh => lh.GioBatDau)
            .ThenBy(lh => lh.Id);

        var items = await DocTrangLichHenLeTanAsync(orderedQuery, normalizedPage, normalizedPageSize, cancellationToken);

        return new DanhSachTiepDonDto
        {
            NgayTiepDon = today,
            DanhSach = new PagedList<LichHenLeTanDto>(items, totalCount, normalizedPage, normalizedPageSize),
            SoChoXacNhan = countDict.GetValueOrDefault(TrangThaiLichHen.ChoXacNhan),
            SoChoCheckIn = countDict.GetValueOrDefault(TrangThaiLichHen.DaXacNhan),
            SoDaCheckIn = countDict.GetValueOrDefault(TrangThaiLichHen.DaCheckIn),
            SoDangKham = countDict.GetValueOrDefault(TrangThaiLichHen.DangKham),
            SoHoanThanh = countDict.GetValueOrDefault(TrangThaiLichHen.HoanThanh),
            SoVangMat = countDict.GetValueOrDefault(TrangThaiLichHen.VangMat),
            SoThuTuCaoNhatCuaBacSi = maxSoThuTuCuaBacSi
        };
    }

    public async Task<Result> XacNhanAsync(
        int lichHenId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (lichHenId <= 0 || userId <= 0)
        {
            return Result.Fail("Thông tin xác nhận lịch hẹn không hợp lệ.");
        }

        var lichHen = await _unitOfWork.LichHens.Query()
            .Include(lh => lh.Patient)
            .Include(lh => lh.Doctor)
            .FirstOrDefaultAsync(lh => lh.Id == lichHenId, cancellationToken);

        if (lichHen is null)
        {
            return Result.Fail("Không tìm thấy lịch hẹn.");
        }

        var trangThaiCu = lichHen.TrangThai;
        var transition = lichHen.ChuyenTrangThai(TrangThaiLichHen.DaXacNhan);
        if (!transition.Success || trangThaiCu != TrangThaiLichHen.ChoXacNhan)
        {
            return Result.Fail(
                $"Lịch hẹn đã được xử lý (trạng thái hiện tại: {EnumDisplayHelper.TenTrangThaiLichHen(trangThaiCu)}).");
        }

        var now = DateTime.Now;
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            _unitOfWork.LichHens.Update(lichHen);

            await _unitOfWork.Repository<LichSuLichHen>().AddAsync(new LichSuLichHen
            {
                LichHenId = lichHen.Id,
                TrangThaiCu = trangThaiCu,
                TrangThaiMoi = TrangThaiLichHen.DaXacNhan,
                NguoiThayDoiId = userId,
                GhiChu = "Lễ tân xác nhận lịch hẹn",
                ThoiGian = now
            }, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (lichHen.Patient.UserId.HasValue)
            {
                await _thongBaoService.TaoThongBaoAsync(
                    lichHen.Patient.UserId.Value,
                    $"Lịch hẹn đã được xác nhận ({lichHen.MaLichHen})",
                    $"Lịch hẹn khám với BS. {lichHen.Doctor.FullName} lúc {lichHen.GioBatDau:HH:mm} - {lichHen.GioKetThuc:HH:mm} " +
                    $"ngày {lichHen.NgayHen:dd/MM/yyyy} đã được xác nhận. Vui lòng đến đúng giờ để làm thủ tục check-in.",
                    LoaiThongBao.XacNhan,
                    lichHen.Id,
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

    public async Task<Result> TuChoiAsync(
        int lichHenId,
        int userId,
        string lyDo,
        CancellationToken cancellationToken = default)
    {
        if (lichHenId <= 0 || userId <= 0)
        {
            return Result.Fail("Thông tin từ chối lịch hẹn không hợp lệ.");
        }

        var lyDoTuChoi = BusinessValidationHelper.TrimOrNull(lyDo);
        if (string.IsNullOrWhiteSpace(lyDoTuChoi))
        {
            return Result.Fail("Vui lòng nhập lý do từ chối lịch hẹn.");
        }

        if (lyDoTuChoi.Length > 300)
        {
            return Result.Fail("Lý do từ chối không được vượt quá 300 ký tự.");
        }

        var lichHen = await _unitOfWork.LichHens.Query()
            .Include(lh => lh.Patient)
            .Include(lh => lh.Doctor)
            .FirstOrDefaultAsync(lh => lh.Id == lichHenId, cancellationToken);

        if (lichHen is null)
        {
            return Result.Fail("Không tìm thấy lịch hẹn.");
        }

        var trangThaiCu = lichHen.TrangThai;
        if (trangThaiCu != TrangThaiLichHen.ChoXacNhan)
        {
            lichHen.ChuyenTrangThai(TrangThaiLichHen.DaHuy);
            return Result.Fail(
                $"Lịch hẹn đã được xử lý (trạng thái hiện tại: {EnumDisplayHelper.TenTrangThaiLichHen(trangThaiCu)}).");
        }

        var transition = lichHen.ChuyenTrangThai(TrangThaiLichHen.DaHuy);
        if (!transition.Success)
        {
            return Result.Fail(transition.Error!);
        }

        lichHen.LyDoHuy = lyDoTuChoi;

        var now = DateTime.Now;
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            _unitOfWork.LichHens.Update(lichHen);

            await _unitOfWork.Repository<LichSuLichHen>().AddAsync(new LichSuLichHen
            {
                LichHenId = lichHen.Id,
                TrangThaiCu = trangThaiCu,
                TrangThaiMoi = TrangThaiLichHen.DaHuy,
                NguoiThayDoiId = userId,
                GhiChu = CatChuoi($"Lễ tân từ chối lịch hẹn: {lyDoTuChoi}", 300),
                ThoiGian = now
            }, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (lichHen.Patient.UserId.HasValue)
            {
                await _thongBaoService.TaoThongBaoAsync(
                    lichHen.Patient.UserId.Value,
                    $"Lịch hẹn bị từ chối ({lichHen.MaLichHen})",
                    $"Lịch hẹn khám với BS. {lichHen.Doctor.FullName} lúc {lichHen.GioBatDau:HH:mm} " +
                    $"ngày {lichHen.NgayHen:dd/MM/yyyy} đã bị từ chối. Lý do: {lyDoTuChoi}.",
                    LoaiThongBao.Huy,
                    lichHen.Id,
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

    public async Task<Result<int>> CheckInAsync(
        int lichHenId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (lichHenId <= 0 || userId <= 0)
        {
            return Result<int>.Fail("Thông tin check-in không hợp lệ.");
        }

        var lichHen = await _unitOfWork.LichHens.Query()
            .Include(lh => lh.Patient)
            .Include(lh => lh.Doctor)
            .FirstOrDefaultAsync(lh => lh.Id == lichHenId, cancellationToken);

        if (lichHen is null)
        {
            return Result<int>.Fail("Không tìm thấy lịch hẹn.");
        }

        var trangThaiCu = lichHen.TrangThai;
        if (trangThaiCu != TrangThaiLichHen.DaXacNhan)
        {
            lichHen.ChuyenTrangThai(TrangThaiLichHen.DaCheckIn);
            return Result<int>.Fail(
                $"Lịch hẹn đã được xử lý hoặc chưa sẵn sàng check-in (trạng thái hiện tại: {EnumDisplayHelper.TenTrangThaiLichHen(trangThaiCu)}).");
        }

        var now = DateTime.Now;
        var today = DateOnly.FromDateTime(now);
        if (lichHen.NgayHen != today)
        {
            return Result<int>.Fail($"Chỉ có thể check-in lịch hẹn trong ngày hôm nay ({today:dd/MM/yyyy}).");
        }

        var transition = lichHen.ChuyenTrangThai(TrangThaiLichHen.DaCheckIn);
        if (!transition.Success)
        {
            return Result<int>.Fail(transition.Error!);
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var maxSoThuTu = await _unitOfWork.LichHens.Query()
                .Where(lh =>
                    lh.DoctorId == lichHen.DoctorId &&
                    lh.NgayHen == lichHen.NgayHen &&
                    lh.SoThuTu.HasValue)
                .MaxAsync(lh => (int?)lh.SoThuTu, cancellationToken) ?? 0;

            var soThuTu = maxSoThuTu + 1;
            lichHen.SoThuTu = soThuTu;

            _unitOfWork.LichHens.Update(lichHen);

            await _unitOfWork.Repository<LichSuLichHen>().AddAsync(new LichSuLichHen
            {
                LichHenId = lichHen.Id,
                TrangThaiCu = trangThaiCu,
                TrangThaiMoi = TrangThaiLichHen.DaCheckIn,
                NguoiThayDoiId = userId,
                GhiChu = $"Check-in tại quầy, cấp số thứ tự #{soThuTu}",
                ThoiGian = now
            }, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (lichHen.Patient.UserId.HasValue)
            {
                await _thongBaoService.TaoThongBaoAsync(
                    lichHen.Patient.UserId.Value,
                    $"Check-in thành công - STT #{soThuTu} ({lichHen.MaLichHen})",
                    $"Bạn đã check-in thành công cho lịch khám BS. {lichHen.Doctor.FullName} " +
                    $"({lichHen.GioBatDau:HH:mm} ngày {lichHen.NgayHen:dd/MM/yyyy}). Số thứ tự của bạn là #{soThuTu}.",
                    LoaiThongBao.XacNhan,
                    lichHen.Id,
                    cancellationToken);
            }

            if (lichHen.Doctor.UserId > 0)
            {
                await _thongBaoService.TaoThongBaoAsync(
                    lichHen.Doctor.UserId,
                    $"Bệnh nhân đã check-in - STT #{soThuTu}",
                    $"Bệnh nhân {lichHen.Patient.FullName} ({lichHen.Patient.PatientCode}) đã check-in " +
                    $"khung giờ {lichHen.GioBatDau:HH:mm} ngày {lichHen.NgayHen:dd/MM/yyyy}.",
                    LoaiThongBao.HeThong,
                    lichHen.Id,
                    cancellationToken);
            }

            await _unitOfWork.CommitAsync(cancellationToken);
            return Result<int>.Ok(soThuTu);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result> DanhDauVangMatAsync(
        int lichHenId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (lichHenId <= 0 || userId <= 0)
        {
            return Result.Fail("Thông tin lịch hẹn không hợp lệ.");
        }

        var lichHen = await _unitOfWork.LichHens.Query()
            .Include(lh => lh.Patient)
            .Include(lh => lh.Doctor)
            .FirstOrDefaultAsync(lh => lh.Id == lichHenId, cancellationToken);

        if (lichHen is null)
        {
            return Result.Fail("Không tìm thấy lịch hẹn.");
        }

        var trangThaiCu = lichHen.TrangThai;
        if (trangThaiCu != TrangThaiLichHen.DaXacNhan)
        {
            lichHen.ChuyenTrangThai(TrangThaiLichHen.VangMat);
            return Result.Fail(
                $"Lịch hẹn đã được xử lý (trạng thái hiện tại: {EnumDisplayHelper.TenTrangThaiLichHen(trangThaiCu)}).");
        }

        var now = DateTime.Now;
        var thoiGianBatDau = lichHen.NgayHen.ToDateTime(lichHen.GioBatDau);
        if (thoiGianBatDau > now)
        {
            return Result.Fail("Chỉ có thể đánh dấu vắng mặt sau khi đã qua giờ bắt đầu khám.");
        }

        var transition = lichHen.ChuyenTrangThai(TrangThaiLichHen.VangMat);
        if (!transition.Success)
        {
            return Result.Fail(transition.Error!);
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            _unitOfWork.LichHens.Update(lichHen);

            await _unitOfWork.Repository<LichSuLichHen>().AddAsync(new LichSuLichHen
            {
                LichHenId = lichHen.Id,
                TrangThaiCu = trangThaiCu,
                TrangThaiMoi = TrangThaiLichHen.VangMat,
                NguoiThayDoiId = userId,
                GhiChu = "Lễ tân đánh dấu bệnh nhân vắng mặt",
                ThoiGian = now
            }, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (lichHen.Patient.UserId.HasValue)
            {
                await _thongBaoService.TaoThongBaoAsync(
                    lichHen.Patient.UserId.Value,
                    $"Lịch hẹn được đánh dấu vắng mặt ({lichHen.MaLichHen})",
                    $"Lịch hẹn khám với BS. {lichHen.Doctor.FullName} lúc {lichHen.GioBatDau:HH:mm} " +
                    $"ngày {lichHen.NgayHen:dd/MM/yyyy} đã được ghi nhận là vắng mặt.",
                    LoaiThongBao.Huy,
                    lichHen.Id,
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

    public async Task<Result<KetQuaDatLichTrucTiepDto>> DatLichTrucTiepAsync(
        DatLichTrucTiepDto dto,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (dto is null || userId <= 0)
        {
            return Result<KetQuaDatLichTrucTiepDto>.Fail("Thông tin tạo lịch trực tiếp không hợp lệ.");
        }

        var lyDoKham = BusinessValidationHelper.TrimOrNull(dto.LyDoKham);
        if (lyDoKham is not null && lyDoKham.Length > 500)
        {
            return Result<KetQuaDatLichTrucTiepDto>.Fail("Lý do khám không được vượt quá 500 ký tự.");
        }

        var now = DateTime.Now;
        var today = DateOnly.FromDateTime(now);
        if (dto.CheckInNgay && dto.NgayHen != today)
        {
            return Result<KetQuaDatLichTrucTiepDto>.Fail(
                $"Chỉ có thể check-in ngay đối với lịch hẹn trong ngày hôm nay ({today:dd/MM/yyyy}).");
        }

        Patient? existingPatient = null;
        PatientProfileHelper.ValidatedPatientFields? newPatientFields = null;

        if (dto.PatientId is > 0)
        {
            existingPatient = await _unitOfWork.Repository<Patient>().Query()
                .Include(p => p.HoSoBenhAn)
                .FirstOrDefaultAsync(p => p.Id == dto.PatientId.Value, cancellationToken);

            if (existingPatient is null)
            {
                return Result<KetQuaDatLichTrucTiepDto>.Fail("Không tìm thấy bệnh nhân đã chọn.");
            }
        }
        else
        {
            var patientValidation = PatientProfileHelper.KiemTraThongTinBenhNhan(
                dto.FullName,
                dto.DateOfBirth,
                dto.Phone,
                dto.Email,
                dto.Address,
                dto.IdentityNumber,
                out newPatientFields);

            if (!patientValidation.Success)
            {
                return Result<KetQuaDatLichTrucTiepDto>.Fail(patientValidation.Error!);
            }

            if (newPatientFields.IdentityNumber is not null)
            {
                var duplicateIdentity = await _unitOfWork.Repository<Patient>().Query()
                    .AsNoTracking()
                    .AnyAsync(p => p.IdentityNumber == newPatientFields.IdentityNumber, cancellationToken);

                if (duplicateIdentity)
                {
                    return Result<KetQuaDatLichTrucTiepDto>.Fail(
                        "Số CCCD/CMND này đã tồn tại trên hệ thống. Vui lòng tìm và chọn bệnh nhân có sẵn.");
                }
            }
        }

        var slotValidation = await XacThucKhungGioDatAsync(
            existingPatient?.Id ?? 0,
            dto.DoctorId,
            dto.LichLamViecId,
            dto.NgayHen,
            dto.GioBatDau,
            excludeLichHenId: null,
            cancellationToken,
            isSelfBooking: false);

        if (!slotValidation.Success || slotValidation.Data is null)
        {
            return Result<KetQuaDatLichTrucTiepDto>.Fail(slotValidation.Error ?? "Khung giờ không hợp lệ.");
        }

        var validatedSlot = slotValidation.Data;

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var patient = existingPatient;
            if (patient is null)
            {
                patient = PatientProfileHelper.TaoBenhNhanMoi(newPatientFields!, dto.Gender, now);
                await _unitOfWork.Repository<Patient>().AddAsync(patient, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                patient.PatientCode = $"BN{patient.Id:D6}";
                _unitOfWork.Repository<Patient>().Update(patient);
            }

            if (patient.HoSoBenhAn is null)
            {
                var hoSo = PatientProfileHelper.TaoHoSoBenhAnMoi(patient, now);
                await _unitOfWork.Repository<HoSoBenhAn>().AddAsync(hoSo, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                hoSo.MaHoSo = $"HS{hoSo.Id:D6}";
                _unitOfWork.Repository<HoSoBenhAn>().Update(hoSo);
            }

            var lichHen = new LichHen
            {
                MaLichHen = BusinessValidationHelper.TaoMaTam("LH"),
                PatientId = patient.Id,
                DoctorId = validatedSlot.DoctorId,
                LichLamViecId = validatedSlot.LichLamViecId,
                NgayHen = dto.NgayHen,
                GioBatDau = validatedSlot.GioBatDau,
                GioKetThuc = validatedSlot.GioKetThuc,
                LyDoKham = lyDoKham,
                HinhThucDat = HinhThucDat.TrucTiep,
                TrangThai = TrangThaiLichHen.DaXacNhan,
                NguoiTaoId = userId,
                NgayTao = now
            };

            await _unitOfWork.LichHens.AddAsync(lichHen, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            lichHen.MaLichHen = $"LH{lichHen.Id:D6}";

            await _unitOfWork.Repository<LichSuLichHen>().AddAsync(new LichSuLichHen
            {
                LichHenId = lichHen.Id,
                TrangThaiCu = null,
                TrangThaiMoi = TrangThaiLichHen.DaXacNhan,
                NguoiThayDoiId = userId,
                GhiChu = "Lễ tân tạo lịch hẹn trực tiếp tại quầy",
                ThoiGian = now
            }, cancellationToken);

            int? soThuTu = null;
            if (dto.CheckInNgay)
            {
                var checkInTransition = lichHen.ChuyenTrangThai(TrangThaiLichHen.DaCheckIn);
                if (!checkInTransition.Success)
                {
                    await _unitOfWork.RollbackAsync(cancellationToken);
                    return Result<KetQuaDatLichTrucTiepDto>.Fail(checkInTransition.Error!);
                }

                var maxSoThuTu = await _unitOfWork.LichHens.Query()
                    .Where(lh =>
                        lh.DoctorId == lichHen.DoctorId &&
                        lh.NgayHen == lichHen.NgayHen &&
                        lh.SoThuTu.HasValue)
                    .MaxAsync(lh => (int?)lh.SoThuTu, cancellationToken) ?? 0;

                soThuTu = maxSoThuTu + 1;
                lichHen.SoThuTu = soThuTu;

                await _unitOfWork.Repository<LichSuLichHen>().AddAsync(new LichSuLichHen
                {
                    LichHenId = lichHen.Id,
                    TrangThaiCu = TrangThaiLichHen.DaXacNhan,
                    TrangThaiMoi = TrangThaiLichHen.DaCheckIn,
                    NguoiThayDoiId = userId,
                    GhiChu = $"Check-in ngay tại quầy, cấp số thứ tự #{soThuTu}",
                    ThoiGian = now
                }, cancellationToken);
            }

            _unitOfWork.LichHens.Update(lichHen);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (patient.UserId.HasValue)
            {
                var title = soThuTu.HasValue
                    ? $"Đặt lịch trực tiếp & check-in STT #{soThuTu} ({lichHen.MaLichHen})"
                    : $"Lịch hẹn trực tiếp đã được tạo ({lichHen.MaLichHen})";

                var body = soThuTu.HasValue
                    ? $"Lễ tân đã tạo lịch hẹn và check-in cho bạn với BS. {validatedSlot.DoctorName} " +
                      $"({validatedSlot.GioBatDau:HH:mm} - {validatedSlot.GioKetThuc:HH:mm} ngày {dto.NgayHen:dd/MM/yyyy}). Số thứ tự của bạn là #{soThuTu}."
                    : $"Lễ tân đã tạo lịch hẹn cho bạn với BS. {validatedSlot.DoctorName} " +
                      $"({validatedSlot.GioBatDau:HH:mm} - {validatedSlot.GioKetThuc:HH:mm} ngày {dto.NgayHen:dd/MM/yyyy}).";

                await _thongBaoService.TaoThongBaoAsync(
                    patient.UserId.Value,
                    title,
                    body,
                    LoaiThongBao.XacNhan,
                    lichHen.Id,
                    cancellationToken);
            }

            if (soThuTu.HasValue && validatedSlot.DoctorUserId > 0)
            {
                await _thongBaoService.TaoThongBaoAsync(
                    validatedSlot.DoctorUserId,
                    $"Bệnh nhân đã check-in - STT #{soThuTu}",
                    $"Bệnh nhân {patient.FullName} ({patient.PatientCode}) đã đăng ký trực tiếp và check-in " +
                    $"khung giờ {validatedSlot.GioBatDau:HH:mm} ngày {dto.NgayHen:dd/MM/yyyy}.",
                    LoaiThongBao.HeThong,
                    lichHen.Id,
                    cancellationToken);
            }

            await _unitOfWork.CommitAsync(cancellationToken);

            return Result<KetQuaDatLichTrucTiepDto>.Ok(new KetQuaDatLichTrucTiepDto
            {
                LichHenId = lichHen.Id,
                MaLichHen = lichHen.MaLichHen,
                PatientId = patient.Id,
                PatientCode = patient.PatientCode,
                PatientName = patient.FullName,
                TrangThai = lichHen.TrangThai,
                SoThuTu = lichHen.SoThuTu
            });
        }
        catch (DbUpdateException ex) when (BusinessValidationHelper.IsUniqueConstraintViolation(ex))
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            return Result<KetQuaDatLichTrucTiepDto>.Fail(LoiTrungKhungGio);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static IQueryable<LichHen> ApDungBoLocLeTan(
        IQueryable<LichHen> query,
        DateOnly? ngayHen,
        int? doctorId,
        string? tuKhoa)
    {
        if (ngayHen.HasValue)
        {
            query = query.Where(lh => lh.NgayHen == ngayHen.Value);
        }

        if (doctorId is > 0)
        {
            query = query.Where(lh => lh.DoctorId == doctorId.Value);
        }

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var keyword = tuKhoa.Trim();
            query = query.Where(lh =>
                lh.MaLichHen.Contains(keyword) ||
                lh.Patient.FullName.Contains(keyword) ||
                lh.Patient.PatientCode.Contains(keyword) ||
                (lh.Patient.Phone != null && lh.Patient.Phone.Contains(keyword)) ||
                (lh.Patient.IdentityNumber != null && lh.Patient.IdentityNumber.Contains(keyword)));
        }

        return query;
    }

    private async Task<List<LichHenLeTanDto>> DocTrangLichHenLeTanAsync(
        IOrderedQueryable<LichHen> orderedQuery,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var rawItems = await orderedQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(lh => new
            {
                lh.Id,
                lh.MaLichHen,
                lh.PatientId,
                PatientCode = lh.Patient.PatientCode,
                PatientName = lh.Patient.FullName,
                PatientPhone = lh.Patient.Phone,
                PatientIdentityNumber = lh.Patient.IdentityNumber,
                lh.DoctorId,
                DoctorName = lh.Doctor.FullName,
                DoctorDegree = lh.Doctor.Degree,
                SpecialtyName = lh.Doctor.Specialty.Name,
                TenCa = lh.LichLamViec.CaLamViec.TenCa,
                lh.NgayHen,
                lh.GioBatDau,
                lh.GioKetThuc,
                lh.LyDoKham,
                lh.LyDoHuy,
                lh.HinhThucDat,
                lh.TrangThai,
                lh.SoThuTu,
                lh.NgayTao
            })
            .ToListAsync(cancellationToken);

        var now = DateTime.Now;
        var today = DateOnly.FromDateTime(now);

        return rawItems.Select(x =>
        {
            var (coTheXacNhan, coTheTuChoi, coTheCheckIn, coTheDanhDauVangMat) =
                TinhQuyenThaoTacLeTan(x.TrangThai, x.NgayHen, x.GioBatDau, today, now);

            return new LichHenLeTanDto
            {
                Id = x.Id,
                MaLichHen = x.MaLichHen,
                PatientId = x.PatientId,
                PatientCode = x.PatientCode,
                PatientName = x.PatientName,
                PatientPhone = x.PatientPhone,
                PatientIdentityNumber = x.PatientIdentityNumber,
                DoctorId = x.DoctorId,
                DoctorName = x.DoctorName,
                DoctorDegree = x.DoctorDegree,
                SpecialtyName = x.SpecialtyName,
                TenCa = x.TenCa,
                NgayHen = x.NgayHen,
                GioBatDau = x.GioBatDau,
                GioKetThuc = x.GioKetThuc,
                LyDoKham = x.LyDoKham,
                LyDoHuy = x.LyDoHuy,
                HinhThucDat = x.HinhThucDat,
                TrangThai = x.TrangThai,
                SoThuTu = x.SoThuTu,
                NgayTao = x.NgayTao,
                CoTheXacNhan = coTheXacNhan,
                CoTheTuChoi = coTheTuChoi,
                CoTheCheckIn = coTheCheckIn,
                CoTheDanhDauVangMat = coTheDanhDauVangMat
            };
        }).ToList();
    }

    private static (bool CoTheXacNhan, bool CoTheTuChoi, bool CoTheCheckIn, bool CoTheDanhDauVangMat)
        TinhQuyenThaoTacLeTan(
            TrangThaiLichHen trangThai,
            DateOnly ngayHen,
            TimeOnly gioBatDau,
            DateOnly today,
            DateTime now)
    {
        var coTheXacNhan = trangThai == TrangThaiLichHen.ChoXacNhan;
        var coTheTuChoi = trangThai == TrangThaiLichHen.ChoXacNhan;
        var coTheCheckIn = trangThai == TrangThaiLichHen.DaXacNhan && ngayHen == today;
        var coTheDanhDauVangMat = trangThai == TrangThaiLichHen.DaXacNhan && ngayHen.ToDateTime(gioBatDau) <= now;
        return (coTheXacNhan, coTheTuChoi, coTheCheckIn, coTheDanhDauVangMat);
    }

    private async Task<BenhNhanTomTatDatLichDto?> LayBenhNhanTheoUserIdAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        if (userId <= 0)
        {
            return null;
        }

        return await _unitOfWork.Repository<Patient>().Query()
            .AsNoTracking()
            .Where(p =>
                p.UserId == userId &&
                p.User != null &&
                p.User.IsActive &&
                p.User.Role.Name == RoleNames.Patient)
            .Select(p => new BenhNhanTomTatDatLichDto
            {
                PatientId = p.Id,
                PatientCode = p.PatientCode,
                FullName = p.FullName,
                Phone = p.Phone,
                Email = p.Email ?? p.User!.Email
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    private async Task<Result<ValidatedBookingSlot>> XacThucKhungGioDatAsync(
        int patientId,
        int doctorId,
        int lichLamViecId,
        DateOnly ngayHen,
        TimeOnly gioBatDau,
        int? excludeLichHenId,
        CancellationToken cancellationToken,
        bool isSelfBooking = true)
    {
        var now = DateTime.Now;
        var today = DateOnly.FromDateTime(now);
        var nowTime = TimeOnly.FromDateTime(now);

        if (doctorId <= 0)
        {
            return Result<ValidatedBookingSlot>.Fail("Vui lòng chọn bác sĩ khám.");
        }

        if (ngayHen < today)
        {
            return Result<ValidatedBookingSlot>.Fail("Không thể đặt lịch khám cho ngày trong quá khứ.");
        }

        var doctorInfo = await _unitOfWork.Repository<Doctor>().Query()
            .AsNoTracking()
            .Where(d => d.Id == doctorId && d.IsActive && d.User.IsActive && d.Specialty.IsActive)
            .Select(d => new
            {
                d.Id,
                d.UserId,
                d.FullName,
                SpecialtyName = d.Specialty.Name
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (doctorInfo is null)
        {
            return Result<ValidatedBookingSlot>.Fail("Bác sĩ đã chọn hiện không còn tiếp nhận đặt lịch.");
        }

        // 1. Khung giờ phải thuộc một LichLamViec còn hiệu lực của bác sĩ trong ngày
        var activeSchedules = await LayCaLamViecHoatDongAsync(doctorId, ngayHen, cancellationToken);
        if (activeSchedules.Count == 0)
        {
            return Result<ValidatedBookingSlot>.Fail("Bác sĩ không có lịch làm việc vào ngày đã chọn.");
        }

        var orderedSchedules = lichLamViecId > 0
            ? activeSchedules.OrderByDescending(s => s.Id == lichLamViecId).ToList()
            : activeSchedules;

        LichLamViecSnapshot? matchedSchedule = null;
        KhungGioTrongDto? matchedSlot = null;

        foreach (var schedule in orderedSchedules)
        {
            var generatedSlot = TaoDanhSachKhungGioChoCa(schedule)
                .FirstOrDefault(s => s.GioBatDau == gioBatDau);

            if (generatedSlot is not null)
            {
                matchedSchedule = schedule;
                matchedSlot = generatedSlot;
                break;
            }
        }

        if (matchedSchedule is null || matchedSlot is null)
        {
            return Result<ValidatedBookingSlot>.Fail("Khung giờ đã chọn không thuộc lịch làm việc của bác sĩ.");
        }

        if (ngayHen == today && matchedSlot.GioBatDau <= nowTime)
        {
            return Result<ValidatedBookingSlot>.Fail("Không thể đặt khung giờ đã qua trong ngày hôm nay.");
        }

        var doctorAppointmentsQuery = _unitOfWork.LichHens.Query()
            .AsNoTracking()
            .Where(lh =>
                lh.DoctorId == doctorId &&
                lh.NgayHen == ngayHen &&
                lh.TrangThai < TrangThaiLichHen.DaHuy);

        if (excludeLichHenId.HasValue)
        {
            var excludedId = excludeLichHenId.Value;
            doctorAppointmentsQuery = doctorAppointmentsQuery.Where(lh => lh.Id != excludedId);
        }

        var doctorAppointments = await doctorAppointmentsQuery
            .Select(lh => new AppointmentSlotSnapshot(lh.LichLamViecId, lh.GioBatDau, lh.GioKetThuc))
            .ToListAsync(cancellationToken);

        var activeCountInShift = doctorAppointments.Count(lh => lh.LichLamViecId == matchedSchedule.Id);
        if (activeCountInShift >= matchedSchedule.SoBenhNhanToiDa)
        {
            return Result<ValidatedBookingSlot>.Fail("Ca làm việc đã chọn đã đủ số lượng bệnh nhân tối đa.");
        }

        // 2. Khung giờ chưa có người đặt
        var exactSlotTaken = await _unitOfWork.LichHens.ExistsAsync(
            doctorId,
            ngayHen,
            matchedSlot.GioBatDau,
            cancellationToken);

        var hasDoctorOverlap = doctorAppointments.Any(lh =>
            lh.GioBatDau < matchedSlot.GioKetThuc && lh.GioKetThuc > matchedSlot.GioBatDau);

        if (exactSlotTaken || hasDoctorOverlap)
        {
            return Result<ValidatedBookingSlot>.Fail(LoiTrungKhungGio);
        }

        // 3. Bệnh nhân không bị trùng giờ với lịch hẹn khác đang hoạt động
        if (patientId > 0)
        {
            var hasPatientExactClash = await _unitOfWork.LichHens.CoTrungGioAsync(
                patientId,
                ngayHen,
                matchedSlot.GioBatDau,
                excludeLichHenId,
                cancellationToken);

            if (hasPatientExactClash)
            {
                return Result<ValidatedBookingSlot>.Fail(isSelfBooking
                    ? "Bạn đã có một lịch hẹn khác vào khung giờ này."
                    : "Bệnh nhân đã có một lịch hẹn khác vào khung giờ này.");
            }

            var patientOverlapQuery = _unitOfWork.LichHens.Query()
                .AsNoTracking()
                .Where(lh =>
                    lh.PatientId == patientId &&
                    lh.NgayHen == ngayHen &&
                    lh.TrangThai < TrangThaiLichHen.DaHuy &&
                    lh.GioBatDau < matchedSlot.GioKetThuc &&
                    lh.GioKetThuc > matchedSlot.GioBatDau);

            if (excludeLichHenId.HasValue)
            {
                var excludedId = excludeLichHenId.Value;
                patientOverlapQuery = patientOverlapQuery.Where(lh => lh.Id != excludedId);
            }

            if (await patientOverlapQuery.AnyAsync(cancellationToken))
            {
                return Result<ValidatedBookingSlot>.Fail(isSelfBooking
                    ? "Bạn đã có một lịch hẹn khác trùng khoảng thời gian này."
                    : "Bệnh nhân đã có một lịch hẹn khác trùng khoảng thời gian này.");
            }
        }

        return Result<ValidatedBookingSlot>.Ok(new ValidatedBookingSlot(
            doctorInfo.Id,
            doctorInfo.UserId,
            doctorInfo.FullName,
            doctorInfo.SpecialtyName,
            matchedSchedule.Id,
            matchedSlot.GioBatDau,
            matchedSlot.GioKetThuc));
    }

    private async Task<IReadOnlyList<LichLamViecSnapshot>> LayCaLamViecHoatDongAsync(
        int doctorId,
        DateOnly ngay,
        CancellationToken cancellationToken)
    {
        return await _unitOfWork.Repository<LichLamViec>().Query()
            .AsNoTracking()
            .Where(llv =>
                llv.DoctorId == doctorId &&
                llv.ConHieuLuc &&
                llv.NgayLam == ngay)
            .OrderBy(llv => llv.CaLamViec.GioBatDau)
            .Select(llv => new LichLamViecSnapshot(
                llv.Id,
                llv.CaLamViecId,
                llv.SoBenhNhanToiDa,
                llv.CaLamViec.TenCa,
                llv.CaLamViec.GioBatDau,
                llv.CaLamViec.GioKetThuc,
                llv.CaLamViec.ThoiLuongKhungGio))
            .ToListAsync(cancellationToken);
    }

    private async Task ThongBaoLeTanAsync(
        string tieuDe,
        string noiDung,
        LoaiThongBao loai,
        int lichHenId,
        CancellationToken cancellationToken)
    {
        var receptionistUserIds = await _unitOfWork.Repository<User>().Query()
            .AsNoTracking()
            .Where(u =>
                u.IsActive &&
                u.Role.Name == RoleNames.Receptionist &&
                (u.Staff == null || u.Staff.IsActive))
            .Select(u => u.Id)
            .ToListAsync(cancellationToken);

        foreach (var receptionistUserId in receptionistUserIds)
        {
            await _thongBaoService.TaoThongBaoAsync(
                receptionistUserId,
                tieuDe,
                noiDung,
                loai,
                lichHenId,
                cancellationToken);
        }
    }

    private static IEnumerable<KhungGioTrongDto> TaoDanhSachKhungGioChoCa(LichLamViecSnapshot schedule)
    {
        if (schedule.ThoiLuongKhungGio <= 0 || schedule.SoBenhNhanToiDa <= 0)
        {
            yield break;
        }

        var slotDuration = TimeSpan.FromMinutes(schedule.ThoiLuongKhungGio);
        var cursor = schedule.GioBatDau.ToTimeSpan();
        var shiftEnd = schedule.GioKetThuc.ToTimeSpan();

        while (cursor + slotDuration <= shiftEnd)
        {
            var slotStart = TimeOnly.FromTimeSpan(cursor);
            var slotEnd = TimeOnly.FromTimeSpan(cursor + slotDuration);
            cursor += slotDuration;

            yield return new KhungGioTrongDto
            {
                LichLamViecId = schedule.Id,
                CaLamViecId = schedule.CaLamViecId,
                TenCa = schedule.TenCa,
                GioBatDau = slotStart,
                GioKetThuc = slotEnd
            };
        }
    }

    private static bool KiemTraCoTheHuy(
        TrangThaiLichHen trangThai,
        DateOnly ngayHen,
        TimeOnly gioBatDau,
        DateTime now)
    {
        if (trangThai is not (TrangThaiLichHen.ChoXacNhan or TrangThaiLichHen.DaXacNhan))
        {
            return false;
        }

        var thoiGianHen = ngayHen.ToDateTime(gioBatDau);
        return thoiGianHen - now >= TimeSpan.FromHours(QuyDinh.GioHuyToiThieu);
    }

    private static string CatChuoi(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];

    private sealed record LichLamViecSnapshot(
        int Id,
        int CaLamViecId,
        int SoBenhNhanToiDa,
        string TenCa,
        TimeOnly GioBatDau,
        TimeOnly GioKetThuc,
        int ThoiLuongKhungGio);

    private sealed record AppointmentSlotSnapshot(
        int LichLamViecId,
        TimeOnly GioBatDau,
        TimeOnly GioKetThuc);

    private sealed record ValidatedBookingSlot(
        int DoctorId,
        int DoctorUserId,
        string DoctorName,
        string SpecialtyName,
        int LichLamViecId,
        TimeOnly GioBatDau,
        TimeOnly GioKetThuc);
}
