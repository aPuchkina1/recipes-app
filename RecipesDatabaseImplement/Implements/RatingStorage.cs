using Microsoft.EntityFrameworkCore;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;
using RecipesDatabaseImplement.Models;

namespace RecipesDatabaseImplement.Implements
{
    public class RatingStorage : IRatingStorage
    {
        public List<RatingViewModel> GetFullList()
        {
            using var context = new RecipesDatabase();
            return context.Ratings
                .Include(x => x.User)
                .Include(x => x.Recipe)
                .ToList()
                .Select(x => x.GetViewModel)
                .ToList();
        }

        public List<RatingViewModel> GetFilteredList(RatingSearchModel model)
        {
            using var context = new RecipesDatabase();
            var query = context.Ratings.AsQueryable();

            if (model.Id.HasValue)
                query = query.Where(x => x.Id == model.Id.Value);

            if (model.UserId.HasValue)
                query = query.Where(x => x.UserId == model.UserId.Value);

            if (model.RecipeId.HasValue)
                query = query.Where(x => x.RecipeId == model.RecipeId.Value);

            if (model.Score.HasValue)
                query = query.Where(x => x.Score == model.Score.Value);

            return query
                .Include(x => x.User)
                .Include(x => x.Recipe)
                .ToList()
                .Select(x => x.GetViewModel)
                .ToList();
        }

        public RatingViewModel? GetElement(RatingSearchModel model)
        {
            using var context = new RecipesDatabase();
            if (!model.Id.HasValue && !model.UserId.HasValue && !model.RecipeId.HasValue)
                return null;

            var entity = context.Ratings
                .Include(x => x.User)
                .Include(x => x.Recipe)
                .FirstOrDefault(x =>
                    (model.Id.HasValue && x.Id == model.Id.Value) ||
                    (model.UserId.HasValue && model.RecipeId.HasValue &&
                     x.UserId == model.UserId.Value && x.RecipeId == model.RecipeId.Value));

            return entity?.GetViewModel;
        }

        public RatingViewModel? Insert(RatingBindingModel model)
        {
            using var context = new RecipesDatabase();
            var entity = Rating.Create(model);
            context.Ratings.Add(entity);
            context.SaveChanges();
            return entity.GetViewModel;
        }

        public RatingViewModel? Update(RatingBindingModel model)
        {
            using var context = new RecipesDatabase();
            var entity = context.Ratings.FirstOrDefault(x => x.Id == model.Id);
            if (entity == null)
                return null;

            entity.Update(model);
            context.SaveChanges();
            return entity.GetViewModel;
        }

        public RatingViewModel? Delete(RatingBindingModel model)
        {
            using var context = new RecipesDatabase();
            var entity = context.Ratings
                .Include(x => x.User)
                .Include(x => x.Recipe)
                .FirstOrDefault(x => x.Id == model.Id);

            if (entity == null)
                return null;

            context.Ratings.Remove(entity);
            context.SaveChanges();
            return entity.GetViewModel;
        }
    }
}
