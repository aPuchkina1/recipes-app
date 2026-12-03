using RecipesContracts.Attributes;
using RecipesDataModels.Models;

namespace RecipesContracts.ViewModels
{
    public class CategoryViewModel : ICategory
    {
        [Column(visible: false)]
        public int Id { get; set; }

        [Column(title: "Категория", gridViewAutoSize: GridViewAutoSize.Fill, isUseAutoSize: true)]
        public string Name { get; set; } = string.Empty;

        [Column(title: "Описание", gridViewAutoSize: GridViewAutoSize.Fill, isUseAutoSize: true)]
        public string Description { get; set; } = string.Empty;
    }
}
