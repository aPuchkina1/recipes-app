using Microsoft.EntityFrameworkCore;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;
using RecipesDatabaseImplement.Models;

namespace RecipesDatabaseImplement.Implements
{
    public class CommentStorage : ICommentStorage
    {
        public List<CommentViewModel> GetFullList()
        {
            using var context = new RecipesDatabase();
            return context.Comments
                .Include(x => x.User)
                .Include(x => x.Recipe)
                .ToList()
                .Select(x => x.GetViewModel)
                .ToList();
        }

        public List<CommentViewModel> GetFilteredList(CommentSearchModel model)
        {
            using var context = new RecipesDatabase();
            var query = context.Comments.AsQueryable();

            if (model.Id.HasValue)
                query = query.Where(x => x.Id == model.Id.Value);

            if (model.UserId.HasValue)
                query = query.Where(x => x.UserId == model.UserId.Value);

            if (model.RecipeId.HasValue)
                query = query.Where(x => x.RecipeId == model.RecipeId.Value);

            if (model.IsDeleted.HasValue)
                query = query.Where(x => x.IsDeleted == model.IsDeleted.Value);

            if (!string.IsNullOrEmpty(model.Text))
                query = query.Where(x => x.Text.Contains(model.Text));

            return query
                .Include(x => x.User)
                .Include(x => x.Recipe)
                .ToList()
                .Select(x => x.GetViewModel)
                .ToList();
        }

        public CommentViewModel? GetElement(CommentSearchModel model)
        {
            using var context = new RecipesDatabase();
            if (!model.Id.HasValue && !model.UserId.HasValue && !model.RecipeId.HasValue)
                return null;

            var entity = context.Comments
                .Include(x => x.User)
                .Include(x => x.Recipe)
                .FirstOrDefault(x =>
                    (model.Id.HasValue && x.Id == model.Id.Value) ||
                    (model.UserId.HasValue && model.RecipeId.HasValue &&
                     x.UserId == model.UserId.Value && x.RecipeId == model.RecipeId.Value));

            return entity?.GetViewModel;
        }

        public CommentViewModel? Insert(CommentBindingModel model)
        {
            using var context = new RecipesDatabase();
            var entity = Comment.Create(model);
            context.Comments.Add(entity);
            context.SaveChanges();
            return entity.GetViewModel;
        }

        public CommentViewModel? Update(CommentBindingModel model)
        {
            using var context = new RecipesDatabase();
            var entity = context.Comments.FirstOrDefault(x => x.Id == model.Id);
            if (entity == null)
                return null;

            entity.Update(model);
            context.SaveChanges();
            return entity.GetViewModel;
        }

        public CommentViewModel? Delete(CommentBindingModel model)
        {
            using var context = new RecipesDatabase();
            var entity = context.Comments
                .Include(x => x.User)
                .Include(x => x.Recipe)
                .FirstOrDefault(x => x.Id == model.Id);

            if (entity == null)
                return null;

            context.Comments.Remove(entity);
            context.SaveChanges();
            return entity.GetViewModel;
        }
    }
}
