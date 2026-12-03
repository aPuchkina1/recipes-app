using Microsoft.AspNetCore.Mvc;
using RecipesContracts.BindingModels;
using RecipesContracts.BusinessLogicContracts;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class IngredientController : ControllerBase
    {
        private readonly IIngredientLogic _ingredientLogic;

        public IngredientController(IIngredientLogic ingredientLogic)
        {
            _ingredientLogic = ingredientLogic;
        }

        [HttpGet]
        public ActionResult<List<IngredientViewModel>> GetAll()
        {
            var result = _ingredientLogic.ReadList(null);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public ActionResult<IngredientViewModel> GetById(int id)
        {
            var result = _ingredientLogic.ReadElement(new IngredientSearchModel { Id = id });
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public ActionResult<List<IngredientViewModel>> GetFiltered(IngredientSearchModel model)
        {
            var result = _ingredientLogic.ReadList(model);
            return Ok(result);
        }

        [HttpPost]
        public IActionResult Create(IngredientBindingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_ingredientLogic.Create(model))
                return Ok();

            return BadRequest("Ошибка при создании ингредиента");
        }

        [HttpPost]
        public IActionResult Update(IngredientBindingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_ingredientLogic.Update(model))
                return Ok();

            return NotFound("Ошибка при обновлении ингредиента");
        }

        [HttpPost]
        public IActionResult Delete(IngredientBindingModel model)
        {
            if (_ingredientLogic.Delete(model))
                return Ok();

            return NotFound("Ошибка при удалении ингредиента");
        }
    }
}
