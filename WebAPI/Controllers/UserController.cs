using DataAccessLayer.Data;
using Application.DTOs;
using Domain.Models;
using Infrastructure.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Controllers;

public class UserController(MusicoDbContext dbContext) : Controller
{
    private readonly UserRepository _userRepository = new UserRepository(dbContext);
    
    [HttpGet]
    [Route("[controller]")]
    public async Task<IActionResult> Fetch()
    {
        var users = from u in await _userRepository.GetAllAsync() 
            select new UserDto()
            {
                Id = u.Id,
                Email = u.Email,
                Name = u.Name,
                Surname = u.Surname,
                Created = u.Created,
                Role = u.Role,
            };
        
        return Ok(users);
    }
    
    
}
