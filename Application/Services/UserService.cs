using Application.Abstractions;
using Application.DTOs;
using Domain.Models;
using Infrastructure.Repository;
using Mapster;

namespace Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    
    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await _userRepository.GetById(id);
        return user?.Adapt<UserDto>();
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        var users = await _userRepository.GetAllAsync();
        return users.Adapt<List<UserDto>>();
    }

    public async Task<UserDto?> CreateUserAsync(UserDto userDto)
    {
        var newUser = userDto.Adapt<User>();
        var user = await _userRepository.Add(newUser);
        return user.Entity.Adapt<UserDto>();
    }

    public async Task<bool> UpdateUserAsync(int id, UserDto userDto)
    {
        var found = await _userRepository.GetById(id);
        if (found == null)
            return false;
        
        found.Email = userDto.Email;
        found.Name = userDto.Name;
        found.Surname = userDto.Surname;
        found.Role = userDto.Role;
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var found = await _userRepository.GetById(id);
        if (found == null)
            return false;
        
        _userRepository.Delete(found);
        return true;
    }
    
    public async Task SaveAsync(bool save)
    {
        await _userRepository.SaveAsync();
    }
}