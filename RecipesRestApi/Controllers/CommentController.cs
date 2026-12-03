using Microsoft.AspNetCore.Mvc;
using RecipesContracts.BindingModels;
using RecipesContracts.BusinessLogicContracts;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class CommentController : ControllerBase
    {
        private readonly ICommentLogic _commentLogic;

        public CommentController(ICommentLogic commentLogic)
        {
            _commentLogic = commentLogic;
        }

        [HttpGet]
        public ActionResult<List<CommentViewModel>> GetAll()
        {
            var result = _commentLogic.ReadList(null);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public ActionResult<CommentViewModel> GetById(int id)
        {
            var result = _commentLogic.ReadElement(new CommentSearchModel { Id = id });
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public ActionResult<List<CommentViewModel>> GetFiltered(CommentSearchModel model)
        {
            var result = _commentLogic.ReadList(model);
            return Ok(result);
        }

        [HttpPost]
        public IActionResult Create(CommentBindingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_commentLogic.Create(model))
                return Ok();

            return BadRequest("Ошибка при создании комментария");
        }

        [HttpPost]
        public IActionResult Update(CommentBindingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_commentLogic.Update(model))
                return Ok();

            return NotFound("Ошибка при обновлении комментария");
        }

        [HttpPost]
        public IActionResult Delete(CommentBindingModel model)
        {
            if (_commentLogic.Delete(model))
                return Ok();

            return NotFound("Ошибка при удалении комментария");
        }
    }
}
