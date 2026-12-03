namespace RecipesContracts.SearchModels
{
    public class RecipeSearchModel
    {
        public int? Id { get; set; }

        public string? Title { get; set; }

        public int? CategoryId { get; set; }

        public int? AuthorId { get; set; }

        public bool? IsPublished { get; set; }
    }
}
