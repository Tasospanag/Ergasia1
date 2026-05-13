using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.Models;

namespace Backend.Controllers
{
[ApiController]
[Route("api")]
public class RecordsController : ControllerBase
{
    private readonly AppDbContext _context;

    public RecordsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("fetchallrecords")]
    public async Task<IActionResult> FetchAllRecords(
        int page = 1,
        int pageSize = 5,
        string sortBy = "id",
        string sortDirection = "asc",
        string? search = null,
        bool? activeOnly = null,
        DateTime? fromDate = null,
        DateTime? toDate = null)
    {
        var query = _context.SampleRecords.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search));

        if (activeOnly.HasValue)
            query = query.Where(x => x.Activation == activeOnly);

        if (fromDate.HasValue)
            query = query.Where(x => x.Date >= fromDate);

        if (toDate.HasValue)
            query = query.Where(x => x.Date <= toDate);

        query = (sortBy.ToLower(), sortDirection.ToLower()) switch
        {
            ("name", "desc") => query.OrderByDescending(x => x.Name),
            ("name", _) => query.OrderBy(x => x.Name),
            ("date", "desc") => query.OrderByDescending(x => x.Date),
            ("date", _) => query.OrderBy(x => x.Date),
            ("activation", "desc") => query.OrderByDescending(x => x.Activation),
            ("activation", _) => query.OrderBy(x => x.Activation),
            ("id", "desc") => query.OrderByDescending(x => x.Id),
            _ => query.OrderBy(x => x.Id)
        };

        var total = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new PagedResult<SampleRecord>
        {
            Items = items,
            TotalItems = total,
            Page = page,
            PageSize = pageSize
        });
    }

    [HttpPost("newrecord")]
    public async Task<IActionResult> NewRecord([FromBody] SampleRecord record)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        _context.SampleRecords.Add(record);
        await _context.SaveChangesAsync();
        return Ok(record);
    }

    [HttpPut("updaterecord/{id}")]
    public async Task<IActionResult> UpdateRecord(int id, [FromBody] SampleRecord updated)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var record = await _context.SampleRecords.FindAsync(id);
        if (record == null) return NotFound();

        record.Name = updated.Name;
        record.Date = updated.Date;
        record.Activation = updated.Activation;

        await _context.SaveChangesAsync();
        return Ok(record);
    }

    [HttpDelete("deleterecord/{id}")]
    public async Task<IActionResult> DeleteRecord(int id)
    {
        var record = await _context.SampleRecords.FindAsync(id);
        if (record == null) return NotFound();

        _context.SampleRecords.Remove(record);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
}