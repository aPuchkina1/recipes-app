using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesContracts.StoragesContracts
{
    public interface ICategoryStorage
    {
        List<CategoryViewModel> GetFullList();
        List<CategoryViewModel> GetFilteredList(CategorySearchModel model);
        CategoryViewModel? GetElement(CategorySearchModel model);
        CategoryViewModel? Insert(CategoryBindingModel model);
        CategoryViewModel? Update(CategoryBindingModel model);
        CategoryViewModel? Delete(CategoryBindingModel model);
    }
}
