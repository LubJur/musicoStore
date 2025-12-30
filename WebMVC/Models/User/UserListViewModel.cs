using Application.DTOs.User;

namespace WebMVC.Models.User;

public class UserListViewModel
{
    public List<UserDto> Users { get; set; } = [];
}