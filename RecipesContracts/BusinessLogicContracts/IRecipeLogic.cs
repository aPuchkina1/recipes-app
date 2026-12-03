using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesContracts.BusinessLogicContracts
{
    public interface IRecipeLogic
    {
        List<RecipeViewModel>? ReadList(RecipeSearchModel? model);
        RecipeViewModel? ReadElement(RecipeSearchModel model);
        bool Create(RecipeBindingModel model);
        bool Update(RecipeBindingModel model);
        bool Delete(RecipeBindingModel model);
    }
}
