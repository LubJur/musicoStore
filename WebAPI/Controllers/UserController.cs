using DataAccessLayer.Data;
using Application.DTOs;
using Domain.Models;
using Infrastructure.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Controllers;

[Route("[controller]")]
public class UserController(MusicoDbContext dbContext) : Controller
{
    private readonly UserRepository _userRepository = new UserRepository(dbContext);

    [HttpPut]
    [Route("create")]
    public async Task<IActionResult> Create(UserDto model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var user = new User()
        {
            Email = model.Email,
            Name = model.Name,
            Surname = model.Surname,
        };

        var created = await _userRepository.Add(user);
        await _userRepository.SaveAsync();
        var result = new User()
        {
            Id = created.Entity.Id,
            Email = created.Entity.Email,
            Name = created.Entity.Name,
            Surname = created.Entity.Surname,
            Role = created.Entity.Role,
            Created = created.Entity.Created,
        };
        
        return Ok(result);
    }
    
    
    [HttpGet]
    [Route("fetch")]
    public async Task<IActionResult> Fetch()
    {
        var users = from u in await _userRepository.GetAllAsync() 
            select new UserDto()
            {
                Email = u.Email,
                Name = u.Name,
                Surname = u.Surname,
                Role = u.Role,
            };
        
        return Ok(users);
    }
    
    
}
