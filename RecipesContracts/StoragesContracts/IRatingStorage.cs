using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesContracts.StoragesContracts
{
    public interface IRatingStorage
    {
        List<RatingViewModel> GetFullList();
        List<RatingViewModel> GetFilteredList(RatingSearchModel model);
        RatingViewModel? GetElement(RatingSearchModel model);
        RatingViewModel? Insert(RatingBindingModel model);
        RatingViewModel? Update(RatingBindingModel model);
        RatingViewModel? Delete(RatingBindingModel model);
    }
}
