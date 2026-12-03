namespace RecipesDataModels.Models
{
    public interface IComment : IId
    {
        int UserId { get; }
        int RecipeId { get; }
        string Text { get; }
        DateTime CreatedAt { get; }
        DateTime? UpdatedAt { get; }
        bool IsDeleted { get; }
    }
}
