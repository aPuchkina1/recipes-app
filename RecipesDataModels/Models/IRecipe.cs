namespace RecipesDataModels.Models
{
    public interface IRecipe : IId
    {
        string Title { get; }
        string Description { get; }
        string Instructions { get; }
        int PrepTimeMinutes { get; }
        int CookTimeMinutes { get; }
        int Servings { get; }
        string ImagePath { get; }

        int CategoryId { get; }
        int AuthorId { get; }

        DateTime CreatedAt { get; }
        DateTime? UpdatedAt { get; }
        bool IsPublished { get; }
    }
}
