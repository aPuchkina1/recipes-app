using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesContracts.BusinessLogicContracts
{
    public interface IAppUserLogic
    {
        List<AppUserViewModel>? ReadList(AppUserSearchModel? model);
        AppUserViewModel? ReadElement(AppUserSearchModel model);
        bool Create(AppUserBindingModel model);
        bool Update(AppUserBindingModel model);
        bool Delete(AppUserBindingModel model);
    }
}
