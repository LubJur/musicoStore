using Application.DTOs;
using Application.DTOs.User;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IUserService userService) : BaseController
{
    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await userService.GetByIdAsync(id);
        return !result.Success ? FromServiceErrorResult(result) : Ok(result.Data);
    }

    [HttpGet]
    [Route("fetchAll")]
    public async Task<IActionResult> Fetch()
    {
        var result = await userService.GetAllAsync();
        return !result.Success ? FromServiceErrorResult(result) : Ok(result.Data);
    }

    [HttpPost]
    [Route("create")]
    public async Task<IActionResult> Create(UserCreateUpdateDto model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await userService.CreateUserAsync(model);
        return !result.Success ? FromServiceErrorResult(result) : Ok(result.Data);
    }

    [HttpPut]
    [Route("update/{id}")]
    public async Task<IActionResult> Update(int id, UserCreateUpdateDto model)
    {
        var result = await userService.UpdateUserAsync(id, model);
        return !result.Success ? FromServiceErrorResult(result) : Ok();
    }

    [HttpDelete]
    [Route("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await userService.DeleteAsync(id);
        return !result.Success ? FromServiceErrorResult(result) : NoContent();
    }

    [HttpGet]
    [Route("{userId}/address")]
    public async Task<IActionResult> GetUserAddress(int userId)
    {
        var result = await userService.GetUserAddress(userId);
        return !result.Success ? FromServiceErrorResult(result) : Ok(result.Data);
    }

    [HttpPut]
    [Route("{userId}/address")]
    public async Task<IActionResult> UpdateUserAddress(int userId, AddressDto model)
    {
        var result = await userService.UpdateUserAddress(userId, model);
        return !result.Success ? FromServiceErrorResult(result) : Ok();
    }
}