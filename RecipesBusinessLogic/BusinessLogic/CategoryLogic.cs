using RecipesContracts.BindingModels;
using RecipesContracts.BusinessLogicContracts;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;

namespace RecipesBusinessLogic.BusinessLogic
{
    public class CategoryLogic : ICategoryLogic
    {
        private readonly ICategoryStorage _categoryStorage;

        public CategoryLogic(ICategoryStorage categoryStorage)
        {
            _categoryStorage = categoryStorage;
        }

        public List<CategoryViewModel>? ReadList(CategorySearchModel? model)
        {
            if (model == null)
                return _categoryStorage.GetFullList();
            return _categoryStorage.GetFilteredList(model);
        }

        public CategoryViewModel? ReadElement(CategorySearchModel model)
        {
            if (model == null)
                return null;
            return _categoryStorage.GetElement(model);
        }

        public bool Create(CategoryBindingModel model)
        {
            ValidateModel(model);
            var result = _categoryStorage.Insert(model);
            return result != null;
        }

        public bool Update(CategoryBindingModel model)
        {
            ValidateModel(model);
            var existing = _categoryStorage.GetElement(new CategorySearchModel { Id = model.Id });
            if (existing == null)
                return false;
            var result = _categoryStorage.Update(model);
            return result != null;
        }

        public bool Delete(CategoryBindingModel model)
        {
            var existing = _categoryStorage.GetElement(new CategorySearchModel { Id = model.Id });
            if (existing == null)
                return false;
            var result = _categoryStorage.Delete(model);
            return result != null;
        }

        private void ValidateModel(CategoryBindingModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (string.IsNullOrWhiteSpace(model.Name))
                throw new ArgumentException("Название категории обязательно");
        }
    }
}
