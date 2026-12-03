using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesContracts.BusinessLogicContracts
{
    public interface ICategoryLogic
    {
        List<CategoryViewModel>? ReadList(CategorySearchModel? model);
        CategoryViewModel? ReadElement(CategorySearchModel model);
        bool Create(CategoryBindingModel model);
        bool Update(CategoryBindingModel model);
        bool Delete(CategoryBindingModel model);
    }
}
