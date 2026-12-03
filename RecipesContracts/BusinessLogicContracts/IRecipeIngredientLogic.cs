using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesContracts.BusinessLogicContracts
{
    public interface IRecipeIngredientLogic
    {
        List<RecipeIngredientViewModel>? ReadList(RecipeIngredientSearchModel? model);
        RecipeIngredientViewModel? ReadElement(RecipeIngredientSearchModel model);
        bool Create(RecipeIngredientBindingModel model);
        bool Update(RecipeIngredientBindingModel model);
        bool Delete(RecipeIngredientBindingModel model);
    }
}
