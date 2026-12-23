using FleetCare.Api.Models;

namespace FleetCare.Api.Dtos;

public record SuggestRequest(string Description);

public record IncidentSuggestion(string Category, Priority Priority, string Summary);