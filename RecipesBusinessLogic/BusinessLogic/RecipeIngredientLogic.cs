using RecipesContracts.BindingModels;
using RecipesContracts.BusinessLogicContracts;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;

namespace RecipesBusinessLogic.BusinessLogic
{
    public class RecipeIngredientLogic : IRecipeIngredientLogic
    {
        private readonly IRecipeIngredientStorage _recipeIngredientStorage;

        public RecipeIngredientLogic(IRecipeIngredientStorage recipeIngredientStorage)
        {
            _recipeIngredientStorage = recipeIngredientStorage;
        }

        public List<RecipeIngredientViewModel>? ReadList(RecipeIngredientSearchModel? model)
        {
            if (model == null)
                return _recipeIngredientStorage.GetFullList();
            return _recipeIngredientStorage.GetFilteredList(model);
        }

        public RecipeIngredientViewModel? ReadElement(RecipeIngredientSearchModel model)
        {
            if (model == null)
                return null;
            return _recipeIngredientStorage.GetElement(model);
        }

        public bool Create(RecipeIngredientBindingModel model)
        {
            ValidateModel(model);
            var result = _recipeIngredientStorage.Insert(model);
            return result != null;
        }

        public bool Update(RecipeIngredientBindingModel model)
        {
            ValidateModel(model);
            var existing = _recipeIngredientStorage.GetElement(new RecipeIngredientSearchModel { Id = model.Id });
            if (existing == null)
                return false;
            var result = _recipeIngredientStorage.Update(model);
            return result != null;
        }

        public bool Delete(RecipeIngredientBindingModel model)
        {
            var existing = _recipeIngredientStorage.GetElement(new RecipeIngredientSearchModel { Id = model.Id });
            if (existing == null)
                return false;
            var result = _recipeIngredientStorage.Delete(model);
            return result != null;
        }

        private void ValidateModel(RecipeIngredientBindingModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (model.RecipeId <= 0)
                throw new ArgumentException("Рецепт обязателен");
            if (model.IngredientId <= 0)
                throw new ArgumentException("Ингредиент обязателен");
            if (model.Quantity <= 0)
                throw new ArgumentException("Количество должно быть больше нуля");
            if (string.IsNullOrWhiteSpace(model.Unit))
                throw new ArgumentException("Единица измерения обязательна");
        }
    }
}
