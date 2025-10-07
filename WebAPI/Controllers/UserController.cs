using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IUserService userService) : Controller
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
    
    [HttpPut]
    [Route("create")]
    public async Task<IActionResult> Create(UserDto model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await userService.CreateUserAsync(model);
        await userService.SaveAsync(true);
        
        return Ok(user);
    }
    
    [HttpPatch]
    [Route("update/{id}")]
    public async Task<IActionResult> Update(int id, UserDto model)
    {
        var updated = await userService.UpdateUserAsync(id, model);
        if (!updated)
            return NotFound();
        
        await userService.SaveAsync(true);
        return Ok();
    }
    
    [HttpDelete]
    [Route("delete/{id}")]
    public async Task<IActionResult> Update(int id)
    {
        var found = await userService.DeleteAsync(id);
        if (!found)
            return NotFound();
        
        await userService.SaveAsync(true);
        return Ok();
    }
}
