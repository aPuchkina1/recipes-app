namespace RecipesContracts.SearchModels
{
    public class CommentSearchModel
    {
        public int? Id { get; set; }

        public int? UserId { get; set; }

        public int? RecipeId { get; set; }

        public bool? IsDeleted { get; set; }

        public string? Text { get; set; }
    }
}
