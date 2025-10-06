using Application.Abstractions;
using Application.DTOs;
using Domain.Models;
using Infrastructure.Repository;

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
        if (user == null)
            return null;

        return new UserDto()
        {
            Email = user.Email,
            Name = user.Name,
            Surname = user.Surname,
            Role = user.Role,
        };
    }

    public Task<UserDto?> CreateUserAsync(UserDto userDto)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateUserAsync(int id, UserDto userDto)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }
    
    public Task SaveAsync(bool save)
    {
        throw new NotImplementedException();
    }
}