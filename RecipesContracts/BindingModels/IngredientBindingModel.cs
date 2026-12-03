using RecipesDataModels.Models;
using System.ComponentModel.DataAnnotations;

namespace RecipesContracts.BindingModels
{
    public class IngredientBindingModel : IIngredient
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название ингредиента обязательно")]
        [StringLength(150, ErrorMessage = "Название ингредиента не должно превышать 150 символов")]
        public string Name { get; set; } = string.Empty;
    }
}
