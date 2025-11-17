namespace Application.Abstractions;

public interface IUserContext
{
    string? UserId { get; }
    string? UserName { get; }
}