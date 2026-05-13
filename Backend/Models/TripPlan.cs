namespace Backend.Models;

public class TripPlan
{
    public int Id { get; set; }

    public string Destination { get; set; } = string.Empty;

    public DateTime TravelDate { get; set; }

    public int Travelers { get; set; }

    public decimal Budget { get; set; }

    public string Status { get; set; } = "Planned";

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}