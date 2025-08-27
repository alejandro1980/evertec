using evertec.Application.Interfaces;
using evertec.Application.Dtos;
using Microsoft.AspNetCore.Mvc;
using evertec.Application.Dtos;
using evertec.Application.Interfaces;

namespace evertec.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CardsController : ControllerBase
{
    private readonly ICardService _cardService;

    public CardsController(ICardService cardService)
    {
        _cardService = cardService;
    }

    // GET api/cards/{id}
    [HttpGet()]
    public async Task<ActionResult<IEnumerable<CardGridItemDto>>> GetAllCards(
    string? documento,
    int? estadoId,
    int page = 1,
    int pageSize = 10,
    CancellationToken ct = default)
{
    var (items, total) = await _cardService.GetCardsAsync(documento, estadoId, page, pageSize, ct);
    Response.Headers.Add("X-Total-Count", total.ToString());
    return Ok(items);
}

    [HttpGet("by-client/{clientId:int}")]
    public async Task<ActionResult<CardGridItemDto>> GetCardByClientId(int clientId, CancellationToken ct)
    {
        var card = await _cardService.GetCardByClientIdAsync(clientId, ct);

        if (card is null)
            return NotFound($"No se encontraron tarjetas para el cliente {clientId}");

        return Ok(card);
    }

    // GET api/cards/{id}/history
    [HttpGet("{id}/history")]
    public async Task<ActionResult<IEnumerable<CardHistoryItemDto>>> GetHistory(int id, CancellationToken ct)
    {
        var history = await _cardService.GetHistoryAsync(id, ct);
        return Ok(history);
    }
    [HttpPut("{cardId}/state")]
    public async Task<IActionResult> UpdateCardState(int cardId, [FromBody] UpdateCardStateDto request, CancellationToken ct)
    {
        try
        {
            await _cardService.ChangeStateAsync(cardId, request.NewStateId, ct);
            return Ok(new { Message = "Estado actualizado correctamente" });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

}