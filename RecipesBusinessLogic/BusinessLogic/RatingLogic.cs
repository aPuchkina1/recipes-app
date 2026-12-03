using RecipesContracts.BindingModels;
using RecipesContracts.BusinessLogicContracts;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;

namespace RecipesBusinessLogic.BusinessLogic
{
    public class RatingLogic : IRatingLogic
    {
        private readonly IRatingStorage _ratingStorage;

        public RatingLogic(IRatingStorage ratingStorage)
        {
            _ratingStorage = ratingStorage;
        }

        public List<RatingViewModel>? ReadList(RatingSearchModel? model)
        {
            if (model == null)
                return _ratingStorage.GetFullList();
            return _ratingStorage.GetFilteredList(model);
        }

        public RatingViewModel? ReadElement(RatingSearchModel model)
        {
            if (model == null)
                return null;
            return _ratingStorage.GetElement(model);
        }

        public bool Create(RatingBindingModel model)
        {
            ValidateModel(model);
            var result = _ratingStorage.Insert(model);
            return result != null;
        }

        public bool Update(RatingBindingModel model)
        {
            ValidateModel(model);
            var existing = _ratingStorage.GetElement(new RatingSearchModel { Id = model.Id });
            if (existing == null)
                return false;
            var result = _ratingStorage.Update(model);
            return result != null;
        }

        public bool Delete(RatingBindingModel model)
        {
            var existing = _ratingStorage.GetElement(new RatingSearchModel { Id = model.Id });
            if (existing == null)
                return false;
            var result = _ratingStorage.Delete(model);
            return result != null;
        }

        private void ValidateModel(RatingBindingModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (model.UserId <= 0)
                throw new ArgumentException("Пользователь обязателен");
            if (model.RecipeId <= 0)
                throw new ArgumentException("Рецепт обязателен");
            if (model.Score < 1 || model.Score > 10)
                throw new ArgumentException("Оценка должна быть от 1 до 10");
        }
    }
}
