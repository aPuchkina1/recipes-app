using Microsoft.EntityFrameworkCore;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;
using RecipesDatabaseImplement.Models;

namespace RecipesDatabaseImplement.Implements
{
    public class AppUserStorage : IAppUserStorage
    {
        public List<AppUserViewModel> GetFullList()
        {
            using var context = new RecipesDatabase();
            return context.Users
                .Include(x => x.Recipes)
                .Include(x => x.Comments)
                .Include(x => x.Ratings)
                .Include(x => x.Favorites)
                .ToList()
                .Select(x => x.GetViewModel)
                .ToList();
        }

        public List<AppUserViewModel> GetFilteredList(AppUserSearchModel model)
        {
            using var context = new RecipesDatabase();
            var query = context.Users.AsQueryable();

            if (model.Id.HasValue)
                query = query.Where(x => x.Id == model.Id.Value);

            if (!string.IsNullOrEmpty(model.Email))
                query = query.Where(x => x.Email == model.Email);

            if (!string.IsNullOrEmpty(model.PasswordHash))
                query = query.Where(x => x.PasswordHash == model.PasswordHash);

            return query
                .Include(x => x.Recipes)
                .Include(x => x.Comments)
                .Include(x => x.Ratings)
                .Include(x => x.Favorites)
                .ToList()
                .Select(x => x.GetViewModel)
                .ToList();
        }


        public AppUserViewModel? GetElement(AppUserSearchModel model)
        {
            using var context = new RecipesDatabase();

            var query = context.Users
                .Include(x => x.Recipes)
                .Include(x => x.Comments)
                .Include(x => x.Ratings)
                .Include(x => x.Favorites)
                .AsQueryable();

            if (model.Id.HasValue)
                query = query.Where(x => x.Id == model.Id.Value);
            else if (!string.IsNullOrEmpty(model.Email))
                query = query.Where(x => x.Email == model.Email);
            else
                return null;

            var user = query.FirstOrDefault();
            return user?.GetViewModel;
        }



        public AppUserViewModel? Insert(AppUserBindingModel model)
        {
            using var context = new RecipesDatabase();
            var user = AppUser.Create(model);
            context.Users.Add(user);
            context.SaveChanges();
            return user.GetViewModel;
        }

        public AppUserViewModel? Update(AppUserBindingModel model)
        {
            using var context = new RecipesDatabase();
            var user = context.Users.FirstOrDefault(x => x.Id == model.Id);
            if (user == null)
                return null;

            user.Update(model);
            context.SaveChanges();
            return user.GetViewModel;
        }

        public AppUserViewModel? Delete(AppUserBindingModel model)
        {
            using var context = new RecipesDatabase();
            var user = context.Users
                .Include(x => x.Recipes)
                .Include(x => x.Comments)
                .Include(x => x.Ratings)
                .Include(x => x.Favorites)
                .FirstOrDefault(x => x.Id == model.Id);

            if (user == null)
                return null;

            context.Users.Remove(user);
            context.SaveChanges();
            return user.GetViewModel;
        }
    }
}
