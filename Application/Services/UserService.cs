using Application.Abstractions;
using Application.DTOs;
using Application.Services.Interfaces;
using Domain.Models;
using Mapster;

namespace Application.Services;

public class UserService : IUserService
{
    private readonly IRepository<User> _userRepository;

    public UserService(IRepository<User> userRepository)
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
        newUser.Address = new Address();
        newUser.Cart = new Cart();

        var user = await _userRepository.Add(newUser);
        await _userRepository.SaveAsync();

        return user.Entity.Adapt<UserDto>();
    }

    public async Task<bool> UpdateUserAsync(int id, UserDto userDto)
    {
        var found = await _userRepository.GetById(id);
        if (found == null)
            return false;

        userDto.Adapt(found);
        await _userRepository.SaveAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var found = await _userRepository.GetById(id);
        if (found == null)
            return false;

        _userRepository.Delete(found);
        await _userRepository.SaveAsync();

        return true;
    }

    public async Task<bool> UpdateUserAddress(int userId, AddressDto model)
    {
        var user = await _userRepository.GetById(userId);
        if (user == null)
            return false;

        user.Address ??= new Address
        {
            UserId = user.Id
        };
        model.Adapt(user.Address);
        await _userRepository.SaveAsync();
        return true;
    }

    public async Task<AddressDto?> GetUserAddress(int userId)
    {
        var user = await _userRepository.GetById(userId);
        return user?.Address?.Adapt<AddressDto>();
    }
}