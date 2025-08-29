using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaxiAppAPI.DTO;
using TaxiAppAPI.Models;

namespace TaxiAppAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RideRequestsController(AppDb db) : ControllerBase
{
    // GET: api/riderequests?phone=...&vehicleType=...&minSeats=...&maxSeats=...&page=1&pageSize=20
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RideRequestReadDto>>> GetAll(
        [FromQuery] string? phone,
        [FromQuery] string? vehicleType,
        [FromQuery] int? minSeats,
        [FromQuery] int? maxSeats,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;

        var query = db.RideRequests.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(phone))
        {
            var p = phone.Trim();
            query = query.Where(x =>
                x.CustomerPhone == p ||
                x.RequesterPhone == p ||
                x.PayerPhone == p);
        }

        if (!string.IsNullOrWhiteSpace(vehicleType))
        {
            var kw = vehicleType.Trim().ToLowerInvariant();
            query = query.Where(x => x.VehicleType.ToLower().Contains(kw));
        }

        if (minSeats.HasValue) query = query.Where(x => x.SeatCount >= minSeats.Value);
        if (maxSeats.HasValue) query = query.Where(x => x.SeatCount <= maxSeats.Value);

        var data = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var result = data.Select(ToReadDto).ToList();
        return Ok(result);
    }

    // GET: api/riderequests/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RideRequestReadDto>> GetById(Guid id)
    {
        var entity = await db.RideRequests.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null) return NotFound();
        return Ok(ToReadDto(entity));
    }

    // POST: api/riderequests
    [HttpPost]
    public async Task<ActionResult<RideRequestReadDto>> Create([FromBody] RideRequestCreateDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        // Chuẩn hoá nhẹ
        dto.VehicleType = dto.VehicleType?.Trim() ?? string.Empty;

        var entity = FromCreateDto(dto);
        db.RideRequests.Add(entity);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToReadDto(entity));
    }

    // PUT: api/riderequests/{id}
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<RideRequestReadDto>> Update(Guid id, [FromBody] RideRequestUpdateDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var entity = await db.RideRequests.FindAsync(id);
        if (entity is null) return NotFound();

        dto.VehicleType = dto.VehicleType?.Trim() ?? string.Empty;

        ApplyUpdateDto(entity, dto);
        entity.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return Ok(ToReadDto(entity));
    }

    // DELETE: api/riderequests/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var entity = await db.RideRequests.FindAsync(id);
        if (entity is null) return NotFound();

        db.RideRequests.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // ---------------------- Helpers (mapping tay) ----------------------
    private static RideRequest FromCreateDto(RideRequestCreateDto dto) => new()
    {
        // Khách hàng
        CustomerName = dto.CustomerName.Trim(),
        CustomerPhone = dto.CustomerPhone.Trim(),
        // Điểm
        PickupLocation = dto.PickupLocation.Trim(),
        DropoffLocation = dto.DropoffLocation.Trim(),
        // Xe
        VehicleType = dto.VehicleType.Trim(),
        SeatCount = dto.SeatCount,
        // Người yêu cầu
        RequesterName = dto.RequesterName.Trim(),
        RequesterPhone = dto.RequesterPhone.Trim(),
        // Cước & thanh toán
        FareAmount = dto.FareAmount,
        PayerName = dto.PayerName.Trim(),
        PaymentMethod = dto.PaymentMethod,
        PayerPhone = dto.PayerPhone.Trim(),
        // Metadata
        CreatedAt = DateTime.UtcNow
    };

    private static void ApplyUpdateDto(RideRequest e, RideRequestUpdateDto dto)
    {
        e.CustomerName = dto.CustomerName.Trim();
        e.CustomerPhone = dto.CustomerPhone.Trim();
        e.PickupLocation = dto.PickupLocation.Trim();
        e.DropoffLocation = dto.DropoffLocation.Trim();
        e.VehicleType = dto.VehicleType.Trim();  // string mô tả
        e.SeatCount = dto.SeatCount;
        e.RequesterName = dto.RequesterName.Trim();
        e.RequesterPhone = dto.RequesterPhone.Trim();
        e.FareAmount = dto.FareAmount;
        e.PayerName = dto.PayerName.Trim();
        e.PaymentMethod = dto.PaymentMethod;
        e.PayerPhone = dto.PayerPhone.Trim();
        // CreatedAt giữ nguyên
    }

    private static RideRequestReadDto ToReadDto(RideRequest e) => new()
    {
        Id = e.Id,
        CustomerName = e.CustomerName,
        CustomerPhone = e.CustomerPhone,
        PickupLocation = e.PickupLocation,
        DropoffLocation = e.DropoffLocation,
        VehicleType = e.VehicleType,
        SeatCount = e.SeatCount,
        RequesterName = e.RequesterName,
        RequesterPhone = e.RequesterPhone,
        FareAmount = e.FareAmount,
        PayerName = e.PayerName,
        PaymentMethod = e.PaymentMethod,
        PayerPhone = e.PayerPhone,
        CreatedAt = e.CreatedAt,
        UpdatedAt = e.UpdatedAt
    };
}
