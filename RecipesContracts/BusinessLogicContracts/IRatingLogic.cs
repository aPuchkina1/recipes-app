using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesContracts.BusinessLogicContracts
{
    public interface IRatingLogic
    {
        List<RatingViewModel>? ReadList(RatingSearchModel? model);
        RatingViewModel? ReadElement(RatingSearchModel model);
        bool Create(RatingBindingModel model);
        bool Update(RatingBindingModel model);
        bool Delete(RatingBindingModel model);
    }
}
