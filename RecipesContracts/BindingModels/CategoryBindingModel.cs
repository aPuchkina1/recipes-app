using RecipesDataModels.Models;
using System.ComponentModel.DataAnnotations;

namespace RecipesContracts.BindingModels
{
    public class CategoryBindingModel : ICategory
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название категории обязательно")]
        [StringLength(100, ErrorMessage = "Название категории не должно превышать 100 символов")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Описание обязательно")]
        [StringLength(500, ErrorMessage = "Описание не должно превышать 500 символов")]
        public string Description { get; set; } = string.Empty;
    }
}
