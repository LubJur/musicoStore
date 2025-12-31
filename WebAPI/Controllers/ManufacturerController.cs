using Application.DTOs.Manufacturer;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ManufacturerController(IManufacturerService service) : BaseController
    {
        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await service.GetByIdAsync(id);
            return !result.Success ? FromServiceErrorResult(result) : Ok(result.Data);
        }

        [HttpGet]
        [Route("fetchAll")]
        public async Task<IActionResult> Fetch()
        {
            var result = await service.GetAllAsync();
            return !result.Success ? FromServiceErrorResult(result) : Ok(result.Data);
        }

        [HttpPut]
        [Route("create")]
        public async Task<IActionResult> Create(ManufacturerBaseDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await service.CreateAsync(dto);
            return !result.Success ? FromServiceErrorResult(result) : Ok(result.Data);
        }

        [HttpPatch]
        [Route("update/{id}")]
        public async Task<IActionResult> Update(int id, ManufacturerBaseDto dto)
        {
            var result = await service.UpdateAsync(id, dto);
            return !result.Success ? FromServiceErrorResult(result) : Ok();
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await service.DeleteAsync(id);
            return !result.Success ? FromServiceErrorResult(result) : NoContent();
        }
    }
}