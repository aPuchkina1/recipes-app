using RecipesContracts.Attributes;
using RecipesDataModels.Enums;

namespace RecipesContracts.ViewModels
{
    public class AppUserViewModel : IAppUser
    {
        [Column(visible: false)]
        public int Id { get; set; }

        [Column(title: "Имя пользователя", gridViewAutoSize: GridViewAutoSize.Fill, isUseAutoSize: true)]
        public string UserName { get; set; } = string.Empty;

        [Column(title: "Email", gridViewAutoSize: GridViewAutoSize.Fill, isUseAutoSize: true)]
        public string Email { get; set; } = string.Empty;

        [Column(title: "Пароль", width: 120)]
        public string PasswordHash { get; set; } = string.Empty;

        [Column(title: "Роль")]
        public UserRole Role { get; set; } = UserRole.User;

        [Column(title: "Дата регистрации", width: 140)]
        public DateTime CreatedAt { get; set; }

        [Column(title: "Заблокирован", width: 80)]
        public bool IsBlocked { get; set; }
    }
}
