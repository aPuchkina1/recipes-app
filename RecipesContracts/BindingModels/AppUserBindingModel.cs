using RecipesDataModels.Enums;
using System.ComponentModel.DataAnnotations;

namespace RecipesContracts.BindingModels
{
    public class AppUserBindingModel : IAppUser
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Имя пользователя обязательно")]
        [StringLength(100, ErrorMessage = "Имя пользователя не должно превышать 100 символов")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Некорректный формат Email")]
        [StringLength(255, ErrorMessage = "Email не должен превышать 255 символов")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Пароль обязателен")]
        [StringLength(100, ErrorMessage = "Пароль не должен превышать 100 символов")]
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.User;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsBlocked { get; set; }
    }
}
