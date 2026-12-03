using Microsoft.EntityFrameworkCore;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;
using RecipesDatabaseImplement.Models;

namespace RecipesDatabaseImplement.Implements
{
    public class CategoryStorage : ICategoryStorage
    {
        public List<CategoryViewModel> GetFullList()
        {
            using var context = new RecipesDatabase();
            return context.Categories
                .Include(x => x.Recipes)
                .ToList()
                .Select(x => x.GetViewModel)
                .ToList();
        }

        public List<CategoryViewModel> GetFilteredList(CategorySearchModel model)
        {
            using var context = new RecipesDatabase();
            var query = context.Categories.AsQueryable();

            if (model.Id.HasValue)
                query = query.Where(x => x.Id == model.Id.Value);

            if (!string.IsNullOrEmpty(model.Name))
                query = query.Where(x => x.Name.Contains(model.Name));

            return query
                .Include(x => x.Recipes)
                .ToList()
                .Select(x => x.GetViewModel)
                .ToList();
        }

        public CategoryViewModel? GetElement(CategorySearchModel model)
        {
            using var context = new RecipesDatabase();
            if (!model.Id.HasValue && string.IsNullOrEmpty(model.Name))
                return null;

            var category = context.Categories
                .Include(x => x.Recipes)
                .FirstOrDefault(x =>
                    (model.Id.HasValue && x.Id == model.Id.Value) ||
                    (!string.IsNullOrEmpty(model.Name) && x.Name.Contains(model.Name)));

            return category?.GetViewModel;
        }

        public CategoryViewModel? Insert(CategoryBindingModel model)
        {
            using var context = new RecipesDatabase();
            var category = Category.Create(model);
            context.Categories.Add(category);
            context.SaveChanges();
            return category.GetViewModel;
        }

        public CategoryViewModel? Update(CategoryBindingModel model)
        {
            using var context = new RecipesDatabase();
            var category = context.Categories.FirstOrDefault(x => x.Id == model.Id);
            if (category == null)
                return null;

            category.Update(model);
            context.SaveChanges();
            return category.GetViewModel;
        }

        public CategoryViewModel? Delete(CategoryBindingModel model)
        {
            using var context = new RecipesDatabase();
            var category = context.Categories
                .Include(x => x.Recipes)
                .FirstOrDefault(x => x.Id == model.Id);

            if (category == null)
                return null;

            context.Categories.Remove(category);
            context.SaveChanges();
            return category.GetViewModel;
        }
    }
}
