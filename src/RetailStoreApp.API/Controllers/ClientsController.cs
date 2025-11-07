using MediatR;
using Microsoft.AspNetCore.Mvc;
using RetailStoreApp.Application.Queries;

namespace RetailStoreApp.API.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController(IMediator mediator) : ControllerBase
{
    [HttpGet("birthdays")]
    public async Task<IActionResult> GetBirthdayClients([FromQuery] DateTime date)
    {
        var result = await mediator.Send(new GetBirthdayClientsQuery(date));
        return Ok(result);
    }

    [HttpGet("recent")]
    public async Task<IActionResult> GetRecentClients([FromQuery] int days)
    {
        if (days <= 0) return BadRequest("Days parameter must be greater than 0");

        var result = await mediator.Send(new GetRecentClientsQuery(days));
        return Ok(result);
    }

    [HttpGet("{id:int}/category-statistics")]
    public async Task<IActionResult> GetClientCategoryStatistics(int id)
    {
        var result = await mediator.Send(new GetClientCategoryStatisticsQuery(id));
        return Ok(result);
    }
}
