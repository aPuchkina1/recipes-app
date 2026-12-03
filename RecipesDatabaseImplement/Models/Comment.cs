using RecipesContracts.BindingModels;
using RecipesContracts.ViewModels;
using RecipesDataModels.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecipesDatabaseImplement.Models
{
    public class Comment : IComment
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int RecipeId { get; set; }

        [Required]
        public string Text { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }

        [ForeignKey("UserId")]
        public virtual AppUser? User { get; set; }

        [ForeignKey("RecipeId")]
        public virtual Recipe? Recipe { get; set; }

        public static Comment Create(CommentBindingModel model)
        {
            if (model == null) return null!;
            return new Comment
            {
                Id = model.Id,
                UserId = model.UserId,
                RecipeId = model.RecipeId,
                Text = model.Text,
                CreatedAt = DateTime.Now,
                UpdatedAt = null,
                IsDeleted = model.IsDeleted
            };
        }

        public void Update(CommentBindingModel? model)
        {
            if (model == null) return;
            UserId = model.UserId;
            RecipeId = model.RecipeId;
            Text = model.Text;
            UpdatedAt = DateTime.Now;
            IsDeleted = model.IsDeleted;
        }

        public CommentViewModel GetViewModel => new()
        {
            Id = Id,
            UserId = UserId,
            RecipeId = RecipeId,
            Text = Text,
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt,
            IsDeleted = IsDeleted,
            UserName = User?.UserName
        };
    }
}
