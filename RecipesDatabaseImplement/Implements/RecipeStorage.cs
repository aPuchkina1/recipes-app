using Microsoft.EntityFrameworkCore;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;
using RecipesDatabaseImplement.Models;

namespace RecipesDatabaseImplement.Implements
{
    public class RecipeStorage : IRecipeStorage
    {
        public List<RecipeViewModel> GetFullList()
        {
            using var context = new RecipesDatabase();
            return context.Recipes
                .Include(x => x.Author)
                .Include(x => x.Category)
                .Include(x => x.RecipeIngredients)
                .Include(x => x.Comments)
                .Include(x => x.Ratings)
                .Include(x => x.Favorites)
                .ToList()
                .Select(x => x.GetViewModel)
                .ToList();
        }

        public List<RecipeViewModel> GetFilteredList(RecipeSearchModel model)
        {
            using var context = new RecipesDatabase();
            var query = context.Recipes.AsQueryable();

            if (model.Id.HasValue)
                query = query.Where(x => x.Id == model.Id.Value);

            if (!string.IsNullOrEmpty(model.Title))
                query = query.Where(x => x.Title.Contains(model.Title));

            if (model.CategoryId.HasValue)
                query = query.Where(x => x.CategoryId == model.CategoryId.Value);

            if (model.AuthorId.HasValue)
                query = query.Where(x => x.AuthorId == model.AuthorId.Value);

            if (model.IsPublished.HasValue)
                query = query.Where(x => x.IsPublished == model.IsPublished.Value);

            return query
                .Include(x => x.Author)
                .Include(x => x.Category)
                .Include(x => x.RecipeIngredients)
                .Include(x => x.Comments)
                .Include(x => x.Ratings)
                .Include(x => x.Favorites)
                .ToList()
                .Select(x => x.GetViewModel)
                .ToList();
        }

        public RecipeViewModel? GetElement(RecipeSearchModel model)
        {
            using var context = new RecipesDatabase();
            if (!model.Id.HasValue && string.IsNullOrEmpty(model.Title))
                return null;

            var recipe = context.Recipes
                .Include(x => x.Author)
                .Include(x => x.Category)
                .Include(x => x.RecipeIngredients)
                .Include(x => x.Comments)
                .Include(x => x.Ratings)
                .Include(x => x.Favorites)
                .FirstOrDefault(x =>
                    (model.Id.HasValue && x.Id == model.Id.Value) ||
                    (!string.IsNullOrEmpty(model.Title) && x.Title.Contains(model.Title)));

            return recipe?.GetViewModel;
        }

        public RecipeViewModel? Insert(RecipeBindingModel model)
        {
            using var context = new RecipesDatabase();
            var recipe = Recipe.Create(model);
            context.Recipes.Add(recipe);
            context.SaveChanges();
            return recipe.GetViewModel;
        }

        public RecipeViewModel? Update(RecipeBindingModel model)
        {
            using var context = new RecipesDatabase();
            var recipe = context.Recipes.FirstOrDefault(x => x.Id == model.Id);
            if (recipe == null)
                return null;

            recipe.Update(model);
            context.SaveChanges();
            return recipe.GetViewModel;
        }

        public RecipeViewModel? Delete(RecipeBindingModel model)
        {
            using var context = new RecipesDatabase();
            var recipe = context.Recipes
                .Include(x => x.RecipeIngredients)
                .Include(x => x.Comments)
                .Include(x => x.Ratings)
                .Include(x => x.Favorites)
                .FirstOrDefault(x => x.Id == model.Id);

            if (recipe == null)
                return null;

            context.Recipes.Remove(recipe);
            context.SaveChanges();
            return recipe.GetViewModel;
        }
    }
}
