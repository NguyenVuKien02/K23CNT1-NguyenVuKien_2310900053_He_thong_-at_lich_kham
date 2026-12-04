using Microsoft.EntityFrameworkCore;
using PhongKham.Business.DTOs.LichHen;
using PhongKham.Common.Enums;
using PhongKham.Data.Entities;
using PhongKham.Data.Repositories;

namespace PhongKham.Business.Services;

public class LichHenService : ILichHenService
{
    private readonly IUnitOfWork _unitOfWork;

    public LichHenService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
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
            .AnyAsync(d => d.Id == doctorId && d.IsActive && d.User.IsActive, cancellationToken);

        if (!doctorActive)
        {
            return Array.Empty<KhungGioTrongDto>();
        }

        var activeSchedules = await _unitOfWork.Repository<LichLamViec>().Query()
            .AsNoTracking()
            .Where(llv =>
                llv.DoctorId == doctorId &&
                llv.ConHieuLuc &&
                llv.NgayLam == ngay)
            .OrderBy(llv => llv.CaLamViec.GioBatDau)
            .Select(llv => new
            {
                llv.Id,
                llv.CaLamViecId,
                llv.SoBenhNhanToiDa,
                TenCa = llv.CaLamViec.TenCa,
                GioBatDau = llv.CaLamViec.GioBatDau,
                GioKetThuc = llv.CaLamViec.GioKetThuc,
                ThoiLuongKhungGio = llv.CaLamViec.ThoiLuongKhungGio
            })
            .ToListAsync(cancellationToken);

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
            .Select(lh => new
            {
                lh.LichLamViecId,
                lh.GioBatDau,
                lh.GioKetThuc
            })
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

            var slotDuration = TimeSpan.FromMinutes(schedule.ThoiLuongKhungGio);
            var cursor = schedule.GioBatDau.ToTimeSpan();
            var shiftEnd = schedule.GioKetThuc.ToTimeSpan();

            while (cursor + slotDuration <= shiftEnd)
            {
                var slotStart = TimeOnly.FromTimeSpan(cursor);
                var slotEnd = TimeOnly.FromTimeSpan(cursor + slotDuration);
                cursor += slotDuration;

                if (ngay == today && slotStart <= nowTime)
                {
                    continue;
                }

                var hasBookedAppointment = activeAppointments.Any(lh =>
                    lh.GioBatDau < slotEnd && lh.GioKetThuc > slotStart);

                if (hasBookedAppointment || !addedStartTimes.Add(slotStart))
                {
                    continue;
                }

                slots.Add(new KhungGioTrongDto
                {
                    LichLamViecId = schedule.Id,
                    CaLamViecId = schedule.CaLamViecId,
                    TenCa = schedule.TenCa,
                    GioBatDau = slotStart,
                    GioKetThuc = slotEnd
                });
            }
        }

        return slots
            .OrderBy(s => s.GioBatDau)
            .ThenBy(s => s.GioKetThuc)
            .ToList();
    }
}
