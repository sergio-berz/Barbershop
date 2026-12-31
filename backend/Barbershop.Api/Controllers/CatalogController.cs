using Barbershop.Api.Contracts;
using Barbershop.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace Barbershop.Api.Controllers;

[ApiController]
[Route("api/catalog")]
public sealed class CatalogController(CatalogService catalog) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<CatalogResponse>> Get(CancellationToken token)
    {
        try
        {
            return Ok(await catalog.GetAsync(token));
        }
        catch (Exception error) when (error.GetBaseException() is System.Net.Sockets.SocketException
            || error is NpgsqlException { IsTransient: true }
            || error.InnerException is NpgsqlException { IsTransient: true })
        {
            return Problem("The catalog is temporarily unavailable.", statusCode: 503);
        }
    }
}
