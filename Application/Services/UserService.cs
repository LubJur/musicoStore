using Application.Abstractions;
using Application.DTOs;
using Application.DTOs.User;
using Application.Services.Interfaces;
using Application.Services.Result;
using Domain.Models;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

public class UserService(IRepository<User> userRepository) : IUserService
{
    public async Task<ServiceResult<UserDto>> GetByIdAsync(int id)
    {
        var user = await userRepository.GetById(id);
        return user != null
            ? ServiceResult<UserDto>.Ok(user.Adapt<UserDto>())
            : ServiceResult<UserDto>.Fail(ServiceErrorType.NotFound, "User not found");
    }

    public async Task<ServiceResult<ArrayResponseDto<UserDto>>> GetAllAsync()
    {
        var users = await userRepository.GetAllAsync();
        return ServiceResult<ArrayResponseDto<UserDto>>.Ok(new ArrayResponseDto<UserDto>(users.Adapt<List<UserDto>>()));
    }

    public async Task<ServiceResult<UserDto>> CreateUserAsync(UserCreateUpdateDto userDto)
    {
        var newUser = userDto.Adapt<User>();
        newUser.Cart = new Cart();

        var user = await userRepository.Add(newUser);
        await userRepository.SaveAsync();

        return ServiceResult<UserDto>.Ok(user.Adapt<UserDto>());
    }

    public async Task<ServiceResult<object>> UpdateUserAsync(int id, UserCreateUpdateDto userDto)
    {
        var found = await userRepository.GetById(id);
        if (found == null)
            return ServiceResult<object>.Fail(ServiceErrorType.NotFound, "User not found");

        userDto.Adapt(found);
        await userRepository.SaveAsync();

        return ServiceResult<object>.Ok(new { });
    }

    public async Task<ServiceResult<object>> DeleteAsync(int id)
    {
        var found = await userRepository.GetById(id);
        if (found == null)
            return ServiceResult<object>.Fail(ServiceErrorType.NotFound, "User not found");

        userRepository.Delete(found);
        await userRepository.SaveAsync();

        return ServiceResult<object>.Ok(new { });
    }

    public async Task<ServiceResult<object>> UpdateUserAddress(int userId, AddressDto model)
    {
        var user = await userRepository.GetById(userId);
        if (user == null)
            return ServiceResult<object>.Fail(ServiceErrorType.NotFound, "User not found");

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
        return ServiceResult<object>.Ok(new { });
    }

    public async Task<ServiceResult<AddressDto>> GetUserAddress(int userId)
    {
        var user = await userRepository.GetById(userId);
        return user?.Address != null
            ? ServiceResult<AddressDto>.Ok(user.Address.Adapt<AddressDto>())
            : ServiceResult<AddressDto>.Fail(ServiceErrorType.NotFound, "User address not found");
    }

    public async Task<ServiceResult<UserDto>> GetByIdentityIdAsync(string identityId)
    {
        var user = await userRepository.AsQueryable()
                                       .FirstOrDefaultAsync(u => u.IdentityId == identityId);

        return user != null
            ? ServiceResult<UserDto>.Ok(user.Adapt<UserDto>())
            : ServiceResult<UserDto>.Fail(ServiceErrorType.NotFound, "User not found");
    }
}