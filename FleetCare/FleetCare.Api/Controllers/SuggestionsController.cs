using FleetCare.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;

namespace FleetCare.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SuggestionsController(IChatClient chat) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<IncidentSuggestion>> Suggest(
        SuggestRequest request, CancellationToken ct)
    {
        List<ChatMessage> messages =
        [
            new(ChatRole.System,
                "Tu analyses des incidents automobiles. Réponds en français. " +
                "Category : Moteur, Freinage, Pneus, Électricité, Carrosserie ou Autre. " +
                "Summary : une phrase courte. " +
                "Priority : High si la sécurité est en jeu (freins, direction, pneus), " +
                "Medium si le véhicule roule mais doit être réparé, Low pour l'esthétique."),
            new(ChatRole.User, request.Description)
        ];

        var response = await chat.GetResponseAsync<IncidentSuggestion>(
            messages, cancellationToken: ct);

        return response.TryGetResult(out var suggestion)
            ? suggestion
            : Problem("L'IA n'a pas fourni de réponse exploitable.");
    }
}
