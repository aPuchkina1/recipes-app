using RecipesDataModels.Models;

namespace RecipesContracts.BindingModels
{
    public class FavoriteBindingModel : IFavorite
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public int RecipeId { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
