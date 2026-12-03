using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesContracts.StoragesContracts
{
    public interface IAppUserStorage
    {
        List<AppUserViewModel> GetFullList();
        List<AppUserViewModel> GetFilteredList(AppUserSearchModel model);
        AppUserViewModel? GetElement(AppUserSearchModel model);
        AppUserViewModel? Insert(AppUserBindingModel model);
        AppUserViewModel? Update(AppUserBindingModel model);
        AppUserViewModel? Delete(AppUserBindingModel model);
    }
}
