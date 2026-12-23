namespace FleetCare.Api.Models
{
    public enum Priority { Low, Medium, High }
    public enum IncidentStatus { Open, InProgress, Resolved }

    public class Incident
    {
        public int Id { get; set; }
        public required string VehiclePlate { get; set; }
        public required string Description { get; set; }
        public string? Category { get; set; }
        public Priority Priority { get; set; } = Priority.Medium;
        public IncidentStatus Status { get; set; } = IncidentStatus.Open;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
