using RecipesContracts.BindingModels;
using RecipesContracts.BusinessLogicContracts;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;

namespace RecipesBusinessLogic.BusinessLogic
{
    public class FavoriteLogic : IFavoriteLogic
    {
        private readonly IFavoriteStorage _favoriteStorage;

        public FavoriteLogic(IFavoriteStorage favoriteStorage)
        {
            _favoriteStorage = favoriteStorage;
        }

        public List<FavoriteViewModel>? ReadList(FavoriteSearchModel? model)
        {
            if (model == null)
                return _favoriteStorage.GetFullList();
            return _favoriteStorage.GetFilteredList(model);
        }

        public FavoriteViewModel? ReadElement(FavoriteSearchModel model)
        {
            if (model == null)
                return null;
            return _favoriteStorage.GetElement(model);
        }

        public bool Create(FavoriteBindingModel model)
        {
            ValidateModel(model);

            var existing = _favoriteStorage.GetElement(new FavoriteSearchModel
            {
                UserId = model.UserId,
                RecipeId = model.RecipeId
            });

            if (existing != null)
            {
                return true;
            }

            var result = _favoriteStorage.Insert(model);
            return result != null;
        }


        public bool Update(FavoriteBindingModel model)
        {
            ValidateModel(model);
            var existing = _favoriteStorage.GetElement(new FavoriteSearchModel { Id = model.Id });
            if (existing == null)
                return false;
            var result = _favoriteStorage.Update(model);
            return result != null;
        }

        public bool Delete(FavoriteBindingModel model)
        {
            var existing = _favoriteStorage.GetElement(new FavoriteSearchModel { Id = model.Id });
            if (existing == null)
                return false;
            var result = _favoriteStorage.Delete(model);
            return result != null;
        }

        private void ValidateModel(FavoriteBindingModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (model.UserId <= 0)
                throw new ArgumentException("Пользователь обязателен");
            if (model.RecipeId <= 0)
                throw new ArgumentException("Рецепт обязателен");
        }
    }
}
