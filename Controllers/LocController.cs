using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaxiAppAPI.DTO;
using TaxiAppAPI.Models;

namespace TaxiAppAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LocController : ControllerBase
{
    private readonly AppDb _db;

    public LocController(AppDb db) => _db = db;

    // POST /api/loc/ingest
    [HttpPost("ingest")]
    public async Task<IActionResult> Ingest([FromBody] LocIngestDto dto, CancellationToken ct)
    {
        // 1) Validate đơn giản
        if (string.IsNullOrWhiteSpace(dto.DeviceKey))
            return BadRequest(new { error = "deviceKey is required" });

        if (dto.Lat is < -90 or > 90 || dto.Lng is < -180 or > 180)
            return BadRequest(new { error = "lat/lng out of range" });

        // 2) Chuẩn hóa thời gian về UTC
        var tsUtc = dto.Ts.Kind switch
        {
            DateTimeKind.Utc => dto.Ts,
            DateTimeKind.Local => dto.Ts.ToUniversalTime(),
            _ => DateTime.SpecifyKind(dto.Ts, DateTimeKind.Utc)
        };

        // 3) Ghi lịch sử
        var pos = new DriverPosition
        {
            DeviceKey = dto.DeviceKey.Trim(),
            Lat = dto.Lat,
            Lng = dto.Lng,
            Accuracy = dto.Accuracy,
            TsUtc = tsUtc
        };
        _db.DriverPositions.Add(pos);

        // 4) Upsert vị trí hiện tại
        var cur = await _db.DriverCurrents
            .FirstOrDefaultAsync(x => x.DeviceKey == dto.DeviceKey, ct);

        if (cur is null)
        {
            _db.DriverCurrents.Add(new DriverCurrent
            {
                DeviceKey = dto.DeviceKey.Trim(),
                Lat = dto.Lat,
                Lng = dto.Lng,
                Accuracy = dto.Accuracy,
                TsUtc = tsUtc
            });
        }
        else
        {
            cur.Lat = dto.Lat;
            cur.Lng = dto.Lng;
            cur.Accuracy = dto.Accuracy;
            cur.TsUtc = tsUtc;
        }

        await _db.SaveChangesAsync(ct);

        return Ok(new { ok = true });
    }

    // GET /api/loc/current?deviceKey=driver-001
    [HttpGet("current")]
    public async Task<IActionResult> GetCurrent([FromQuery] string deviceKey, CancellationToken ct)
    {
        var cur = await _db.DriverCurrents.FindAsync(new object?[] { deviceKey }, ct);
        return cur is null ? NotFound() : Ok(cur);
    }

    // GET /api/loc/history?deviceKey=driver-001&from=2025-08-26T00:00:00Z&to=2025-08-26T23:59:59Z
    [HttpGet("history")]
    public async Task<IActionResult> GetHistory([FromQuery] string deviceKey, [FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct)
    {
        var q = _db.DriverPositions.AsNoTracking()
            .Where(x => x.DeviceKey == deviceKey);
        if (from.HasValue) q = q.Where(x => x.TsUtc >= from.Value.ToUniversalTime());
        if (to.HasValue) q = q.Where(x => x.TsUtc <= to.Value.ToUniversalTime());

        var data = await q
            .OrderBy(x => x.TsUtc)
            .Select(x => new { x.TsUtc, x.Lat, x.Lng, x.Accuracy })
            .ToListAsync(ct);

        return Ok(new { deviceKey, points = data });
    }
}
