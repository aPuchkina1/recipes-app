using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesContracts.StoragesContracts
{
    public interface IRecipeStorage
    {
        List<RecipeViewModel> GetFullList();
        List<RecipeViewModel> GetFilteredList(RecipeSearchModel model);
        RecipeViewModel? GetElement(RecipeSearchModel model);
        RecipeViewModel? Insert(RecipeBindingModel model);
        RecipeViewModel? Update(RecipeBindingModel model);
        RecipeViewModel? Delete(RecipeBindingModel model);
    }
}
