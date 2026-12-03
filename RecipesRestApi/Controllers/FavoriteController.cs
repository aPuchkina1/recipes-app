using Microsoft.AspNetCore.Mvc;
using RecipesContracts.BindingModels;
using RecipesContracts.BusinessLogicContracts;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class FavoriteController : ControllerBase
    {
        private readonly IFavoriteLogic _favoriteLogic;

        public FavoriteController(IFavoriteLogic favoriteLogic)
        {
            _favoriteLogic = favoriteLogic;
        }

        [HttpGet]
        public ActionResult<List<FavoriteViewModel>> GetAll()
        {
            var result = _favoriteLogic.ReadList(null);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public ActionResult<FavoriteViewModel> GetById(int id)
        {
            var result = _favoriteLogic.ReadElement(new FavoriteSearchModel { Id = id });
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public ActionResult<List<FavoriteViewModel>> GetFiltered(FavoriteSearchModel model)
        {
            var result = _favoriteLogic.ReadList(model);
            return Ok(result);
        }

        [HttpPost]
        public IActionResult Create(FavoriteBindingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_favoriteLogic.Create(model))
                return Ok();

            return BadRequest("Ошибка при добавлении в избранное");
        }

        [HttpPost]
        public IActionResult Update(FavoriteBindingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_favoriteLogic.Update(model))
                return Ok();

            return NotFound("Ошибка при обновлении избранного");
        }

        [HttpPost]
        public IActionResult Delete(FavoriteBindingModel model)
        {
            var existing = _favoriteLogic.ReadElement(new FavoriteSearchModel
            {
                UserId = model.UserId,
                RecipeId = model.RecipeId
            });

            if (existing == null)
                return NotFound();

            model.Id = existing.Id;

            if (_favoriteLogic.Delete(model))
                return Ok();

            return BadRequest("Ошибка при удалении избранного");
        }

    }
}
