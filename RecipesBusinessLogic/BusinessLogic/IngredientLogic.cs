using RecipesContracts.BindingModels;
using RecipesContracts.BusinessLogicContracts;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;

namespace RecipesBusinessLogic.BusinessLogic
{
    public class IngredientLogic : IIngredientLogic
    {
        private readonly IIngredientStorage _ingredientStorage;

        public IngredientLogic(IIngredientStorage ingredientStorage)
        {
            _ingredientStorage = ingredientStorage;
        }

        public List<IngredientViewModel>? ReadList(IngredientSearchModel? model)
        {
            if (model == null)
                return _ingredientStorage.GetFullList();
            return _ingredientStorage.GetFilteredList(model);
        }

        public IngredientViewModel? ReadElement(IngredientSearchModel model)
        {
            if (model == null)
                return null;
            return _ingredientStorage.GetElement(model);
        }

        public bool Create(IngredientBindingModel model)
        {
            ValidateModel(model);
            var result = _ingredientStorage.Insert(model);
            return result != null;
        }

        public bool Update(IngredientBindingModel model)
        {
            ValidateModel(model);
            var existing = _ingredientStorage.GetElement(new IngredientSearchModel { Id = model.Id });
            if (existing == null)
                return false;
            var result = _ingredientStorage.Update(model);
            return result != null;
        }

        public bool Delete(IngredientBindingModel model)
        {
            var existing = _ingredientStorage.GetElement(new IngredientSearchModel { Id = model.Id });
            if (existing == null)
                return false;
            var result = _ingredientStorage.Delete(model);
            return result != null;
        }

        private void ValidateModel(IngredientBindingModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (string.IsNullOrWhiteSpace(model.Name))
                throw new ArgumentException("Название ингредиента обязательно");
        }
    }
}
