using Microsoft.AspNetCore.Mvc;
using RecipesContracts.BindingModels;
using RecipesContracts.BusinessLogicContracts;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class RatingController : ControllerBase
    {
        private readonly IRatingLogic _ratingLogic;

        public RatingController(IRatingLogic ratingLogic)
        {
            _ratingLogic = ratingLogic;
        }

        [HttpGet]
        public ActionResult<List<RatingViewModel>> GetAll()
        {
            var result = _ratingLogic.ReadList(null);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public ActionResult<RatingViewModel> GetById(int id)
        {
            var result = _ratingLogic.ReadElement(new RatingSearchModel { Id = id });
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public ActionResult<List<RatingViewModel>> GetFiltered(RatingSearchModel model)
        {
            var result = _ratingLogic.ReadList(model);
            return Ok(result);
        }

        [HttpPost]
        public IActionResult Create(RatingBindingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_ratingLogic.Create(model))
                return Ok();

            return BadRequest("Ошибка при создании оценки");
        }

        [HttpPost]
        public IActionResult Update(RatingBindingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_ratingLogic.Update(model))
                return Ok();

            return NotFound("Ошибка при обновлении оценки");
        }

        [HttpPost]
        public IActionResult Delete(RatingBindingModel model)
        {
            if (_ratingLogic.Delete(model))
                return Ok();

            return NotFound("Ошибка при удалении оценки");
        }
    }
}
