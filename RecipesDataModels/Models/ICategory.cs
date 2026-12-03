namespace RecipesDataModels.Models
{
    public interface ICategory : IId
    {
        string Name { get; }
        string Description { get; }
    }
}
