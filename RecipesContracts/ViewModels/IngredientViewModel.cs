using RecipesContracts.Attributes;
using RecipesDataModels.Models;

namespace RecipesContracts.ViewModels
{
    public class IngredientViewModel : IIngredient
    {
        [Column(visible: false)]
        public int Id { get; set; }

        [Column(title: "Ингредиент", gridViewAutoSize: GridViewAutoSize.Fill, isUseAutoSize: true)]
        public string Name { get; set; } = string.Empty;
    }
}
