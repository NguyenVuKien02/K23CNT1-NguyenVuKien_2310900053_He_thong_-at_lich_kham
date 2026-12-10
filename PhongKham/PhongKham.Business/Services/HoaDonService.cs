using Microsoft.EntityFrameworkCore;
using PhongKham.Business.DTOs.HoaDon;
using PhongKham.Business.Helpers;
using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;
using PhongKham.Common.Results;
using PhongKham.Data.Entities;
using PhongKham.Data.Repositories;

namespace PhongKham.Business.Services;

public class HoaDonService : IHoaDonService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IThongBaoService _thongBaoService;

    public HoaDonService(IUnitOfWork unitOfWork, IThongBaoService thongBaoService)
    {
        _unitOfWork = unitOfWork;
        _thongBaoService = thongBaoService;
    }

    public async Task<Result<int>> LayStaffIdTheoUserIdAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
        {
            return Result<int>.Fail("Không xác định được tài khoản nhân viên lễ tân.");
        }

        var staff = await _unitOfWork.Repository<Staff>().Query()
            .AsNoTracking()
            .Where(s => s.UserId == userId)
            .Select(s => new { s.Id, s.IsActive })
            .FirstOrDefaultAsync(cancellationToken);

        if (staff is null)
        {
            return Result<int>.Fail("Không tìm thấy hồ sơ nhân viên lễ tân.");
        }

        if (!staff.IsActive)
        {
            return Result<int>.Fail("Tài khoản nhân viên lễ tân đã ngừng hoạt động.");
        }

        return Result<int>.Ok(staff.Id);
    }

    public async Task<Result<int>> TaoHoaDonTuPhieuKhamAsync(
        int phieuKhamId,
        CancellationToken cancellationToken = default)
    {
        if (phieuKhamId <= 0)
        {
            return Result<int>.Fail("Không tìm thấy phiếu khám.");
        }

        var existingHoaDon = await _unitOfWork.HoaDons.GetByPhieuKhamIdAsync(phieuKhamId, cancellationToken);
        if (existingHoaDon is not null)
        {
            return Result<int>.Fail("Phiếu khám này đã được lập hóa đơn.");
        }

        var phieuKham = await _unitOfWork.PhieuKhams.GetWithChiTietAsync(phieuKhamId, cancellationToken);
        if (phieuKham is null)
        {
            return Result<int>.Fail("Không tìm thấy phiếu khám.");
        }

        if (phieuKham.TrangThai != TrangThaiPhieuKham.HoanThanh)
        {
            return Result<int>.Fail("Chỉ có thể lập hóa đơn cho phiếu khám đã hoàn tất.");
        }

        var now = DateTime.Now;
        var prescriptionLines = phieuKham.DonThuocs
            .SelectMany(dt => dt.ChiTietDonThuocs)
            .OrderBy(ct => ct.Id)
            .ToList();

        var serviceLines = phieuKham.ChiDinhDichVus
            .OrderBy(cd => cd.Id)
            .ToList();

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

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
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

            await _unitOfWork.CommitAsync(cancellationToken);
            return Result<int>.Ok(hoaDon.Id);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result<HoaDonChiTietDto>> LayChiTietAsync(
        int hoaDonId,
        CancellationToken cancellationToken = default)
    {
        if (hoaDonId <= 0)
        {
            return Result<HoaDonChiTietDto>.Fail("Không tìm thấy hóa đơn.");
        }

        var hoaDon = await ProjectChiTiet(_unitOfWork.HoaDons.Query()
            .AsNoTracking()
            .Where(hd => hd.Id == hoaDonId))
            .FirstOrDefaultAsync(cancellationToken);

        return hoaDon is null
            ? Result<HoaDonChiTietDto>.Fail("Không tìm thấy hóa đơn.")
            : Result<HoaDonChiTietDto>.Ok(hoaDon);
    }

    public async Task<Result<HoaDonChiTietDto>> LayChiTietCuaBenhNhanAsync(
        int hoaDonId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (hoaDonId <= 0 || userId <= 0)
        {
            return Result<HoaDonChiTietDto>.Fail("Không tìm thấy hóa đơn hoặc bạn không có quyền truy cập.");
        }

        var patientId = await LayPatientIdTheoUserIdAsync(userId, cancellationToken);
        if (!patientId.HasValue)
        {
            return Result<HoaDonChiTietDto>.Fail("Không tìm thấy hồ sơ bệnh nhân.");
        }

        var hoaDon = await ProjectChiTiet(_unitOfWork.HoaDons.Query()
            .AsNoTracking()
            .Where(hd => hd.Id == hoaDonId && hd.PatientId == patientId.Value))
            .FirstOrDefaultAsync(cancellationToken);

        return hoaDon is null
            ? Result<HoaDonChiTietDto>.Fail("Không tìm thấy hóa đơn hoặc bạn không có quyền truy cập.")
            : Result<HoaDonChiTietDto>.Ok(hoaDon);
    }

    public async Task<Result<DanhSachHoaDonBenhNhanDto>> LayDanhSachCuaBenhNhanAsync(
        int userId,
        HoaDonFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
        {
            return Result<DanhSachHoaDonBenhNhanDto>.Fail("Không tìm thấy hồ sơ bệnh nhân.");
        }

        var patientId = await LayPatientIdTheoUserIdAsync(userId, cancellationToken);
        if (!patientId.HasValue)
        {
            return Result<DanhSachHoaDonBenhNhanDto>.Fail("Không tìm thấy hồ sơ bệnh nhân.");
        }

        var baseQuery = _unitOfWork.HoaDons.Query()
            .AsNoTracking()
            .Where(hd => hd.PatientId == patientId.Value);

        var ketQua = await TimKiemTrenQueryAsync(baseQuery, filter, cancellationToken);
        return Result<DanhSachHoaDonBenhNhanDto>.Ok(new DanhSachHoaDonBenhNhanDto
        {
            DanhSach = ketQua.DanhSach,
            DemTheoTrangThai = ketQua.DemTheoTrangThai,
            TongTatCa = ketQua.TongTatCa
        });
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

    private static IQueryable<HoaDonChiTietDto> ProjectChiTiet(IQueryable<HoaDon> query)
    {
        return query.Select(hd => new HoaDonChiTietDto
        {
            Id = hd.Id,
            MaHoaDon = hd.MaHoaDon,
            PhieuKhamId = hd.PhieuKhamId,
            MaPhieuKham = hd.PhieuKham.MaPhieuKham,
            NgayKham = hd.PhieuKham.NgayKham,
            ChanDoan = hd.PhieuKham.ChanDoan,
            LichHenId = hd.PhieuKham.LichHenId,
            MaLichHen = hd.PhieuKham.LichHen != null ? hd.PhieuKham.LichHen.MaLichHen : null,
            PatientId = hd.PatientId,
            PatientCode = hd.Patient.PatientCode,
            PatientName = hd.Patient.FullName,
            PatientDateOfBirth = hd.Patient.DateOfBirth,
            PatientGender = hd.Patient.Gender,
            PatientPhone = hd.Patient.Phone,
            PatientAddress = hd.Patient.Address,
            PatientIdentityNumber = hd.Patient.IdentityNumber,
            DoctorName = hd.PhieuKham.Doctor.FullName,
            DoctorDegree = hd.PhieuKham.Doctor.Degree,
            SpecialtyName = hd.PhieuKham.Doctor.Specialty.Name,
            NguoiLapId = hd.NguoiLapId,
            NguoiLapName = hd.NguoiLap != null ? hd.NguoiLap.FullName : null,
            TongTien = hd.TongTien,
            GiamGia = hd.GiamGia,
            ThanhTien = hd.ThanhTien ?? (hd.TongTien - hd.GiamGia),
            PhuongThucThanhToan = hd.PhuongThucThanhToan,
            TrangThai = hd.TrangThai,
            NgayLap = hd.NgayLap,
            NgayThanhToan = hd.NgayThanhToan,
            ChiTiet = hd.ChiTietHoaDons
                .OrderBy(ct => ct.LoaiMuc)
                .ThenBy(ct => ct.Id)
                .Select(ct => new ChiTietHoaDonItemDto
                {
                    Id = ct.Id,
                    LoaiMuc = ct.LoaiMuc,
                    TenMuc = ct.TenMuc,
                    SoLuong = ct.SoLuong,
                    DonGia = ct.DonGia,
                    ThanhTien = ct.ThanhTien ?? (ct.SoLuong * ct.DonGia)
                })
                .ToList()
        });
    }

    public async Task<IReadOnlyList<HoaDonListItemDto>> LayDanhSachChuaThanhToanAsync(
        CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.HoaDons.GetChuaThanhToanAsync(cancellationToken);

        return items
            .Select(hd => new HoaDonListItemDto
            {
                Id = hd.Id,
                MaHoaDon = hd.MaHoaDon,
                PhieuKhamId = hd.PhieuKhamId,
                MaPhieuKham = hd.PhieuKham.MaPhieuKham,
                PatientId = hd.PatientId,
                PatientCode = hd.Patient.PatientCode,
                PatientName = hd.Patient.FullName,
                PatientPhone = hd.Patient.Phone,
                DoctorName = hd.PhieuKham.Doctor.FullName,
                SpecialtyName = hd.PhieuKham.Doctor.Specialty.Name,
                TongTien = hd.TongTien,
                GiamGia = hd.GiamGia,
                ThanhTien = hd.ThanhTien ?? (hd.TongTien - hd.GiamGia),
                TrangThai = hd.TrangThai,
                PhuongThucThanhToan = hd.PhuongThucThanhToan,
                NgayLap = hd.NgayLap,
                NgayThanhToan = hd.NgayThanhToan,
                NguoiLapName = hd.NguoiLap?.FullName,
                SoMuc = hd.ChiTietHoaDons.Count
            })
            .ToList();
    }

    public async Task<DanhSachHoaDonLeTanDto> TimKiemAsync(
        HoaDonFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        var baseQuery = _unitOfWork.HoaDons.Query().AsNoTracking();
        return await TimKiemTrenQueryAsync(baseQuery, filter, cancellationToken);
    }

    private static async Task<DanhSachHoaDonLeTanDto> TimKiemTrenQueryAsync(
        IQueryable<HoaDon> baseQuery,
        HoaDonFilterDto filter,
        CancellationToken cancellationToken)
    {
        filter ??= new HoaDonFilterDto();
        var normalizedPageSize = filter.PageSize < 1 ? PagedList<HoaDonListItemDto>.DefaultPageSize : filter.PageSize;
        var normalizedPage = filter.Page < 1 ? 1 : filter.Page;

        if (filter.TuNgay.HasValue)
        {
            var tuNgayDt = filter.TuNgay.Value.ToDateTime(TimeOnly.MinValue);
            baseQuery = baseQuery.Where(hd => hd.NgayLap >= tuNgayDt);
        }

        if (filter.DenNgay.HasValue)
        {
            var denNgayExclusive = filter.DenNgay.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
            baseQuery = baseQuery.Where(hd => hd.NgayLap < denNgayExclusive);
        }

        if (!string.IsNullOrWhiteSpace(filter.TuKhoa))
        {
            var keyword = filter.TuKhoa.Trim();
            baseQuery = baseQuery.Where(hd =>
                hd.MaHoaDon.Contains(keyword) ||
                hd.PhieuKham.MaPhieuKham.Contains(keyword) ||
                hd.PhieuKham.Doctor.FullName.Contains(keyword) ||
                hd.PhieuKham.Doctor.Specialty.Name.Contains(keyword) ||
                hd.Patient.FullName.Contains(keyword) ||
                hd.Patient.PatientCode.Contains(keyword) ||
                (hd.Patient.Phone != null && hd.Patient.Phone.Contains(keyword)));
        }

        var statusCounts = await baseQuery
            .GroupBy(hd => hd.TrangThai)
            .Select(g => new { TrangThai = g.Key, SoLuong = g.Count() })
            .ToListAsync(cancellationToken);

        var countDict = statusCounts.ToDictionary(x => x.TrangThai, x => x.SoLuong);
        var totalAll = statusCounts.Sum(x => x.SoLuong);

        var filteredQuery = filter.TrangThai.HasValue
            ? baseQuery.Where(hd => hd.TrangThai == filter.TrangThai.Value)
            : baseQuery;

        var totalCount = await filteredQuery.CountAsync(cancellationToken);
        if (totalCount == 0)
        {
            return new DanhSachHoaDonLeTanDto
            {
                DanhSach = PagedList<HoaDonListItemDto>.Empty(normalizedPageSize),
                DemTheoTrangThai = countDict,
                TongTatCa = totalAll
            };
        }

        var totalPages = (int)Math.Ceiling(totalCount / (double)normalizedPageSize);
        if (normalizedPage > totalPages)
        {
            normalizedPage = totalPages;
        }

        var items = await filteredQuery
            .OrderBy(hd =>
                hd.TrangThai == TrangThaiHoaDon.ChuaThanhToan ? 0 :
                hd.TrangThai == TrangThaiHoaDon.DaThanhToan ? 1 : 2)
            .ThenByDescending(hd => hd.NgayLap)
            .ThenByDescending(hd => hd.Id)
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .Select(hd => new HoaDonListItemDto
            {
                Id = hd.Id,
                MaHoaDon = hd.MaHoaDon,
                PhieuKhamId = hd.PhieuKhamId,
                MaPhieuKham = hd.PhieuKham.MaPhieuKham,
                PatientId = hd.PatientId,
                PatientCode = hd.Patient.PatientCode,
                PatientName = hd.Patient.FullName,
                PatientPhone = hd.Patient.Phone,
                DoctorName = hd.PhieuKham.Doctor.FullName,
                SpecialtyName = hd.PhieuKham.Doctor.Specialty.Name,
                TongTien = hd.TongTien,
                GiamGia = hd.GiamGia,
                ThanhTien = hd.ThanhTien ?? (hd.TongTien - hd.GiamGia),
                TrangThai = hd.TrangThai,
                PhuongThucThanhToan = hd.PhuongThucThanhToan,
                NgayLap = hd.NgayLap,
                NgayThanhToan = hd.NgayThanhToan,
                NguoiLapName = hd.NguoiLap != null ? hd.NguoiLap.FullName : null,
                SoMuc = hd.ChiTietHoaDons.Count
            })
            .ToListAsync(cancellationToken);

        return new DanhSachHoaDonLeTanDto
        {
            DanhSach = new PagedList<HoaDonListItemDto>(items, totalCount, normalizedPage, normalizedPageSize),
            DemTheoTrangThai = countDict,
            TongTatCa = totalAll
        };
    }

    public async Task<Result> ApDungGiamGiaAsync(
        int hoaDonId,
        decimal giamGia,
        CancellationToken cancellationToken = default)
    {
        if (hoaDonId <= 0)
        {
            return Result.Fail("Không tìm thấy hóa đơn.");
        }

        var hoaDon = await _unitOfWork.HoaDons.GetWithChiTietAsync(hoaDonId, cancellationToken);
        if (hoaDon is null)
        {
            return Result.Fail("Không tìm thấy hóa đơn.");
        }

        if (hoaDon.TrangThai == TrangThaiHoaDon.DaThanhToan)
        {
            return Result.Fail("Hóa đơn đã thanh toán, không thể thay đổi giảm giá.");
        }

        if (hoaDon.TrangThai == TrangThaiHoaDon.DaHuy)
        {
            return Result.Fail("Hóa đơn đã bị hủy, không thể thay đổi giảm giá.");
        }

        if (giamGia != decimal.Truncate(giamGia))
        {
            return Result.Fail("Số tiền giảm giá phải là số nguyên (VND).");
        }

        if (giamGia < 0m)
        {
            return Result.Fail("Số tiền giảm giá không được nhỏ hơn 0 đ.");
        }

        if (giamGia > hoaDon.TongTien)
        {
            return Result.Fail($"Số tiền giảm giá không được vượt quá tổng tiền ({hoaDon.TongTien:N0} đ).");
        }

        hoaDon.GiamGia = giamGia;
        _unitOfWork.HoaDons.Update(hoaDon);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }

    public async Task<Result> ThanhToanAsync(
        int hoaDonId,
        PhuongThucThanhToan phuongThuc,
        int staffId,
        CancellationToken cancellationToken = default)
    {
        if (hoaDonId <= 0)
        {
            return Result.Fail("Không tìm thấy hóa đơn.");
        }

        if (staffId <= 0)
        {
            return Result.Fail("Không xác định được nhân viên thực hiện thu tiền.");
        }

        if (!Enum.IsDefined(phuongThuc))
        {
            return Result.Fail("Vui lòng chọn phương thức thanh toán hợp lệ.");
        }

        var staff = await _unitOfWork.Repository<Staff>().Query()
            .AsNoTracking()
            .Where(s => s.Id == staffId)
            .Select(s => new { s.Id, s.IsActive })
            .FirstOrDefaultAsync(cancellationToken);

        if (staff is null || !staff.IsActive)
        {
            return Result.Fail("Không tìm thấy thông tin nhân viên lễ tân hợp lệ.");
        }

        var hoaDon = await _unitOfWork.HoaDons.GetWithChiTietAsync(hoaDonId, cancellationToken);
        if (hoaDon is null)
        {
            return Result.Fail("Không tìm thấy hóa đơn.");
        }

        if (hoaDon.TrangThai == TrangThaiHoaDon.DaThanhToan)
        {
            return Result.Fail("Hóa đơn này đã được thanh toán, không thể thanh toán hai lần.");
        }

        if (hoaDon.TrangThai == TrangThaiHoaDon.DaHuy)
        {
            return Result.Fail("Hóa đơn đã bị hủy, không thể thanh toán.");
        }

        if (hoaDon.TrangThai != TrangThaiHoaDon.ChuaThanhToan)
        {
            return Result.Fail("Trạng thái hóa đơn không hợp lệ để thanh toán.");
        }

        if (hoaDon.GiamGia < 0m || hoaDon.GiamGia > hoaDon.TongTien)
        {
            return Result.Fail("Số tiền giảm giá của hóa đơn không hợp lệ.");
        }

        var now = DateTime.Now;
        var thanhTien = hoaDon.TongTien - hoaDon.GiamGia;

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            // Không gán cột tính toán ThanhTien
            hoaDon.TrangThai = TrangThaiHoaDon.DaThanhToan;
            hoaDon.PhuongThucThanhToan = phuongThuc;
            hoaDon.NgayThanhToan = now;
            hoaDon.NguoiLapId = staffId;

            _unitOfWork.HoaDons.Update(hoaDon);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var patientUserId = hoaDon.Patient?.UserId;
            if (patientUserId.HasValue)
            {
                await _thongBaoService.TaoThongBaoAsync(
                    patientUserId.Value,
                    $"Thanh toán hóa đơn {hoaDon.MaHoaDon} thành công",
                    $"Hóa đơn {hoaDon.MaHoaDon} với số tiền {thanhTien:N0} đ đã được thanh toán qua {EnumDisplayHelper.TenPhuongThucThanhToan(phuongThuc)}.",
                    LoaiThongBao.HeThong,
                    hoaDon.PhieuKham?.LichHenId,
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

    public async Task<Result> HuyHoaDonAsync(
        int hoaDonId,
        string? lyDo = null,
        CancellationToken cancellationToken = default)
    {
        if (hoaDonId <= 0)
        {
            return Result.Fail("Không tìm thấy hóa đơn.");
        }

        var hoaDon = await _unitOfWork.HoaDons.GetWithChiTietAsync(hoaDonId, cancellationToken);
        if (hoaDon is null)
        {
            return Result.Fail("Không tìm thấy hóa đơn.");
        }

        if (hoaDon.TrangThai == TrangThaiHoaDon.DaThanhToan)
        {
            return Result.Fail("Hóa đơn đã thanh toán, không thể hủy.");
        }

        if (hoaDon.TrangThai == TrangThaiHoaDon.DaHuy)
        {
            return Result.Fail("Hóa đơn này đã được hủy trước đó.");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            hoaDon.TrangThai = TrangThaiHoaDon.DaHuy;
            _unitOfWork.HoaDons.Update(hoaDon);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var patientUserId = hoaDon.Patient?.UserId;
            if (patientUserId.HasValue)
            {
                var trimmedReason = BusinessValidationHelper.TrimOrNull(lyDo);
                var message = string.IsNullOrWhiteSpace(trimmedReason)
                    ? $"Hóa đơn {hoaDon.MaHoaDon} đã được lễ tân hủy."
                    : $"Hóa đơn {hoaDon.MaHoaDon} đã được lễ tân hủy. Ghi chú: {trimmedReason}";

                await _thongBaoService.TaoThongBaoAsync(
                    patientUserId.Value,
                    $"Hủy hóa đơn {hoaDon.MaHoaDon}",
                    message,
                    LoaiThongBao.Huy,
                    hoaDon.PhieuKham?.LichHenId,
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

    private static string CatChuoi(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];
}
