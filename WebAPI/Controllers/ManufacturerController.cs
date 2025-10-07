using Application.DTOs;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ManufacturerController(IManufacturerService service) : Controller
    {
        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var entity = await service.GetByIdAsync(id);
            if (entity == null)
                return NotFound();

            return Ok(entity);
        }

        [HttpGet]
        [Route("fetchAll")]
        public async Task<IActionResult> Fetch()
        {
            var entities = await service.GetAllAsync();
            return Ok(entities);
        }

        [HttpPut]
        [Route("create")]
        public async Task<IActionResult> Create(ManufacturerDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await service.CreateAsync(dto);

            return Ok(created);
        }

        [HttpPatch]
        [Route("update/{id}")]
        public async Task<IActionResult> Update(int id, ManufacturerDto dto)
        {
            var updated = await service.UpdateAsync(id, dto);
            if (!updated)
                return NotFound();

            return Ok();
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public async Task<IActionResult> Update(int id)
        {
            var found = await service.DeleteAsync(id);
            if (!found)
                return NotFound();

            return Ok();
        }
    }
}
