using RecipesContracts.BindingModels;
using RecipesContracts.ViewModels;
using RecipesDataModels.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecipesDatabaseImplement.Models
{
    public class Favorite : IFavorite
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int RecipeId { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("UserId")]
        public virtual AppUser? User { get; set; }

        [ForeignKey("RecipeId")]
        public virtual Recipe? Recipe { get; set; }

        public static Favorite Create(FavoriteBindingModel model)
        {
            if (model == null) return null!;
            return new Favorite
            {
                Id = model.Id,
                UserId = model.UserId,
                RecipeId = model.RecipeId,
                CreatedAt = DateTime.Now,
            };
        }

        public void Update(FavoriteBindingModel? model)
        {
            if (model == null) return;
            UserId = model.UserId;
            RecipeId = model.RecipeId;
        }

        public FavoriteViewModel GetViewModel => new()
        {
            Id = Id,
            UserId = UserId,
            RecipeId = RecipeId,
            CreatedAt = CreatedAt
        };
    }
}
