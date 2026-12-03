using RecipesContracts.Attributes;
using RecipesDataModels.Models;

namespace RecipesContracts.ViewModels
{
    public class CommentViewModel : IComment
    {
        [Column(visible: false)]
        public int Id { get; set; }

        [Column(title: "ID пользователя", width: 100)]
        public int UserId { get; set; }
        [Column(title: "Имя пользователя", width: 100)]
        public string UserName { get; set; } = string.Empty;

        [Column(title: "ID рецепта", width: 100)]
        public int RecipeId { get; set; }

        [Column(title: "Комментарий", gridViewAutoSize: GridViewAutoSize.Fill, isUseAutoSize: true)]
        public string Text { get; set; } = string.Empty;

        [Column(title: "Создан", width: 120)]
        public DateTime CreatedAt { get; set; }

        [Column(title: "Обновлён", width: 120)]
        public DateTime? UpdatedAt { get; set; }

        [Column(title: "Удалён", width: 80)]
        public bool IsDeleted { get; set; }
    }
}
