namespace RecipesDataModels.Models
{
    public interface IRating : IId
    {
        int UserId { get; }
        int RecipeId { get; }
        int Score { get; }      // 1–10
        DateTime CreatedAt { get; }
    }
}
