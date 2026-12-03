using RecipesContracts.BindingModels;
using RecipesContracts.ViewModels;
using RecipesDataModels.Models;
using System.ComponentModel.DataAnnotations;

namespace RecipesDatabaseImplement.Models
{
    public class Ingredient : IIngredient
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public virtual List<RecipeIngredient> RecipeIngredients { get; set; } = new();

        public static Ingredient Create(IngredientBindingModel model)
        {
            if (model == null) return null!;
            return new Ingredient
            {
                Id = model.Id,
                Name = model.Name
            };
        }

        public void Update(IngredientBindingModel? model)
        {
            if (model == null) return;
            Name = model.Name;
        }

        public IngredientViewModel GetViewModel => new()
        {
            Id = Id,
            Name = Name
        };
    }
}
