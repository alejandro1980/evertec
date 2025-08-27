using evertec.Application.Interfaces;
using evertec.Domain.Enums;
using evertec.Application.Interfaces;
using evertec.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Evertec.Cards.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatesController : ControllerBase
{
    private readonly ICardService _cardService;

    public StatesController(ICardService cardService)
    {
        _cardService = cardService;
    }

    // GET api/states
    [HttpGet]
    public ActionResult<IEnumerable<object>> GetAll()
    {
        // Retornamos los estados activos del enum CARD_STATE
        var states = Enum.GetValues<CardState>()
                         .Select(s => new { Id = (int)s, Name = s.ToString() })
                         .ToList();
        return Ok(states);
    }
}