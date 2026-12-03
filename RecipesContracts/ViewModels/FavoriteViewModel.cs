using RecipesContracts.Attributes;
using RecipesDataModels.Models;

namespace RecipesContracts.ViewModels
{
    public class FavoriteViewModel : IFavorite
    {
        [Column(visible: false)]
        public int Id { get; set; }

        [Column(title: "ID пользователя", width: 100)]
        public int UserId { get; set; }

        [Column(title: "ID рецепта", width: 100)]
        public int RecipeId { get; set; }

        [Column(title: "Дата добавления", width: 120)]
        public DateTime CreatedAt { get; set; }
    }
}
