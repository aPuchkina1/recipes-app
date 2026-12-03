using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesContracts.StoragesContracts
{
    public interface IRecipeIngredientStorage
    {
        List<RecipeIngredientViewModel> GetFullList();
        List<RecipeIngredientViewModel> GetFilteredList(RecipeIngredientSearchModel model);
        RecipeIngredientViewModel? GetElement(RecipeIngredientSearchModel model);
        RecipeIngredientViewModel? Insert(RecipeIngredientBindingModel model);
        RecipeIngredientViewModel? Update(RecipeIngredientBindingModel model);
        RecipeIngredientViewModel? Delete(RecipeIngredientBindingModel model);
    }
}
