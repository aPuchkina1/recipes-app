using RecipesDataModels.Models;

namespace RecipesContracts.BindingModels
{
    public class RecipeIngredientBindingModel : IRecipeIngredient
    {
        public int Id { get; set; }

        public int RecipeId { get; set; }
        public int IngredientId { get; set; }
        public string? IngredientName { get; set; }

        public decimal Quantity { get; set; }
        public string Unit { get; set; } = null!;
    }
}
