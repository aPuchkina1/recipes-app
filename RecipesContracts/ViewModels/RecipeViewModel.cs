using RecipesContracts.Attributes;
using RecipesDataModels.Models;

namespace RecipesContracts.ViewModels
{
    public class RecipeViewModel : IRecipe
    {
        [Column(visible: false)]
        public int Id { get; set; }

        [Column(title: "Название", gridViewAutoSize: GridViewAutoSize.Fill, isUseAutoSize: true)]
        public string Title { get; set; } = string.Empty;

        [Column(title: "Описание", gridViewAutoSize: GridViewAutoSize.Fill, isUseAutoSize: true)]
        public string Description { get; set; } = string.Empty;

        [Column(title: "Инструкции", gridViewAutoSize: GridViewAutoSize.Fill, isUseAutoSize: true)]
        public string Instructions { get; set; } = string.Empty;

        [Column(title: "Время подготовки (мин)", width: 120)]
        public int PrepTimeMinutes { get; set; }

        [Column(title: "Время готовки (мин)", width: 120)]
        public int CookTimeMinutes { get; set; }

        [Column(title: "Порций", width: 80)]
        public int Servings { get; set; }

        [Column(title: "Картинка", width: 140)]
        public string ImagePath { get; set; } = string.Empty;

        [Column(title: "ID категории", width: 80)]
        public int CategoryId { get; set; }

        [Column(title: "Название категории", width: 80)]
        public string? CategoryName { get; set; }

        [Column(title: "ID автора", width: 80)]
        public int AuthorId { get; set; }

        [Column(title: "Создан", width: 120)]
        public DateTime CreatedAt { get; set; }

        [Column(title: "Изменён", width: 120)]
        public DateTime? UpdatedAt { get; set; }

        [Column(title: "Опубликован", width: 100)]
        public bool IsPublished { get; set; }

        [Column(visible: true)]
        public double AverageRating { get; set; }
    }
}
