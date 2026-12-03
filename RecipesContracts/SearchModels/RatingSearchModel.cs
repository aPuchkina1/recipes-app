namespace RecipesContracts.SearchModels
{
    public class RatingSearchModel
    {
        public int? Id { get; set; }

        public int? UserId { get; set; }

        public int? RecipeId { get; set; }

        public int? Score { get; set; }
    }
}
