using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projekt1.DTOs;
using Projekt1.Models;
using Projekt1.Exceptions;
using Projekt1.Services;
namespace Projekt1.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SubscriptionsController : ControllerBase
{
    private readonly ISubscriptionService _subscriptionService;
    
    public SubscriptionsController(ISubscriptionService subscriptionService)
    {
        _subscriptionService = subscriptionService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateSubscription([FromBody] CreateSubscriptionDto dto)
    {
        try
        {
            await _subscriptionService.CreateSubscriptionAsync(dto);
            return Created();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (ConflictException e)
        {
            return Conflict(e.Message);
        }
    }

    [HttpPost("pay")]
    public async Task<IActionResult> PaySubscription([FromBody] PaySubscriptionDto dto)
    {
        try
        {
            await _subscriptionService.PaySubscriptionAsync(dto);
            return Ok();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch(ConflictException e)
        {
            return Conflict(e.Message);
        }
    }
    
}