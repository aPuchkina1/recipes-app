namespace RecipesContracts.BindingModels
{
    public class AppUserLoginBindingModel
    {
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
    }
}
