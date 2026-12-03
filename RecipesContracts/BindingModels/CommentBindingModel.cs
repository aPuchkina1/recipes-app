using RecipesDataModels.Models;

namespace RecipesContracts.BindingModels
{
    public class CommentBindingModel : IComment
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public int RecipeId { get; set; }

        public string Text { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
