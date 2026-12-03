using Microsoft.EntityFrameworkCore;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;
using RecipesDatabaseImplement.Models;

namespace RecipesDatabaseImplement.Implements
{
    public class FavoriteStorage : IFavoriteStorage
    {
        public List<FavoriteViewModel> GetFullList()
        {
            using var context = new RecipesDatabase();
            return context.Favorites
                .Include(x => x.User)
                .Include(x => x.Recipe)
                .ToList()
                .Select(x => x.GetViewModel)
                .ToList();
        }

        public List<FavoriteViewModel> GetFilteredList(FavoriteSearchModel model)
        {
            using var context = new RecipesDatabase();
            var query = context.Favorites.AsQueryable();

            if (model.Id.HasValue)
                query = query.Where(x => x.Id == model.Id.Value);

            if (model.UserId.HasValue)
                query = query.Where(x => x.UserId == model.UserId.Value);

            if (model.RecipeId.HasValue)
                query = query.Where(x => x.RecipeId == model.RecipeId.Value);

            return query
                .Include(x => x.User)
                .Include(x => x.Recipe)
                .ToList()
                .Select(x => x.GetViewModel)
                .ToList();
        }

        public FavoriteViewModel? GetElement(FavoriteSearchModel model)
        {
            using var context = new RecipesDatabase();
            if (!model.Id.HasValue && !model.UserId.HasValue && !model.RecipeId.HasValue)
                return null;

            var entity = context.Favorites
                .Include(x => x.User)
                .Include(x => x.Recipe)
                .FirstOrDefault(x =>
                    (model.Id.HasValue && x.Id == model.Id.Value) ||
                    (model.UserId.HasValue && model.RecipeId.HasValue &&
                     x.UserId == model.UserId.Value && x.RecipeId == model.RecipeId.Value));

            return entity?.GetViewModel;
        }

        public FavoriteViewModel? Insert(FavoriteBindingModel model)
        {
            using var context = new RecipesDatabase();
            var entity = Favorite.Create(model);
            context.Favorites.Add(entity);
            context.SaveChanges();
            return entity.GetViewModel;
        }

        public FavoriteViewModel? Update(FavoriteBindingModel model)
        {
            using var context = new RecipesDatabase();
            var entity = context.Favorites.FirstOrDefault(x => x.Id == model.Id);
            if (entity == null)
                return null;

            entity.Update(model);
            context.SaveChanges();
            return entity.GetViewModel;
        }

        public FavoriteViewModel? Delete(FavoriteBindingModel model)
        {
            using var context = new RecipesDatabase();
            var entity = context.Favorites
                .Include(x => x.User)
                .Include(x => x.Recipe)
                .FirstOrDefault(x => x.Id == model.Id);

            if (entity == null)
                return null;

            context.Favorites.Remove(entity);
            context.SaveChanges();
            return entity.GetViewModel;
        }
    }
}
