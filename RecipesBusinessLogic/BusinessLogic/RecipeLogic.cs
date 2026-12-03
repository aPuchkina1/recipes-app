using RecipesContracts.BindingModels;
using RecipesContracts.BusinessLogicContracts;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;

namespace RecipesBusinessLogic.BusinessLogic
{
    public class RecipeLogic : IRecipeLogic
    {
        private readonly IRecipeStorage _recipeStorage;

        public RecipeLogic(IRecipeStorage recipeStorage)
        {
            _recipeStorage = recipeStorage;
        }

        public List<RecipeViewModel>? ReadList(RecipeSearchModel? model)
        {
            if (model == null)
                return _recipeStorage.GetFullList();
            return _recipeStorage.GetFilteredList(model);
        }

        public RecipeViewModel? ReadElement(RecipeSearchModel model)
        {
            if (model == null)
                return null;
            return _recipeStorage.GetElement(model);
        }

        public bool Create(RecipeBindingModel model)
        {
            ValidateModel(model);
            var result = _recipeStorage.Insert(model);
            return result != null;
        }

        public bool Update(RecipeBindingModel model)
        {
            ValidateModel(model);
            var existing = _recipeStorage.GetElement(new RecipeSearchModel { Id = model.Id });
            if (existing == null)
                return false;
            var result = _recipeStorage.Update(model);
            return result != null;
        }

        public bool Delete(RecipeBindingModel model)
        {
            var existing = _recipeStorage.GetElement(new RecipeSearchModel { Id = model.Id });
            if (existing == null)
                return false;
            var result = _recipeStorage.Delete(model);
            return result != null;
        }

        private void ValidateModel(RecipeBindingModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (string.IsNullOrWhiteSpace(model.Title))
                throw new ArgumentException("Название рецепта обязательно");
            if (string.IsNullOrWhiteSpace(model.Instructions))
                throw new ArgumentException("Инструкция обязательна");
            if (model.Servings <= 0)
                throw new ArgumentException("Количество порций должно быть больше нуля");
        }
    }
}
