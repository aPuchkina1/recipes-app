using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesContracts.StoragesContracts
{
    public interface IIngredientStorage
    {
        List<IngredientViewModel> GetFullList();
        List<IngredientViewModel> GetFilteredList(IngredientSearchModel model);
        IngredientViewModel? GetElement(IngredientSearchModel model);
        IngredientViewModel? Insert(IngredientBindingModel model);
        IngredientViewModel? Update(IngredientBindingModel model);
        IngredientViewModel? Delete(IngredientBindingModel model);
    }
}
