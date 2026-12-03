using RecipesContracts.BindingModels;
using RecipesContracts.BusinessLogicContracts;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;

namespace RecipesBusinessLogic.BusinessLogic
{
    public class CommentLogic : ICommentLogic
    {
        private readonly ICommentStorage _commentStorage;

        public CommentLogic(ICommentStorage commentStorage)
        {
            _commentStorage = commentStorage;
        }

        public List<CommentViewModel>? ReadList(CommentSearchModel? model)
        {
            if (model == null)
                return _commentStorage.GetFullList();
            return _commentStorage.GetFilteredList(model);
        }

        public CommentViewModel? ReadElement(CommentSearchModel model)
        {
            if (model == null)
                return null;
            return _commentStorage.GetElement(model);
        }

        public bool Create(CommentBindingModel model)
        {
            ValidateModel(model);
            var result = _commentStorage.Insert(model);
            return result != null;
        }

        public bool Update(CommentBindingModel model)
        {
            ValidateModel(model);
            var existing = _commentStorage.GetElement(new CommentSearchModel { Id = model.Id });
            if (existing == null)
                return false;
            var result = _commentStorage.Update(model);
            return result != null;
        }

        public bool Delete(CommentBindingModel model)
        {
            var existing = _commentStorage.GetElement(new CommentSearchModel { Id = model.Id });
            if (existing == null)
                return false;
            var result = _commentStorage.Delete(model);
            return result != null;
        }

        private void ValidateModel(CommentBindingModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (model.UserId <= 0)
                throw new ArgumentException("Пользователь обязателен");
            if (model.RecipeId <= 0)
                throw new ArgumentException("Рецепт обязателен");
            if (string.IsNullOrWhiteSpace(model.Text))
                throw new ArgumentException("Текст комментария обязателен");
        }
    }
}
