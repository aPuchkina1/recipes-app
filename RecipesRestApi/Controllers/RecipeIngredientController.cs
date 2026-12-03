using Microsoft.AspNetCore.Mvc;
using RecipesContracts.BindingModels;
using RecipesContracts.BusinessLogicContracts;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class RecipeIngredientController : ControllerBase
    {
        private readonly IRecipeIngredientLogic _recipeIngredientLogic;

        public RecipeIngredientController(IRecipeIngredientLogic recipeIngredientLogic)
        {
            _recipeIngredientLogic = recipeIngredientLogic;
        }

        [HttpGet]
        public ActionResult<List<RecipeIngredientViewModel>> GetAll()
        {
            var result = _recipeIngredientLogic.ReadList(null);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public ActionResult<RecipeIngredientViewModel> GetById(int id)
        {
            var result = _recipeIngredientLogic.ReadElement(new RecipeIngredientSearchModel { Id = id });
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public ActionResult<List<RecipeIngredientViewModel>> GetFiltered(RecipeIngredientSearchModel model)
        {
            var result = _recipeIngredientLogic.ReadList(model);
            return Ok(result);
        }

        [HttpPost]
        public IActionResult Create(RecipeIngredientBindingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_recipeIngredientLogic.Create(model))
                return Ok();

            return BadRequest("Ошибка при добавлении ингредиента в рецепт");
        }

        [HttpPost]
        public IActionResult Update(RecipeIngredientBindingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_recipeIngredientLogic.Update(model))
                return Ok();

            return NotFound("Ошибка при обновлении ингредиента в рецепте");
        }

        [HttpPost]
        public IActionResult Delete(RecipeIngredientBindingModel model)
        {
            if (_recipeIngredientLogic.Delete(model))
                return Ok();

            return NotFound("Ошибка при удалении ингредиента из рецепта");
        }
    }
}
