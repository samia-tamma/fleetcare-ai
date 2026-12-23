using FleetCare.Api.Controllers;
using FleetCare.Api.Data;
using FleetCare.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static FleetCare.Api.Dtos.IncidentDtos;

namespace FleetCare.Tests
{
    public class IncidentsControllerTests
    {
        private static FleetCareDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<FleetCareDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

        [Test]
        public async Task Create_SavesCategoryAndPriority()
        {
            using var db = CreateDb();
            var controller = new IncidentsController(db);

            await controller.Create(new CreateIncidentDto(
                "AB-123-CD", "Frein mou", "Freinage", Priority.High));

            var saved = await db.Incidents.SingleAsync();
            Assert.That(saved.Category, Is.EqualTo("Freinage"));
            Assert.That(saved.Priority, Is.EqualTo(Priority.High));
            Assert.That(saved.Status, Is.EqualTo(IncidentStatus.Open));
        }

        [Test]
        public async Task GetById_UnknownId_ReturnsNotFound()
        {
            using var db = CreateDb();
            var controller = new IncidentsController(db);

            var result = await controller.GetById(999);

            Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
        }

    }
}
