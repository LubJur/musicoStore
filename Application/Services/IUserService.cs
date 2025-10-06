using Application.DTOs;

namespace Application.Services;

public interface IUserService : IBaseService
{
    public Task<UserDto?> GetByIdAsync(int id);
    
    public Task<UserDto?> CreateUserAsync(UserDto userDto);

    public Task<bool> UpdateUserAsync(int id, UserDto userDto);
    
    public Task<bool> DeleteAsync(int id);
}