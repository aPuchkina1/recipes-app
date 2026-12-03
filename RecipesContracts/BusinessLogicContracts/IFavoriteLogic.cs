using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesContracts.BusinessLogicContracts
{
    public interface IFavoriteLogic
    {
        List<FavoriteViewModel>? ReadList(FavoriteSearchModel? model);
        FavoriteViewModel? ReadElement(FavoriteSearchModel model);
        bool Create(FavoriteBindingModel model);
        bool Update(FavoriteBindingModel model);
        bool Delete(FavoriteBindingModel model);
    }
}
