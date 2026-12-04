using Microsoft.EntityFrameworkCore;
using PhongKham.Business.DTOs.LichLamViec;
using PhongKham.Business.Helpers;
using PhongKham.Common.Constants;
using PhongKham.Common.Enums;
using PhongKham.Common.Results;
using PhongKham.Data.Entities;
using PhongKham.Data.Repositories;

namespace PhongKham.Business.Services;

public class LichLamViecService : ILichLamViecService
{
    private const int SoBenhNhanToiDaNhoNhat = 1;
    private const int SoBenhNhanToiDaLonNhat = 100;

    private readonly IUnitOfWork _unitOfWork;

    public LichLamViecService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<LichLamViecTuanAdminDto> LayLichTuanAdminAsync(
        DateOnly ngayTrongTuan,
        int? doctorId = null,
        CancellationToken cancellationToken = default)
    {
        var (tuNgay, denNgay) = TinhKhoangTuan(ngayTrongTuan);

        var query = _unitOfWork.Repository<LichLamViec>().Query()
            .AsNoTracking()
            .Where(llv => llv.NgayLam >= tuNgay && llv.NgayLam <= denNgay);

        if (doctorId.HasValue && doctorId.Value > 0)
        {
            var selectedDoctorId = doctorId.Value;
            query = query.Where(llv => llv.DoctorId == selectedDoctorId);
        }

        var items = await query
            .OrderBy(llv => llv.NgayLam)
            .ThenBy(llv => llv.CaLamViec.GioBatDau)
            .ThenBy(llv => llv.Doctor.FullName)
            .Select(llv => new LichLamViecItemDto
            {
                Id = llv.Id,
                DoctorId = llv.DoctorId,
                DoctorName = llv.Doctor.FullName,
                SpecialtyName = llv.Doctor.Specialty.Name,
                CaLamViecId = llv.CaLamViecId,
                TenCa = llv.CaLamViec.TenCa,
                GioBatDau = llv.CaLamViec.GioBatDau,
                GioKetThuc = llv.CaLamViec.GioKetThuc,
                ThoiLuongKhungGio = llv.CaLamViec.ThoiLuongKhungGio,
                NgayLam = llv.NgayLam,
                SoBenhNhanToiDa = llv.SoBenhNhanToiDa,
                ConHieuLuc = llv.ConHieuLuc,
                GhiChu = llv.GhiChu,
                SoLichHenHoatDong = llv.LichHens.Count(lh => lh.TrangThai < TrangThaiLichHen.DaHuy),
                SoLichHenCanXuLy = llv.LichHens.Count(lh =>
                    lh.TrangThai == TrangThaiLichHen.ChoXacNhan ||
                    lh.TrangThai == TrangThaiLichHen.DaXacNhan ||
                    lh.TrangThai == TrangThaiLichHen.DaCheckIn)
            })
            .ToListAsync(cancellationToken);

        return new LichLamViecTuanAdminDto
        {
            TuNgay = tuNgay,
            DenNgay = denNgay,
            DoctorId = doctorId is > 0 ? doctorId : null,
            DanhSach = items
        };
    }

