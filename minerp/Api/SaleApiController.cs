using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.DTO;
using MiniERP.Infrastructure;
using MiniERP.Services;

namespace MiniERP.Controllers.Api.v1;

[ApiController]
[Route("api/v1/sales")]
[Authorize(Policy = Policies.RequireConfirmedAndActive)]
public sealed class SalesController : ControllerBase
{
    private readonly ISalesService _svc;
    public SalesController(ISalesService svc) => _svc = svc;

    [HttpPost]
    public async Task<ActionResult<SaleReadDto>> Create([FromBody] SaleCreateDto dto, CancellationToken ct)
    {
        var sale = await _svc.CreateSaleAsync(dto, ct);
        return CreatedAtAction(nameof(Get), new { id = sale.Id }, sale);
    }

    [HttpGet("{id:guid}")]
    public ActionResult<object> Get(Guid id) => NotFound(); // implement read flow as needed
}
