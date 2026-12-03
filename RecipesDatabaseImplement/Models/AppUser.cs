using RecipesContracts.BindingModels;
using RecipesContracts.ViewModels;
using RecipesDataModels.Enums;
using RecipesDataModels.Models;
using System.ComponentModel.DataAnnotations;

namespace RecipesDatabaseImplement.Models
{
    public class AppUser : IAppUser
    {
        public int Id { get; set; }

        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        public UserRole Role { get; set; } = UserRole.User;

        public DateTime CreatedAt { get; set; }

        public bool IsBlocked { get; set; }

        public virtual List<Recipe> Recipes { get; set; } = new();
        public virtual List<Comment> Comments { get; set; } = new();
        public virtual List<Rating> Ratings { get; set; } = new();
        public virtual List<Favorite> Favorites { get; set; } = new();

        public static AppUser Create(AppUserBindingModel model)
        {
            if (model == null) return null!;
            return new AppUser
            {
                Id = model.Id,
                UserName = model.UserName,
                Email = model.Email,
                PasswordHash = model.PasswordHash,
                Role = model.Role,
                CreatedAt = DateTime.Now,
                IsBlocked = model.IsBlocked
            };
        }

        public void Update(AppUserBindingModel? model)
        {
            if (model == null) return;
            UserName = model.UserName;
            Email = model.Email;
            PasswordHash = model.PasswordHash;
            Role = model.Role;
            IsBlocked = model.IsBlocked;
        }

        public AppUserViewModel GetViewModel => new()
        {
            Id = Id,
            UserName = UserName,
            Email = Email,
            PasswordHash = PasswordHash,
            Role = Role,
            CreatedAt = CreatedAt,
            IsBlocked = IsBlocked
        };
    }
}
