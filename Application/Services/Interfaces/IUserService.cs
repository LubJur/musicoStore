using Application.DTOs;
using Application.DTOs.User;
using Application.Services.Result;

namespace Application.Services.Interfaces;

public interface IUserService
{
    public Task<ServiceResult<UserDto>> GetByIdAsync(int id);

    public Task<ServiceResult<ArrayResponseDto<UserDto>>> GetAllAsync();

    public Task<ServiceResult<UserDto>> CreateUserAsync(UserCreateUpdateDto userDto);

    public Task<ServiceResult<object>> UpdateUserAsync(int id, UserCreateUpdateDto userDto);

    public Task<ServiceResult<object>> DeleteAsync(int id);
    Task<ServiceResult<object>> UpdateUserAddress(int userId, AddressDto model);
    Task<ServiceResult<AddressDto>> GetUserAddress(int userId);
}