using Microsoft.AspNetCore.Mvc;
using RecipesContracts.BindingModels;
using RecipesContracts.BusinessLogicContracts;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class RecipeController : ControllerBase
    {
        private readonly IRecipeLogic _recipeLogic;

        public RecipeController(IRecipeLogic recipeLogic)
        {
            _recipeLogic = recipeLogic;
        }

        [HttpGet]
        public ActionResult<List<RecipeViewModel>> GetAll()
        {
            var result = _recipeLogic.ReadList(null);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public ActionResult<RecipeViewModel> GetById(int id)
        {
            var result = _recipeLogic.ReadElement(new RecipeSearchModel { Id = id });
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public ActionResult<List<RecipeViewModel>> GetFiltered(RecipeSearchModel model)
        {
            var result = _recipeLogic.ReadList(model);
            return Ok(result);
        }

        [HttpPost]
        public IActionResult Create(RecipeBindingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_recipeLogic.Create(model))
                return Ok();

            return BadRequest("Ошибка при создании рецепта");
        }

        [HttpPost]
        public IActionResult Update(RecipeBindingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_recipeLogic.Update(model))
                return Ok();

            return NotFound("Ошибка при обновлении рецепта");
        }

        [HttpPost]
        public IActionResult Delete(RecipeBindingModel model)
        {
            if (_recipeLogic.Delete(model))
                return Ok();

            return NotFound("Ошибка при удалении рецепта");
        }
    }
}
