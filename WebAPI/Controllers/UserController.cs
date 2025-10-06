using DataAccessLayer.Data;
using Application.DTOs;
using Application.Services;
using Domain.Models;
using Infrastructure.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
public class UserController(IUserService userService) : Controller
{

    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await userService.GetByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        return Ok(user);
    }
    
    /*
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
        return Ok(new User()
        {
            Id = created.Entity.Id,
            Email = created.Entity.Email,
            Name = created.Entity.Name,
            Surname = created.Entity.Surname,
            Role = created.Entity.Role,
            Created = created.Entity.Created,
        });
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

    [HttpPatch]
    [Route("update/{id}")]
    public async Task<IActionResult> Update(int id, UserDto model)
    {
        var found =  await _userRepository.GetById(id);
        if (found == null)
        {
            return NotFound("Create a new user instead");
        }

        found.Name = model.Name;
        found.Surname = model.Surname;
        found.Email = model.Email;
        found.Role = model.Role;
        await _userRepository.SaveAsync();

        return Ok();
    }

    [HttpDelete]
    [Route("delete/{id}")]
    public async Task<IActionResult> Update(int id)
    {
        var found =  await _userRepository.GetById(id);
        if (found == null)
        {
            return NotFound("User not found");
        }
        _userRepository.Delete(found);
        await _userRepository.SaveAsync();

        return Ok();
    }
    */
}
