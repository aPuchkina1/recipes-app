using Microsoft.EntityFrameworkCore;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;
using RecipesDatabaseImplement.Models;

namespace RecipesDatabaseImplement.Implements
{
    public class RecipeIngredientStorage : IRecipeIngredientStorage
    {
        public List<RecipeIngredientViewModel> GetFullList()
        {
            using var context = new RecipesDatabase();
            return context.RecipeIngredients
                .Include(x => x.Recipe)
                .Include(x => x.Ingredient)
                .ToList()
                .Select(x => x.GetViewModel)
                .ToList();
        }

        public List<RecipeIngredientViewModel> GetFilteredList(RecipeIngredientSearchModel model)
        {
            using var context = new RecipesDatabase();
            var query = context.RecipeIngredients.AsQueryable();

            if (model.Id.HasValue)
                query = query.Where(x => x.Id == model.Id.Value);

            if (model.RecipeId.HasValue)
                query = query.Where(x => x.RecipeId == model.RecipeId.Value);

            if (model.IngredientId.HasValue)
                query = query.Where(x => x.IngredientId == model.IngredientId.Value);

            return query
                .Include(x => x.Recipe)
                .Include(x => x.Ingredient)
                .ToList()
                .Select(x => x.GetViewModel)
                .ToList();
        }

        public RecipeIngredientViewModel? GetElement(RecipeIngredientSearchModel model)
        {
            using var context = new RecipesDatabase();
            if (!model.Id.HasValue && !model.RecipeId.HasValue && !model.IngredientId.HasValue)
                return null;

            var entity = context.RecipeIngredients
                .Include(x => x.Recipe)
                .Include(x => x.Ingredient)
                .FirstOrDefault(x =>
                    (model.Id.HasValue && x.Id == model.Id.Value) ||
                    (model.RecipeId.HasValue && model.IngredientId.HasValue &&
                     x.RecipeId == model.RecipeId.Value && x.IngredientId == model.IngredientId.Value));

            return entity?.GetViewModel;
        }

        public RecipeIngredientViewModel? Insert(RecipeIngredientBindingModel model)
        {
            using var context = new RecipesDatabase();
            var entity = RecipeIngredient.Create(model);
            context.RecipeIngredients.Add(entity);
            context.SaveChanges();
            return entity.GetViewModel;
        }

        public RecipeIngredientViewModel? Update(RecipeIngredientBindingModel model)
        {
            using var context = new RecipesDatabase();
            var entity = context.RecipeIngredients.FirstOrDefault(x => x.Id == model.Id);
            if (entity == null)
                return null;

            entity.Update(model);
            context.SaveChanges();
            return entity.GetViewModel;
        }

        public RecipeIngredientViewModel? Delete(RecipeIngredientBindingModel model)
        {
            using var context = new RecipesDatabase();
            var entity = context.RecipeIngredients
                .Include(x => x.Recipe)
                .Include(x => x.Ingredient)
                .FirstOrDefault(x => x.Id == model.Id);

            if (entity == null)
                return null;

            context.RecipeIngredients.Remove(entity);
            context.SaveChanges();
            return entity.GetViewModel;
        }
    }
}
