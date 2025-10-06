using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.Models;
using MiniERP.Services;

namespace MiniERP.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PurchaseApiController : ControllerBase
    {
        private readonly IPurchaseService _service;
        private readonly ILogger<PurchaseApiController> _logger;

        public PurchaseApiController(IPurchaseService service, ILogger<PurchaseApiController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _service.GetAllAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null)
                return NotFound();

            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Purchase model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.CreateAsync(model);
            if (!result)
                return StatusCode(500, "Failed to create.");

            return CreatedAtAction(nameof(Get), new { id = model.Id }, model);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Purchase model)
        {
            if (id != model.Id)
                return BadRequest("ID mismatch.");

            var result = await _service.UpdateAsync(model);
            if (!result)
                return StatusCode(500, "Failed to update.");

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}