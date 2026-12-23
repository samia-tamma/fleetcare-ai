using FleetCare.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace FleetCare.Api.Dtos
{
    public class IncidentDtos
    {
        public record CreateIncidentDto(
        [Required, StringLength(15)] string VehiclePlate,
        [Required, StringLength(2000)] string Description,
        [StringLength(50)] string? Category = null,
        Priority Priority = Priority.Medium);

        public record UpdateStatusDto(IncidentStatus Status);

    }
}
