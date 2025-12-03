using Application.DTOs.Product;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController(IProductService service) : BaseController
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

        [HttpGet]
        [Route("filter")]
        public async Task<IActionResult> FilteredFetch([FromQuery] ProductQueryParameters parameters)
        {
            var entities = await service.GetFilteredAsync(parameters);
            return entities.Success 
                ? Ok(entities.Data) 
                : NotFound();
        }

        [HttpPut]
        [Route("create")]
        public async Task<IActionResult> Create(ProductCreateUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await service.CreateAsync(dto);
            return !result.Success ? FromServiceErrorResult(result) : Ok(result.Data);
        }

        [HttpPatch]
        [Route("update/{id}")]
        public async Task<IActionResult> Update(int id, ProductCreateUpdateDto dto)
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