using Application.Abstractions;
using Application.DTOs;
using Application.Services.Interfaces;
using Domain.Models;
using Mapster;

namespace Application.Services;

public class UserService(IRepository<User> userRepository) : IUserService
{
    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await userRepository.GetById(id);
        return user?.Adapt<UserDto>();
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        var users = await userRepository.GetAllAsync();
        return users.Adapt<List<UserDto>>();
    }

    public async Task<UserDto?> CreateUserAsync(UserDto userDto)
    {
        var newUser = userDto.Adapt<User>();
        newUser.Cart = new Cart();

        var user = await userRepository.Add(newUser);
        await userRepository.SaveAsync();

        return user.Entity.Adapt<UserDto>();
    }

    public async Task<bool> UpdateUserAsync(int id, UserDto userDto)
    {
        var found = await userRepository.GetById(id);
        if (found == null)
            return false;

        userDto.Adapt(found);
        await userRepository.SaveAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var found = await userRepository.GetById(id);
        if (found == null)
            return false;

        userRepository.Delete(found);
        await userRepository.SaveAsync();

        return true;
    }

    public async Task<bool> UpdateUserAddress(int userId, AddressDto model)
    {
        var user = await userRepository.GetById(userId);
        if (user == null)
            return false;

        user.Address ??= new Address
        {
            UserId = user.Id,
            ZipCode = null!,  // uses null suppression because it is adapted right after
            Street = null!,
            City = null!,
            Country = null!
        };
        model.Adapt(user.Address);
        await userRepository.SaveAsync();
        return true;
    }

    public async Task<AddressDto?> GetUserAddress(int userId)
    {
        var user = await userRepository.GetById(userId);
        return user?.Address?.Adapt<AddressDto>();
    }
}