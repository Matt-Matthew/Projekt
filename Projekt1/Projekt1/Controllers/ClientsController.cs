using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projekt1.DTOs;
using Projekt1.Exceptions;
using Projekt1.Services;
namespace Projekt1.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _clientService;
    
    public ClientsController(IClientService clientService)
    {
        _clientService = clientService;
    }

    [HttpPost("person")]
    public async Task<ActionResult> CreatePerson([FromBody] CreatePersonDto dto)
    {
        try
        {
            await _clientService.CreatePersonAsync(dto);
            return Ok();
        }
        catch (ConflictException e)
        {
            return Conflict(e.Message);
        }
    }

    [HttpPost("company")]
    public async Task<ActionResult> CreateCompany([FromBody] CreateCompanyDto dto)
    {
        try
        {
            await _clientService.CreateCompanyAsync(dto);
            return Ok();
        }
        catch (ConflictException e)
        {
            return Conflict(e.Message);
        }
    }
    
    [Authorize(Roles = "Admin")]
    [HttpPut("person/{id}")]
    public async Task<ActionResult> UpdatePerson(int id,UpdatePersonDto dto)
    {
        try
        {
            await _clientService.UpdatePersonAsync(id,dto);
            return Ok();
        }
        catch (Exception e)
        {
            return NotFound(e.Message);
        }
    }
    
    [Authorize(Roles = "Admin")]
    [HttpPut("company/{id}")]
    public async Task<ActionResult> UpdateCompany(int id, UpdateCompanyDto dto)
    {
        try
        {
            await _clientService.UpdateCompanyAsync(id,dto);
            return Ok();
        }
        catch (Exception e)
        {
            return NotFound(e.Message);
        }
    }
    
    [Authorize(Roles = "Admin")]
    [HttpDelete("person/{id}")]
    public async Task<ActionResult> DeletePerson(int id)
    {
        try
        {
            await _clientService.DeletePersonAsync(id);
            return NoContent();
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
    
    
}