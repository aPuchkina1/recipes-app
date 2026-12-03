using Microsoft.AspNetCore.Mvc;
using RecipesContracts.BindingModels;
using RecipesContracts.BusinessLogicContracts;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryLogic _categoryLogic;

        public CategoryController(ICategoryLogic categoryLogic)
        {
            _categoryLogic = categoryLogic;
        }

        [HttpGet]
        public ActionResult<List<CategoryViewModel>> GetAll()
        {
            var result = _categoryLogic.ReadList(null);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public ActionResult<CategoryViewModel> GetById(int id)
        {
            var result = _categoryLogic.ReadElement(new CategorySearchModel { Id = id });
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public ActionResult<List<CategoryViewModel>> GetFiltered(CategorySearchModel model)
        {
            var result = _categoryLogic.ReadList(model);
            return Ok(result);
        }

        [HttpPost]
        public IActionResult Create(CategoryBindingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_categoryLogic.Create(model))
                return Ok();

            return BadRequest("Ошибка при создании категории");
        }

        [HttpPost]
        public IActionResult Update(CategoryBindingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_categoryLogic.Update(model))
                return Ok();

            return NotFound("Ошибка при обновлении категории");
        }

        [HttpPost]
        public IActionResult Delete(CategoryBindingModel model)
        {
            if (_categoryLogic.Delete(model))
                return Ok();

            return NotFound("Ошибка при удалении категории");
        }
    }
}
