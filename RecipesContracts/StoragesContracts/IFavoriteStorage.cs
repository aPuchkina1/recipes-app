using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesContracts.StoragesContracts
{
    public interface IFavoriteStorage
    {
        List<FavoriteViewModel> GetFullList();
        List<FavoriteViewModel> GetFilteredList(FavoriteSearchModel model);
        FavoriteViewModel? GetElement(FavoriteSearchModel model);
        FavoriteViewModel? Insert(FavoriteBindingModel model);
        FavoriteViewModel? Update(FavoriteBindingModel model);
        FavoriteViewModel? Delete(FavoriteBindingModel model);
    }
}
