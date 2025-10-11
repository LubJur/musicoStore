using Application.DTOs;

namespace Application.Services.Interfaces;

public interface IUserService
{
    public Task<UserDto?> GetByIdAsync(int id);

    public Task<List<UserDto>> GetAllAsync();
    
    public Task<UserDto?> CreateUserAsync(UserDto userDto);

    public Task<bool> UpdateUserAsync(int id, UserDto userDto);
    
    public Task<bool> DeleteAsync(int id);
    Task<bool> UpdateUserAddress(int userId, AddressDto model);
    Task<AddressDto?> GetUserAddress(int userId);
}