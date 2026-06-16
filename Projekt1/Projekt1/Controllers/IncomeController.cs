using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projekt1.Models;
using Projekt1.Exceptions;
using Projekt1.Exceptions;
using Projekt1.Services;

namespace Projekt1.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class IncomeController : ControllerBase
{
    private readonly IIncomeService _incomeService;
    
    public IncomeController(IIncomeService incomeService)
    {
        _incomeService = incomeService;
    }

    [HttpGet("current")]
    public async Task<IActionResult> GetCurrent([FromQuery] int? id, [FromQuery] string currency)
    {
        try
        {
            var res = await _incomeService.GetCurrentIncomeAsync(id,currency);
            return Ok(res);
        }
        catch (ConflictException e)
        {
            return Conflict(e.Message);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpGet("predicted")]
    public async Task<IActionResult> GetPredicted([FromQuery] int? id, [FromQuery] string currency)
    {
        try
        {
            var res = await _incomeService.GetPredictedIncomeAsync(id,currency);
            return Ok(res);
        }
        catch (ConflictException e)
        {
            return Conflict(e.Message);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}