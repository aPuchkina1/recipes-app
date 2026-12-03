namespace RecipesDataModels.Models
{
    public interface IFavorite : IId
    {
        int UserId { get; }
        int RecipeId { get; }
        DateTime CreatedAt { get; }
    }
}
