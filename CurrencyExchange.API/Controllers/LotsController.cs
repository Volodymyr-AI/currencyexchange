using CurrencyExchange.API.Services;
using CurrencyExchange.Models;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyExchange.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LotsController : ControllerBase
{
    private readonly IQueueService _queueService;

    public LotsController(IQueueService queueService)
    {
        _queueService = queueService;
    }

    /// <summary>Place a new lot for selling currency.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateLot([FromBody] CreateLotRequest request)
    {
        await _queueService.AddLotAsync(request);
        return Ok(new { message = "Lot placed successfully. It will be available for 24 hours." });
    }

    /// <summary>Get available lots for a specific currency type (up to 10).</summary>
    [HttpGet("{currencyType}")]
    [ProducesResponseType(typeof(List<LotResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<LotResponse>>> GetLots(CurrencyType currencyType)
    {
        var lots = await _queueService.GetLotsByCurrencyAsync(currencyType);
        return Ok(lots);
    }

    /// <summary>Buy a lot by its ID, removing it from the queue.</summary>
    [HttpPost("{lotId:guid}/buy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> BuyLot(Guid lotId)
    {
        var success = await _queueService.BuyLotAsync(lotId);

        if (!success)
            return NotFound(new { message = "Lot not found or already purchased." });

        return Ok(new { message = "Lot purchased successfully." });
    }
}
