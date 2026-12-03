using RecipesDataModels;
using RecipesDataModels.Enums;

public interface IAppUser : IId
{
    string UserName { get; }
    string Email { get; }
    string PasswordHash { get; }
    UserRole Role { get; }
    DateTime CreatedAt { get; }
    bool IsBlocked { get; }
}