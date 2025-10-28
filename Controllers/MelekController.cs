using MelekProject.API.Dtos;
using MelekProject.API.Services;
using Microsoft.AspNetCore.Mvc;
using TableComponent.Entities;
using TableComponent.Extensions;

namespace MelekProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MelekController : ControllerBase
    {
        private readonly MelekService _service;
        private readonly GetQueryHelper _getQueryHelper;

        public MelekController(MelekService service, GetQueryHelper getQueryHelper)
        {
            _service = service;
            _getQueryHelper = getQueryHelper;
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAll([FromQuery] TableQueryRequest tableRequest)
        {
            var result = await _getQueryHelper.GetQuery(tableRequest);
            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Create([FromBody] CreateMelekDto dto)
        {
            if (dto == null)
                return BadRequest("Request body cannot be null.");

            await _service.CreateAsync(dto);
            return Ok(new { message = "Melek created successfully." });
        }

        [HttpPut("[action]")]
        public async Task<IActionResult> Update([FromBody] UpdateMelekDto dto)
        {
            if (dto == null)
                return BadRequest("Request body cannot be null.");

            await _service.UpdateAsync(dto);
            return Ok(new { message = "Melek updated successfully." });
        }

        [HttpDelete("[action]")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return Ok(new { message = "Melek deleted successfully." });
        }
    }
}