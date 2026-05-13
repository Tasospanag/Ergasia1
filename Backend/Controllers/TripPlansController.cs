using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TripPlansController : ControllerBase
{
    private readonly AppDbContext _db;

    public TripPlansController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetTrips(
        int page = 1,
        int pageSize = 6,
        string sortBy = "travelDate",
        string sortDirection = "asc",
        string? search = null,
        string? status = null)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);

        IQueryable<TripPlan> query = _db.TripPlans.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            string term = search.ToLower();

            query = query.Where(t =>
                t.Destination.ToLower().Contains(term) ||
                (t.Notes != null && t.Notes.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(status) && status != "All")
        {
            query = query.Where(t => t.Status == status);
        }

        bool desc = sortDirection.ToLower() == "desc";

        query = sortBy.ToLower() switch
        {
            "destination" => desc
                ? query.OrderByDescending(t => t.Destination)
                : query.OrderBy(t => t.Destination),

            "traveldate" => desc
                ? query.OrderByDescending(t => t.TravelDate)
                : query.OrderBy(t => t.TravelDate),

            "travelers" => desc
                ? query.OrderByDescending(t => t.Travelers)
                : query.OrderBy(t => t.Travelers),

            "budget" => desc
                ? query.OrderByDescending(t => t.Budget)
                : query.OrderBy(t => t.Budget),

            "status" => desc
                ? query.OrderByDescending(t => t.Status)
                : query.OrderBy(t => t.Status),

            _ => desc
                ? query.OrderByDescending(t => t.Id)
                : query.OrderBy(t => t.Id)
        };

        int totalItems = await query.CountAsync();

        List<TripPlan> items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new
        {
            items,
            totalItems
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTripById(int id)
    {
        TripPlan? trip = await _db.TripPlans.FindAsync(id);

        if (trip is null)
        {
            return NotFound();
        }

        return Ok(trip);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTrip(TripPlanRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Destination))
        {
            return BadRequest(new { destination = "Destination is required" });
        }

        if (request.Travelers < 1)
        {
            return BadRequest(new { travelers = "Travelers must be at least 1" });
        }

        if (request.Budget < 0)
        {
            return BadRequest(new { budget = "Budget cannot be negative" });
        }

        if (string.IsNullOrWhiteSpace(request.Status))
        {
            return BadRequest(new { status = "Status is required" });
        }

        TripPlan trip = new()
        {
            Destination = request.Destination.Trim(),
            TravelDate = request.TravelDate,
            Travelers = request.Travelers,
            Budget = request.Budget,
            Status = request.Status.Trim(),
            Notes = request.Notes?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _db.TripPlans.Add(trip);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTripById), new { id = trip.Id }, trip);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTrip(int id, TripPlanRequest request)
    {
        TripPlan? trip = await _db.TripPlans.FindAsync(id);

        if (trip is null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(request.Destination))
        {
            return BadRequest(new { destination = "Destination is required" });
        }

        if (request.Travelers < 1)
        {
            return BadRequest(new { travelers = "Travelers must be at least 1" });
        }

        if (request.Budget < 0)
        {
            return BadRequest(new { budget = "Budget cannot be negative" });
        }

        if (string.IsNullOrWhiteSpace(request.Status))
        {
            return BadRequest(new { status = "Status is required" });
        }

        trip.Destination = request.Destination.Trim();
        trip.TravelDate = request.TravelDate;
        trip.Travelers = request.Travelers;
        trip.Budget = request.Budget;
        trip.Status = request.Status.Trim();
        trip.Notes = request.Notes?.Trim();

        await _db.SaveChangesAsync();

        return Ok(trip);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTrip(int id)
    {
        TripPlan? trip = await _db.TripPlans.FindAsync(id);

        if (trip is null)
        {
            return NotFound();
        }

        _db.TripPlans.Remove(trip);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}

public class TripPlanRequest
{
    public string Destination { get; set; } = string.Empty;

    public DateTime TravelDate { get; set; }

    public int Travelers { get; set; }

    public decimal Budget { get; set; }

    public string Status { get; set; } = "Planned";

    public string? Notes { get; set; }
}