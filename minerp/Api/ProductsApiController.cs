using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.DTO;
using MiniERP.Infrastructure;
using MiniERP.Services;

namespace MiniERP.Controllers.Api.v1;

[ApiController]
[Route("api/v1/products")]
[Authorize(Policy = Policies.RequireConfirmedAndActive)]
public sealed class ProductsController : ControllerBase
{
    private readonly IInventoryService _svc;

    public ProductsController(IInventoryService svc) => _svc = svc;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductReadDto>>> List([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await _svc.ListProductsAsync(page, pageSize, ct);
        Response.Headers["X-Total-Count"] = result.TotalCount.ToString();
        return Ok(result.Items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductReadDto>> Get(Guid id, CancellationToken ct)
        => Ok(await _svc.GetProductAsync(id, ct));

    [HttpPost]
    [Authorize(Policy = Policies.AdminWith2FA)]
    public async Task<ActionResult<ProductReadDto>> Create([FromBody] ProductCreateDto dto, CancellationToken ct)
    {
        var created = await _svc.CreateProductAsync(dto, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.Admin + "," + Roles.Manager)]
    public async Task<ActionResult<ProductReadDto>> Update(Guid id, [FromBody] ProductUpdateDto dto, CancellationToken ct)
        => Ok(await _svc.UpdateProductAsync(id, dto, ct));

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(Guid id, [FromHeader(Name = "If-Match")] string? etagBase64, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(etagBase64)) return BadRequest("Missing If-Match RowVersion");
        var rowVersion = Convert.FromBase64String(etagBase64);
        await _svc.DeleteProductAsync(id, rowVersion, ct);
        return NoContent();
    }
}
