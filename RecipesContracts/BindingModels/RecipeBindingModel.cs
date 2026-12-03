using RecipesDataModels.Models;
using System.ComponentModel.DataAnnotations;

namespace RecipesContracts.BindingModels
{
    public class RecipeBindingModel : IRecipe
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название рецепта обязательно")]
        [StringLength(200, ErrorMessage = "Название рецепта не должно превышать 200 символов")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Описание не должно превышать 1000 символов")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Инструкция приготовления обязательна")]
        public string Instructions { get; set; } = string.Empty;

        [Range(0, 1000, ErrorMessage = "Время подготовки должно быть от 0 до 1000 минут")]
        public int PrepTimeMinutes { get; set; }

        [Range(0, 1000, ErrorMessage = "Время приготовления должно быть от 0 до 1000 минут")]
        public int CookTimeMinutes { get; set; }

        [Range(1, 100, ErrorMessage = "Количество порций должно быть от 1 до 100")]
        public int Servings { get; set; }

        public string? ImagePath { get; set; }

        [Required(ErrorMessage = "Категория обязательна")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Автор обязателен")]
        public int AuthorId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public bool IsPublished { get; set; }
    }
}
