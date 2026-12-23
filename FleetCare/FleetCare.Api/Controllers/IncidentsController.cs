using FleetCare.Api.Data;
using FleetCare.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static FleetCare.Api.Dtos.IncidentDtos;

namespace FleetCare.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IncidentsController(FleetCareDbContext db) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<Incident>>> GetAll() =>
       await db.Incidents.AsNoTracking()
           .OrderByDescending(i => i.CreatedAt)
           .ToListAsync();

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Incident>> GetById(int id)
        {
            var incident = await db.Incidents.FindAsync(id);
            return incident is null ? NotFound() : incident;
        }

        [HttpPost]
        public async Task<ActionResult<Incident>> Create(CreateIncidentDto dto)
        {
            var incident = new Incident
            {
                VehiclePlate = dto.VehiclePlate,
                Description = dto.Description,
                Category = dto.Category,
                Priority = dto.Priority
            };
            db.Incidents.Add(incident);
            await db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = incident.Id }, incident);
        }

        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateStatusDto dto)
        {
            var incident = await db.Incidents.FindAsync(id);
            if (incident is null) return NotFound();

            incident.Status = dto.Status;
            await db.SaveChangesAsync();
            return NoContent();
        }
    }
}
