using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Security.Claims;
using TaxiAppAPI.DTO;
using TaxiAppAPI.Models;
using TaxiAppAPI.Services.Uploads;

namespace TaxiAppAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // bắt buộc đăng nhập
    public class DriversController : ControllerBase
    {
        private readonly AppDb _db;
        private readonly IUploadService _upload;

        public DriversController(AppDb db, IUploadService upload)
        {
            _db = db;
            _upload = upload;
        }

        private static string NormalizePhone(string raw)
        {
            var digits = new string((raw ?? "").Where(char.IsDigit).ToArray());
            if (string.IsNullOrEmpty(digits)) return "";
            if (digits.StartsWith("0")) digits = "84" + digits[1..];
            if (!digits.StartsWith("84")) digits = "84" + digits;
            return "+" + digits;
        }

        // -------------------- TẠO (đã có) --------------------
        [HttpPost("register")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Register([FromForm] DriverRegisterForm f, CancellationToken ct)
        {
            var sub = User.FindFirst("sub")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(sub)) return Unauthorized();

            var userId = Guid.Parse(sub);
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
            if (user is null) return Unauthorized();

            var userPhone = NormalizePhone(user.Phone);

            if (f.YearOfManufacture < 1990 || f.YearOfManufacture > DateTime.UtcNow.Year + 1)
                return BadRequest(new { error = "Năm sản xuất không hợp lệ" });

            var nationalId = f.NationalId.Trim();
            if (await _db.DriverProfiles.AnyAsync(x => x.NationalId == nationalId, ct))
                return Conflict(new { error = "CCCD đã tồn tại" });

            var plate = f.LicensePlate.Trim().ToUpperInvariant();
            if (await _db.DriverProfiles.AnyAsync(x => x.LicensePlate == plate, ct))
                return Conflict(new { error = "Biển số đã tồn tại" });

            if (await _db.DriverProfiles.AnyAsync(x => x.Phone == userPhone, ct))
                return Conflict(new { error = "Số điện thoại này đã có hồ sơ" });

            DateOnly? inspection = null;
            if (!string.IsNullOrWhiteSpace(f.InspectionExpiry))
            {
                if (!DateOnly.TryParseExact(f.InspectionExpiry.Trim(), "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                    return BadRequest(new { error = "InspectionExpiry phải yyyy-MM-dd" });
                inspection = d;
            }

            string? photoUrl = null;
            if (f.Photo is not null && f.Photo.Length > 0)
                photoUrl = await _upload.SaveAsync(f.Photo, ct);

            var profile = new DriverProfile
            {
                UserId = user.Id,
                FullName = f.FullName.Trim(),
                NationalId = nationalId,
                Phone = userPhone,
                VehicleType = f.VehicleType.Trim(),
                YearOfManufacture = f.YearOfManufacture,
                InspectionExpiry = inspection,
                Color = f.Color?.Trim(),
                LicensePlate = plate,
                VehiclePhotoUrl = photoUrl
            };

            _db.DriverProfiles.Add(profile);
            await _db.SaveChangesAsync(ct);

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            return CreatedAtAction(nameof(GetById), new { id = profile.Id }, new
            {
                profile.Id,
                profile.FullName,
                profile.NationalId,
                profile.Phone,
                profile.VehicleType,
                profile.YearOfManufacture,
                InspectionExpiry = profile.InspectionExpiry?.ToString("yyyy-MM-dd"),
                profile.Color,
                profile.LicensePlate,
                profile.VehiclePhotoUrl,
                absolutePhotoUrl = profile.VehiclePhotoUrl is null ? null : baseUrl + profile.VehiclePhotoUrl,
                profile.CreatedAt
            });
        }

        // -------------------- LẤY THEO ID (đã có) --------------------
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        {
            var d = await _db.DriverProfiles
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    x.Id,
                    x.FullName,
                    x.NationalId,
                    x.Phone,
                    x.VehicleType,
                    x.YearOfManufacture,
                    InspectionExpiry = x.InspectionExpiry.HasValue ? x.InspectionExpiry.Value.ToString("yyyy-MM-dd") : null,
                    x.Color,
                    x.LicensePlate,
                    x.VehiclePhotoUrl,
                    x.CreatedAt
                })
                .FirstOrDefaultAsync(ct);

            return d is null ? NotFound() : Ok(new { driver = d });
        }

        // ==================== MỚI THÊM: DANH SÁCH + PHÂN TRANG ====================
        // GET: /api/drivers?keyword=...&plate=...&phone=...&vehicleType=...&page=1&pageSize=20
        [HttpGet]
        public async Task<IActionResult> GetPaged(
            [FromQuery] string? keyword,
            [FromQuery] string? plate,
            [FromQuery] string? phone,
            [FromQuery] string? vehicleType,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;

            var q = _db.DriverProfiles.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim().ToLower();
                q = q.Where(x =>
                    x.FullName.ToLower().Contains(kw) ||
                    x.NationalId.ToLower().Contains(kw) ||
                    x.LicensePlate.ToLower().Contains(kw));
            }
            if (!string.IsNullOrWhiteSpace(plate))
            {
                var p = plate.Trim().ToUpperInvariant();
                q = q.Where(x => x.LicensePlate == p);
            }
            if (!string.IsNullOrWhiteSpace(phone))
            {
                var p = NormalizePhone(phone);
                q = q.Where(x => x.Phone == p);
            }
            if (!string.IsNullOrWhiteSpace(vehicleType))
            {
                var vt = vehicleType.Trim().ToLower();
                q = q.Where(x => x.VehicleType.ToLower().Contains(vt));
            }

            var total = await q.LongCountAsync(ct);

            var items = await q
                .OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new
                {
                    x.Id,
                    x.FullName,
                    x.NationalId,
                    x.Phone,
                    x.VehicleType,
                    x.YearOfManufacture,
                    InspectionExpiry = x.InspectionExpiry.HasValue ? x.InspectionExpiry.Value.ToString("yyyy-MM-dd") : null,
                    x.Color,
                    x.LicensePlate,
                    x.VehiclePhotoUrl,
                    x.CreatedAt
                })
                .ToListAsync(ct);

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var withAbs = items.Select(x => new
            {
                x.Id,
                x.FullName,
                x.NationalId,
                x.Phone,
                x.VehicleType,
                x.YearOfManufacture,
                x.InspectionExpiry,
                x.Color,
                x.LicensePlate,
                x.VehiclePhotoUrl,
                absolutePhotoUrl = x.VehiclePhotoUrl is null ? null : baseUrl + x.VehiclePhotoUrl,
                x.CreatedAt
            });

            return Ok(new
            {
                page,
                pageSize,
                total,
                items = withAbs
            });
        }

        // ==================== MỚI THÊM: CẬP NHẬT ====================
        // PUT: /api/drivers/{id}
        // Nhận multipart/form-data giống register; Phone vẫn khoá theo tài khoản (không cho đổi).
        [HttpPut("{id:guid}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(Guid id, [FromForm] DriverRegisterForm f, CancellationToken ct)
        {
            // Xác thực & ràng buộc chủ sở hữu hồ sơ
            var sub = User.FindFirst("sub")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(sub)) return Unauthorized();
            var userId = Guid.Parse(sub);

            var entity = await _db.DriverProfiles.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity is null) return NotFound();
            if (entity.UserId.HasValue && entity.UserId.Value != userId)
                return Forbid(); // chỉ chủ hồ sơ được sửa (đơn giản)

            // Validate tương tự register
            if (f.YearOfManufacture < 1990 || f.YearOfManufacture > DateTime.UtcNow.Year + 1)
                return BadRequest(new { error = "Năm sản xuất không hợp lệ" });

            var nationalId = f.NationalId.Trim();
            var plate = f.LicensePlate.Trim().ToUpperInvariant();

            // uniqueness: CCCD & Biển số (tránh đụng người khác)
            var dupCccd = await _db.DriverProfiles.AnyAsync(x => x.NationalId == nationalId && x.Id != id, ct);
            if (dupCccd) return Conflict(new { error = "CCCD đã tồn tại" });

            var dupPlate = await _db.DriverProfiles.AnyAsync(x => x.LicensePlate == plate && x.Id != id, ct);
            if (dupPlate) return Conflict(new { error = "Biển số đã tồn tại" });

            // Parse hạn đăng kiểm
            DateOnly? inspection = null;
            if (!string.IsNullOrWhiteSpace(f.InspectionExpiry))
            {
                if (!DateOnly.TryParseExact(f.InspectionExpiry.Trim(), "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                    return BadRequest(new { error = "InspectionExpiry phải yyyy-MM-dd" });
                inspection = d;
            }

            // Ảnh (tuỳ chọn)
            string? photoUrl = entity.VehiclePhotoUrl;
            if (f.Photo is not null && f.Photo.Length > 0)
                photoUrl = await _upload.SaveAsync(f.Photo, ct);

            // Cập nhật
            entity.FullName = f.FullName.Trim();
            entity.NationalId = nationalId;
            // Phone vẫn giữ phone của tài khoản
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
            if (user is null) return Unauthorized();
            entity.Phone = NormalizePhone(user.Phone);

            entity.VehicleType = f.VehicleType.Trim();
            entity.YearOfManufacture = f.YearOfManufacture;
            entity.InspectionExpiry = inspection;
            entity.Color = f.Color?.Trim();
            entity.LicensePlate = plate;
            entity.VehiclePhotoUrl = photoUrl;

            await _db.SaveChangesAsync(ct);

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            return Ok(new
            {
                entity.Id,
                entity.FullName,
                entity.NationalId,
                entity.Phone,
                entity.VehicleType,
                entity.YearOfManufacture,
                InspectionExpiry = entity.InspectionExpiry?.ToString("yyyy-MM-dd"),
                entity.Color,
                entity.LicensePlate,
                entity.VehiclePhotoUrl,
                absolutePhotoUrl = entity.VehiclePhotoUrl is null ? null : baseUrl + entity.VehiclePhotoUrl,
                entity.CreatedAt
            });
        }

        // ==================== MỚI THÊM: XOÁ ====================
        // DELETE: /api/drivers/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var sub = User.FindFirst("sub")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(sub)) return Unauthorized();
            var userId = Guid.Parse(sub);

            var entity = await _db.DriverProfiles.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity is null) return NotFound();
            if (entity.UserId.HasValue && entity.UserId.Value != userId)
                return Forbid(); // chỉ chủ hồ sơ được xoá (đơn giản)

            _db.DriverProfiles.Remove(entity);
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }
    }
}
