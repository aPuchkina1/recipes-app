namespace RecipesDataModels.Models
{
    public interface IRecipeIngredient : IId
    {
        int RecipeId { get; }
        int IngredientId { get; }

        decimal Quantity { get; }
        string Unit { get; }
    }
}
