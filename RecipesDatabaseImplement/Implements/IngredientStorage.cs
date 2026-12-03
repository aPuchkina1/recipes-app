using Microsoft.EntityFrameworkCore;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;
using RecipesDatabaseImplement.Models;

namespace RecipesDatabaseImplement.Implements
{
    public class IngredientStorage : IIngredientStorage
    {
        public List<IngredientViewModel> GetFullList()
        {
            using var context = new RecipesDatabase();
            return context.Ingredients
                .Include(x => x.RecipeIngredients)
                .ToList()
                .Select(x => x.GetViewModel)
                .ToList();
        }

        public List<IngredientViewModel> GetFilteredList(IngredientSearchModel model)
        {
            using var context = new RecipesDatabase();
            var query = context.Ingredients.AsQueryable();

            if (model.Id.HasValue)
                query = query.Where(x => x.Id == model.Id.Value);

            if (!string.IsNullOrEmpty(model.Name))
                query = query.Where(x => x.Name.Contains(model.Name));

            return query
                .Include(x => x.RecipeIngredients)
                .ToList()
                .Select(x => x.GetViewModel)
                .ToList();
        }

        public IngredientViewModel? GetElement(IngredientSearchModel model)
        {
            using var context = new RecipesDatabase();
            if (!model.Id.HasValue && string.IsNullOrEmpty(model.Name))
                return null;

            var ingredient = context.Ingredients
                .Include(x => x.RecipeIngredients)
                .FirstOrDefault(x =>
                    (model.Id.HasValue && x.Id == model.Id.Value) ||
                    (!string.IsNullOrEmpty(model.Name) && x.Name.Contains(model.Name)));

            return ingredient?.GetViewModel;
        }

        public IngredientViewModel? Insert(IngredientBindingModel model)
        {
            using var context = new RecipesDatabase();
            var ingredient = Ingredient.Create(model);
            context.Ingredients.Add(ingredient);
            context.SaveChanges();
            return ingredient.GetViewModel;
        }

        public IngredientViewModel? Update(IngredientBindingModel model)
        {
            using var context = new RecipesDatabase();
            var ingredient = context.Ingredients.FirstOrDefault(x => x.Id == model.Id);
            if (ingredient == null)
                return null;

            ingredient.Update(model);
            context.SaveChanges();
            return ingredient.GetViewModel;
        }

        public IngredientViewModel? Delete(IngredientBindingModel model)
        {
            using var context = new RecipesDatabase();
            var ingredient = context.Ingredients
                .Include(x => x.RecipeIngredients)
                .FirstOrDefault(x => x.Id == model.Id);

            if (ingredient == null)
                return null;

            context.Ingredients.Remove(ingredient);
            context.SaveChanges();
            return ingredient.GetViewModel;
        }
    }
}
