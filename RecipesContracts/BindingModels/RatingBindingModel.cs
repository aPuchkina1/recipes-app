using RecipesDataModels.Models;

namespace RecipesContracts.BindingModels
{
    public class RatingBindingModel : IRating
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public int RecipeId { get; set; }

        public int Score { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
