using RecipesContracts.BindingModels;
using RecipesContracts.ViewModels;
using RecipesDataModels.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecipesDatabaseImplement.Models
{
    public class Rating : IRating
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int RecipeId { get; set; }

        [Range(1, 10)]
        public int Score { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("UserId")]
        public virtual AppUser? User { get; set; }

        [ForeignKey("RecipeId")]
        public virtual Recipe? Recipe { get; set; }

        public static Rating Create(RatingBindingModel model)
        {
            if (model == null) return null!;
            return new Rating
            {
                Id = model.Id,
                UserId = model.UserId,
                RecipeId = model.RecipeId,
                Score = model.Score,
                CreatedAt = DateTime.Now
            };
        }

        public void Update(RatingBindingModel? model)
        {
            if (model == null) return;
            UserId = model.UserId;
            RecipeId = model.RecipeId;
            Score = model.Score;
        }

        public RatingViewModel GetViewModel => new()
        {
            Id = Id,
            UserId = UserId,
            RecipeId = RecipeId,
            Score = Score,
            CreatedAt = CreatedAt
        };
    }
}
