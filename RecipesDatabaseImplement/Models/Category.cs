using RecipesContracts.BindingModels;
using RecipesContracts.ViewModels;
using RecipesDataModels.Models;
using System.ComponentModel.DataAnnotations;

namespace RecipesDatabaseImplement.Models
{
    public class Category : ICategory
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public virtual List<Recipe> Recipes { get; set; } = new();

        public static Category Create(CategoryBindingModel model)
        {
            if (model == null) return null!;
            return new Category
            {
                Id = model.Id,
                Name = model.Name,
                Description = model.Description
            };
        }

        public void Update(CategoryBindingModel? model)
        {
            if (model == null) return;
            Name = model.Name;
            Description = model.Description;
        }

        public CategoryViewModel GetViewModel => new()
        {
            Id = Id,
            Name = Name,
            Description = Description
        };
    }
}
