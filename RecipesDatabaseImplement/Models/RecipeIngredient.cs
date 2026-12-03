using RecipesContracts.BindingModels;
using RecipesContracts.ViewModels;
using RecipesDataModels.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecipesDatabaseImplement.Models
{
    public class RecipeIngredient : IRecipeIngredient
    {
        public int Id { get; set; }

        [Required]
        public int RecipeId { get; set; }

        [Required]
        public int IngredientId { get; set; }

        public decimal Quantity { get; set; }

        [Required]
        public string Unit { get; set; } = string.Empty;

        [ForeignKey("RecipeId")]
        public virtual Recipe? Recipe { get; set; }

        [ForeignKey("IngredientId")]
        public virtual Ingredient? Ingredient { get; set; }

        public static RecipeIngredient Create(RecipeIngredientBindingModel model)
        {
            if (model == null) return null!;
            return new RecipeIngredient
            {
                Id = model.Id,
                RecipeId = model.RecipeId,
                IngredientId = model.IngredientId,
                Quantity = model.Quantity,
                Unit = model.Unit
            };
        }

        public void Update(RecipeIngredientBindingModel? model)
        {
            if (model == null) return;
            RecipeId = model.RecipeId;
            IngredientId = model.IngredientId;
            Quantity = model.Quantity;
            Unit = model.Unit;
        }

        public RecipeIngredientViewModel GetViewModel => new()
        {
            Id = Id,
            RecipeId = RecipeId,
            IngredientId = IngredientId,
            Quantity = Quantity,
            Unit = Unit,
            IngredientName = Ingredient?.Name
        };
    }
}
