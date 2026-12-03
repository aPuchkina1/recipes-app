using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesContracts.BusinessLogicContracts
{
    public interface ICommentLogic
    {
        List<CommentViewModel>? ReadList(CommentSearchModel? model);
        CommentViewModel? ReadElement(CommentSearchModel model);
        bool Create(CommentBindingModel model);
        bool Update(CommentBindingModel model);
        bool Delete(CommentBindingModel model);
    }
}
