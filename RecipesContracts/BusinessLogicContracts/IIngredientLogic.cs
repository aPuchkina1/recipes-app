using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesContracts.BusinessLogicContracts
{
    public interface IIngredientLogic
    {
        List<IngredientViewModel>? ReadList(IngredientSearchModel? model);
        IngredientViewModel? ReadElement(IngredientSearchModel model);
        bool Create(IngredientBindingModel model);
        bool Update(IngredientBindingModel model);
        bool Delete(IngredientBindingModel model);
    }
}
