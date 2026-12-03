using RecipesContracts.Attributes;
using RecipesDataModels.Models;

namespace RecipesContracts.ViewModels
{
    public class RecipeIngredientViewModel : IRecipeIngredient
    {
        [Column(visible: false)]
        public int Id { get; set; }

        [Column(title: "ID рецепта", width: 80)]
        public int RecipeId { get; set; }

        [Column(title: "ID ингредиента", width: 80)]
        public int IngredientId { get; set; }
        [Column(title: "Название ингредиента", width: 100)]
        public string IngredientName { get; set; } = string.Empty;

        [Column(title: "Количество", width: 100)]
        public decimal Quantity { get; set; }

        [Column(title: "Ед. изм.", width: 80)]
        public string Unit { get; set; } = string.Empty;
    }
}
