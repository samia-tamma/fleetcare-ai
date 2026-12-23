using FleetCare.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FleetCare.Api.Data
{
    public class FleetCareDbContext(DbContextOptions<FleetCareDbContext> options)
    : DbContext(options)
    {
        public DbSet<Incident> Incidents => Set<Incident>();
    }
}