    public async Task<Result<LichLamViecTuanBacSiDto>> LayLichTuanCuaBacSiAsync(
        int userId,
        DateOnly ngayTrongTuan,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
        {
            return Result<LichLamViecTuanBacSiDto>.Fail("Không xác định được tài khoản bác sĩ.");
        }

        var doctor = await _unitOfWork.Repository<Doctor>().Query()
            .AsNoTracking()
            .Where(d => d.UserId == userId)
            .Select(d => new
            {
                d.Id,
                d.FullName,
                SpecialtyName = d.Specialty.Name
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (doctor is null)
        {
            return Result<LichLamViecTuanBacSiDto>.Fail("Không tìm thấy hồ sơ bác sĩ.");
        }

        var (tuNgay, denNgay) = TinhKhoangTuan(ngayTrongTuan);

        var items = await _unitOfWork.Repository<LichLamViec>().Query()
            .AsNoTracking()
            .Where(llv =>
                llv.DoctorId == doctor.Id &&
                llv.NgayLam >= tuNgay &&
                llv.NgayLam <= denNgay)
            .OrderBy(llv => llv.NgayLam)
            .ThenBy(llv => llv.CaLamViec.GioBatDau)
            .Select(llv => new LichLamViecItemDto
            {
                Id = llv.Id,
                DoctorId = llv.DoctorId,
                DoctorName = doctor.FullName,
                SpecialtyName = doctor.SpecialtyName,
                CaLamViecId = llv.CaLamViecId,
                TenCa = llv.CaLamViec.TenCa,
                GioBatDau = llv.CaLamViec.GioBatDau,
                GioKetThuc = llv.CaLamViec.GioKetThuc,
                ThoiLuongKhungGio = llv.CaLamViec.ThoiLuongKhungGio,
                NgayLam = llv.NgayLam,
                SoBenhNhanToiDa = llv.SoBenhNhanToiDa,
                ConHieuLuc = llv.ConHieuLuc,
                GhiChu = llv.GhiChu,
                SoLichHenHoatDong = llv.LichHens.Count(lh => lh.TrangThai < TrangThaiLichHen.DaHuy),
                SoLichHenCanXuLy = llv.LichHens.Count(lh =>
                    lh.TrangThai == TrangThaiLichHen.ChoXacNhan ||
                    lh.TrangThai == TrangThaiLichHen.DaXacNhan ||
                    lh.TrangThai == TrangThaiLichHen.DaCheckIn)
            })
            .ToListAsync(cancellationToken);

        return Result<LichLamViecTuanBacSiDto>.Ok(new LichLamViecTuanBacSiDto
        {
            DoctorId = doctor.Id,
            DoctorName = doctor.FullName,
            SpecialtyName = doctor.SpecialtyName,
            TuNgay = tuNgay,
            DenNgay = denNgay,
            DanhSach = items
        });
    }

    public async Task<IReadOnlyList<BacSiLuaChonDto>> LayDanhSachBacSiLuaChonAsync(
        bool chiHoatDong = false,
        CancellationToken cancellationToken = default)
    {
        var query = _unitOfWork.Repository<Doctor>().Query().AsNoTracking();

        if (chiHoatDong)
        {
            query = query.Where(d => d.IsActive && d.User.IsActive);
        }

        return await query
            .OrderByDescending(d => d.IsActive && d.User.IsActive)
            .ThenBy(d => d.FullName)
            .Select(d => new BacSiLuaChonDto
            {
                Id = d.Id,
                FullName = d.FullName,
                SpecialtyName = d.Specialty.Name,
                IsActive = d.IsActive && d.User.IsActive
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CaLamViecLuaChonDto>> LayDanhSachCaLamViecLuaChonAsync(
        CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.Repository<CaLamViec>().Query()
            .AsNoTracking()
            .OrderBy(c => c.GioBatDau)
            .ThenBy(c => c.TenCa)
            .Select(c => new CaLamViecLuaChonDto
            {
                Id = c.Id,
                TenCa = c.TenCa,
                GioBatDau = c.GioBatDau,
                GioKetThuc = c.GioKetThuc,
                ThoiLuongKhungGio = c.ThoiLuongKhungGio
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<Result<int>> TaoLichLamViecAsync(
        TaoLichLamViecDto dto,
        CancellationToken cancellationToken = default)
    {
        var baseValidation = KiemTraDuLieuChung(dto.DoctorId, dto.SoBenhNhanToiDa, dto.GhiChu, out var ghiChu);
        if (!baseValidation.Success)
        {
            return Result<int>.Fail(baseValidation.Error!);
        }

        if (dto.CaLamViecId <= 0)
        {
            return Result<int>.Fail("Vui lòng chọn ca làm việc.");
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        if (dto.NgayLam < today)
        {
            return Result<int>.Fail("Ngày làm việc phải từ hôm nay trở đi.");
        }

        var doctorValidation = await KiemTraBacSiHoatDongAsync(dto.DoctorId, cancellationToken);
        if (!doctorValidation.Success)
        {
            return Result<int>.Fail(doctorValidation.Error!);
        }

        var ca = await _unitOfWork.Repository<CaLamViec>().Query()
            .AsNoTracking()
            .Where(c => c.Id == dto.CaLamViecId)
            .Select(c => new { c.Id, c.TenCa })
            .FirstOrDefaultAsync(cancellationToken);

        if (ca is null)
        {
            return Result<int>.Fail("Ca làm việc đã chọn không tồn tại.");
        }

        var repo = _unitOfWork.Repository<LichLamViec>();
        var exists = await repo.Query().AnyAsync(
            llv => llv.DoctorId == dto.DoctorId
                && llv.NgayLam == dto.NgayLam
                && llv.CaLamViecId == dto.CaLamViecId,
            cancellationToken);

        if (exists)
        {
            return Result<int>.Fail(
                $"Bác sĩ đã có lịch làm việc cho ca \"{ca.TenCa}\" vào ngày {dto.NgayLam:dd/MM/yyyy}.");
        }

        var entity = new LichLamViec
        {
            DoctorId = dto.DoctorId,
            CaLamViecId = dto.CaLamViecId,
            NgayLam = dto.NgayLam,
            SoBenhNhanToiDa = dto.SoBenhNhanToiDa,
            ConHieuLuc = true,
            GhiChu = ghiChu
        };

        try
        {
            await repo.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<int>.Ok(entity.Id);
        }
        catch (DbUpdateException ex) when (BusinessValidationHelper.IsUniqueConstraintViolation(ex))
        {
            return Result<int>.Fail(
                $"Bác sĩ đã có lịch làm việc cho ca \"{ca.TenCa}\" vào ngày {dto.NgayLam:dd/MM/yyyy}.");
        }
    }

    public async Task<Result<KetQuaTaoLichHangLoatDto>> TaoLichTuanHangLoatAsync(
        TaoLichTuanHangLoatDto dto,
        CancellationToken cancellationToken = default)
    {
        var baseValidation = KiemTraDuLieuChung(dto.DoctorId, dto.SoBenhNhanToiDa, dto.GhiChu, out var ghiChu);
        if (!baseValidation.Success)
        {
            return Result<KetQuaTaoLichHangLoatDto>.Fail(baseValidation.Error!);
        }

        var selectedDays = (dto.ThuTrongTuan ?? new List<DayOfWeek>())
            .Where(Enum.IsDefined)
            .Distinct()
            .ToList();
        if (selectedDays.Count == 0)
        {
            return Result<KetQuaTaoLichHangLoatDto>.Fail("Vui lòng chọn ít nhất một thứ trong tuần.");
        }

        var selectedShiftIds = (dto.CaLamViecIds ?? new List<int>())
            .Where(id => id > 0)
            .Distinct()
            .ToList();
        if (selectedShiftIds.Count == 0)
        {
            return Result<KetQuaTaoLichHangLoatDto>.Fail("Vui lòng chọn ít nhất một ca làm việc.");
        }

        var doctorValidation = await KiemTraBacSiHoatDongAsync(dto.DoctorId, cancellationToken);
        if (!doctorValidation.Success)
        {
            return Result<KetQuaTaoLichHangLoatDto>.Fail(doctorValidation.Error!);
        }

        var shifts = await _unitOfWork.Repository<CaLamViec>().Query()
            .AsNoTracking()
            .Where(c => selectedShiftIds.Contains(c.Id))
            .OrderBy(c => c.GioBatDau)
            .Select(c => new { c.Id, c.TenCa })
            .ToListAsync(cancellationToken);

        if (shifts.Count != selectedShiftIds.Count)
        {
            return Result<KetQuaTaoLichHangLoatDto>.Fail("Có ca làm việc đã chọn không tồn tại.");
        }

        var (tuNgay, denNgay) = TinhKhoangTuan(dto.NgayTrongTuan);
        var today = DateOnly.FromDateTime(DateTime.Today);

        var targetDates = selectedDays
            .Select(d => tuNgay.AddDays(TinhDoLechThuHai(d)))
            .OrderBy(d => d)
            .ToList();

        var pastDate = targetDates.FirstOrDefault(d => d < today);
        if (pastDate != default)
        {
            return Result<KetQuaTaoLichHangLoatDto>.Fail(
                $"Không thể tạo lịch làm việc cho ngày trong quá khứ ({pastDate:dd/MM/yyyy}).");
        }

        var repo = _unitOfWork.Repository<LichLamViec>();
        var existingPairs = await repo.Query()
            .AsNoTracking()
            .Where(llv =>
                llv.DoctorId == dto.DoctorId &&
                llv.NgayLam >= tuNgay &&
                llv.NgayLam <= denNgay)
            .Select(llv => new { llv.NgayLam, llv.CaLamViecId })
            .ToListAsync(cancellationToken);

        var existingSet = existingPairs
            .Select(x => (x.NgayLam, x.CaLamViecId))
            .ToHashSet();

        var toInsert = new List<LichLamViec>();
        var duplicates = new List<string>();

        foreach (var date in targetDates)
        {
            foreach (var shift in shifts)
            {
                if (existingSet.Contains((date, shift.Id)))
                {
                    duplicates.Add($"{date:dd/MM/yyyy} - {shift.TenCa}");
                    continue;
                }

                toInsert.Add(new LichLamViec
                {
                    DoctorId = dto.DoctorId,
                    CaLamViecId = shift.Id,
                    NgayLam = date,
                    SoBenhNhanToiDa = dto.SoBenhNhanToiDa,
                    ConHieuLuc = true,
                    GhiChu = ghiChu
                });
            }
        }

        if (toInsert.Count == 0)
        {
            return Result<KetQuaTaoLichHangLoatDto>.Fail(
                $"Bác sĩ đã có đầy đủ lịch làm việc cho các ngày và ca đã chọn ({string.Join(", ", duplicates)}).");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            foreach (var item in toInsert)
            {
                await repo.AddAsync(item, cancellationToken);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            return Result<KetQuaTaoLichHangLoatDto>.Ok(new KetQuaTaoLichHangLoatDto
            {
                SoLichDaTao = toInsert.Count,
                SoLichBoQuaTrung = duplicates.Count,
                ChiTietTrung = duplicates
            });
        }
        catch (DbUpdateException ex) when (BusinessValidationHelper.IsUniqueConstraintViolation(ex))
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            return Result<KetQuaTaoLichHangLoatDto>.Fail(
                "Có lịch làm việc bị trùng (bác sĩ, ngày làm, ca làm việc). Vui lòng tải lại trang và thử lại.");
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result<VoHieuHoaLichLamViecDto>> LayThongTinVoHieuHoaAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return Result<VoHieuHoaLichLamViecDto>.Fail("Không tìm thấy lịch làm việc.");
        }

        var schedule = await _unitOfWork.Repository<LichLamViec>().Query()
            .AsNoTracking()
            .Where(llv => llv.Id == id)
            .Select(llv => new VoHieuHoaLichLamViecDto
            {
                Id = llv.Id,
                DoctorId = llv.DoctorId,
                DoctorName = llv.Doctor.FullName,
                SpecialtyName = llv.Doctor.Specialty.Name,
                CaLamViecId = llv.CaLamViecId,
                TenCa = llv.CaLamViec.TenCa,
                GioBatDau = llv.CaLamViec.GioBatDau,
                GioKetThuc = llv.CaLamViec.GioKetThuc,
                NgayLam = llv.NgayLam,
                SoBenhNhanToiDa = llv.SoBenhNhanToiDa,
                ConHieuLuc = llv.ConHieuLuc,
                GhiChu = llv.GhiChu
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (schedule is null)
        {
            return Result<VoHieuHoaLichLamViecDto>.Fail("Không tìm thấy lịch làm việc.");
        }

        if (!schedule.ConHieuLuc)
        {
            return Result<VoHieuHoaLichLamViecDto>.Fail("Lịch làm việc này đã được vô hiệu hóa trước đó.");
        }

        schedule.LichHenBiAnhHuong = await LayLichHenBiAnhHuongAsync(id, cancellationToken);
        return Result<VoHieuHoaLichLamViecDto>.Ok(schedule);
    }

    public async Task<Result<int>> VoHieuHoaAsync(
        int id,
        bool xacNhanKhiCoLichHen,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return Result<int>.Fail("Không tìm thấy lịch làm việc.");
        }

        var repo = _unitOfWork.Repository<LichLamViec>();
        var entity = await repo.Query()
            .Include(llv => llv.Doctor)
            .Include(llv => llv.CaLamViec)
            .FirstOrDefaultAsync(llv => llv.Id == id, cancellationToken);

        if (entity is null)
        {
            return Result<int>.Fail("Không tìm thấy lịch làm việc.");
        }

        if (!entity.ConHieuLuc)
        {
            return Result<int>.Fail("Lịch làm việc này đã được vô hiệu hóa trước đó.");
        }

        var affected = await LayLichHenBiAnhHuongAsync(id, cancellationToken);
        if (affected.Count > 0 && !xacNhanKhiCoLichHen)
        {
            return Result<int>.Fail(
                $"Lịch làm việc đang có {affected.Count} lịch hẹn bị ảnh hưởng. Vui lòng xem danh sách và xác nhận vô hiệu hóa.");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            entity.ConHieuLuc = false;
            repo.Update(entity);

            if (affected.Count > 0)
            {
                var receptionistUserIds = await _unitOfWork.Repository<User>().Query()
                    .AsNoTracking()
                    .Where(u =>
                        u.IsActive &&
                        u.Role.Name == RoleNames.Receptionist &&
                        (u.Staff == null || u.Staff.IsActive))
                    .Select(u => u.Id)
                    .ToListAsync(cancellationToken);

                if (receptionistUserIds.Count > 0)
                {
                    var tieuDe = CatChuoi(
                        $"Lịch làm việc BS. {entity.Doctor.FullName} ngày {entity.NgayLam:dd/MM/yyyy} bị vô hiệu hóa",
                        200);

                    var chiTietLichHen = string.Join(
                        ", ",
                        affected.Select(a => $"{a.MaLichHen} ({a.PatientName} - {a.GioBatDau:HH:mm})"));

                    var noiDung = CatChuoi(
                        $"Ca {entity.CaLamViec.TenCa} ({entity.CaLamViec.GioBatDau:HH:mm}-{entity.CaLamViec.GioKetThuc:HH:mm}) " +
                        $"ngày {entity.NgayLam:dd/MM/yyyy} của BS. {entity.Doctor.FullName} đã bị vô hiệu hóa. " +
                        $"Có {affected.Count} lịch hẹn cần lễ tân liên hệ xử lý: {chiTietLichHen}.",
                        1000);

                    int? singleLichHenId = affected.Count == 1 ? affected[0].Id : null;
                    var now = DateTime.Now;
                    var thongBaoRepo = _unitOfWork.Repository<ThongBao>();

                    foreach (var receptionistUserId in receptionistUserIds)
                    {
                        await thongBaoRepo.AddAsync(new ThongBao
                        {
                            UserId = receptionistUserId,
                            LichHenId = singleLichHenId,
                            TieuDe = tieuDe,
                            NoiDung = noiDung,
                            LoaiThongBao = LoaiThongBao.HeThong,
                            DaDoc = false,
                            DaGuiEmail = false,
                            NgayTao = now
                        }, cancellationToken);
                    }
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
            return Result<int>.Ok(affected.Count);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private async Task<IReadOnlyList<LichHenBiAnhHuongDto>> LayLichHenBiAnhHuongAsync(
        int lichLamViecId,
        CancellationToken cancellationToken)
    {
        return await _unitOfWork.LichHens.Query()
            .AsNoTracking()
            .Where(lh =>
                lh.LichLamViecId == lichLamViecId &&
                (lh.TrangThai == TrangThaiLichHen.ChoXacNhan ||
                 lh.TrangThai == TrangThaiLichHen.DaXacNhan ||
                 lh.TrangThai == TrangThaiLichHen.DaCheckIn))
            .OrderBy(lh => lh.GioBatDau)
            .ThenBy(lh => lh.Id)
            .Select(lh => new LichHenBiAnhHuongDto
            {
                Id = lh.Id,
                MaLichHen = lh.MaLichHen,
                PatientName = lh.Patient.FullName,
                PatientPhone = lh.Patient.Phone,
                NgayHen = lh.NgayHen,
                GioBatDau = lh.GioBatDau,
                GioKetThuc = lh.GioKetThuc,
                TrangThai = lh.TrangThai,
                SoThuTu = lh.SoThuTu
            })
            .ToListAsync(cancellationToken);
    }

    private async Task<Result> KiemTraBacSiHoatDongAsync(int doctorId, CancellationToken cancellationToken)
    {
        var doctor = await _unitOfWork.Repository<Doctor>().Query()
            .AsNoTracking()
            .Where(d => d.Id == doctorId)
            .Select(d => new
            {
                d.Id,
                IsDoctorActive = d.IsActive && d.User.IsActive
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (doctor is null)
        {
            return Result.Fail("Bác sĩ đã chọn không tồn tại.");
        }

        if (!doctor.IsDoctorActive)
        {
            return Result.Fail("Bác sĩ đang ngừng hoạt động, không thể xếp lịch làm việc.");
        }

        return Result.Ok();
    }

    private static Result KiemTraDuLieuChung(
        int doctorId,
        int soBenhNhanToiDa,
        string? rawGhiChu,
        out string? ghiChu)
    {
        ghiChu = BusinessValidationHelper.TrimOrNull(rawGhiChu);

        if (doctorId <= 0)
        {
            return Result.Fail("Vui lòng chọn bác sĩ.");
        }

        if (soBenhNhanToiDa < SoBenhNhanToiDaNhoNhat || soBenhNhanToiDa > SoBenhNhanToiDaLonNhat)
        {
            return Result.Fail(
                $"Số bệnh nhân tối đa phải từ {SoBenhNhanToiDaNhoNhat} đến {SoBenhNhanToiDaLonNhat}.");
        }

        if (ghiChu is not null && ghiChu.Length > 200)
        {
            return Result.Fail("Ghi chú không được vượt quá 200 ký tự.");
        }

        return Result.Ok();
    }

    private static (DateOnly TuNgay, DateOnly DenNgay) TinhKhoangTuan(DateOnly ngayTrongTuan)
    {
        var tuNgay = ngayTrongTuan.AddDays(-TinhDoLechThuHai(ngayTrongTuan.DayOfWeek));
        return (tuNgay, tuNgay.AddDays(6));
    }

    private static int TinhDoLechThuHai(DayOfWeek dayOfWeek) => ((int)dayOfWeek + 6) % 7;

    private static string CatChuoi(string value, int maxLength) =>
        value.Length <= maxLength ? value : $"{value[..(maxLength - 3)]}...";
}
