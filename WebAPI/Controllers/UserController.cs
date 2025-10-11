using Application.DTOs;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IUserService userService) : ControllerBase
{

    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await userService.GetByIdAsync(id);
        if (user == null)
            return NotFound();

        return Ok(user);
    }
    
    [HttpGet]
    [Route("fetchAll")]
    public async Task<IActionResult> Fetch()
    {
        var users = await userService.GetAllAsync();
        return Ok(users);
    }
    
    [HttpPost]
    [Route("create")]
    public async Task<IActionResult> Create(UserDto model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await userService.CreateUserAsync(model);
        
        return Ok(user);
    }
    
    [HttpPatch]
    [Route("update/{id}")]
    public async Task<IActionResult> Update(int id, UserDto model)
    {
        var updated = await userService.UpdateUserAsync(id, model);
        if (!updated)
            return NotFound();
        
        return Ok();
    }
    
    [HttpDelete]
    [Route("delete/{id}")]
    public async Task<IActionResult> Update(int id)
    {
        var found = await userService.DeleteAsync(id);
        if (!found)
            return NotFound();

        return Ok();
    }
    
    [HttpGet]
    [Route("{userId}/address")]
    public async Task<IActionResult> GetUserAddress(int userId)
    {
        var address = await userService.GetUserAddress(userId);
        if (address == null)
            return NotFound();

        return Ok(address);
    }
    
    [HttpPut]
    [Route("{userId}/address")]
    public async Task<IActionResult> UpdateUserAddress(int userId, AddressDto model)
    {
        
        var updated = await userService.UpdateUserAddress(userId, model);
        if (!updated)
            return NotFound();
        
        return Ok();
    }
}
