using System.Threading.Tasks;
using HotelBediaX.API.DTOs;
using HotelBediaX.API.Services;
using HotelBediaX.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace HotelBediaX.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DestinationsController : ControllerBase
    {
        private readonly IDestinationService _service;
        public DestinationsController(IDestinationService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50,
            [FromQuery] string? q = null,
            [FromQuery] string? countryCode = null,
            [FromQuery] DestinationType? type = null,
            [FromQuery] string sortBy = "LastModif",
            [FromQuery] string sortDir = "desc")
        {
            var (total, items) = await _service.GetAsync(page, pageSize, q, countryCode, type, sortBy, sortDir);
            return Ok(new { total, page, pageSize, items });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DestinationCreateDto dto)
        {
            var entity = new Destination
            {
                Name = dto.Name,
                Description = dto.Description ?? string.Empty,
                CountryCode = dto.CountryCode,
                Type = dto.Type
            };

            var created = await _service.CreateAsync(entity);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Destination dto)
        {
            var ok = await _service.UpdateAsync(id, dto);
            if (!ok) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _service.DeleteAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}
