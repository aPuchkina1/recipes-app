using Microsoft.AspNetCore.Mvc;
using RecipesContracts.BindingModels;
using RecipesContracts.BusinessLogicContracts;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class AppUserController : ControllerBase
    {
        private readonly IAppUserLogic _userLogic;

        public AppUserController(IAppUserLogic userLogic)
        {
            _userLogic = userLogic;
        }

        [HttpGet]
        public ActionResult<List<AppUserViewModel>> GetAll()
        {
            var result = _userLogic.ReadList(null);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public ActionResult<AppUserViewModel> GetById(int id)
        {
            var result = _userLogic.ReadElement(new AppUserSearchModel { Id = id });
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public ActionResult<List<AppUserViewModel>> GetFiltered(AppUserSearchModel model)
        {
            var result = _userLogic.ReadList(model);
            return Ok(result);
        }

        [HttpPost]
        public IActionResult Create(AppUserBindingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_userLogic.Create(model))
                return Ok();

            return BadRequest("Ошибка при создании пользователя");
        }

        [HttpPost]
        public IActionResult Update(AppUserBindingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_userLogic.Update(model))
                return Ok();

            return NotFound("Ошибка при обновлении пользователя");
        }

        [HttpPost]
        public IActionResult Delete(AppUserBindingModel model)
        {
            if (_userLogic.Delete(model))
                return Ok();

            return NotFound("Ошибка при удалении пользователя");
        }

        [HttpPost]
        public ActionResult<AppUserViewModel> Login(AppUserLoginBindingModel model)
        {
            if (model == null ||
                string.IsNullOrWhiteSpace(model.Email) ||
                string.IsNullOrWhiteSpace(model.PasswordHash))
            {
                return BadRequest("Не указан логин или пароль");
            }

            var users = _userLogic.ReadList(new AppUserSearchModel
            {
                Email = model.Email,
                PasswordHash = model.PasswordHash
            });

            var user = users?.FirstOrDefault();
            if (user == null)
                return Unauthorized("Неверный email или пароль");

            if (user.IsBlocked)
                return Unauthorized("Пользователь заблокирован");

            return Ok(user);
        }


        [HttpPost]
        public ActionResult<AppUserViewModel> Register(AppUserBindingModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = _userLogic.ReadList(new AppUserSearchModel
            {
                Email = model.Email
            });

            if (existing != null && existing.Any())
                return Conflict("Пользователь с таким email уже существует.");

            var result = _userLogic.Create(model);

            if (!result)
                return BadRequest("Ошибка при создании пользователя");

            var createdUser = _userLogic.ReadList(new AppUserSearchModel
            {
                Email = model.Email
            })?.FirstOrDefault();

            return Ok(createdUser);
        }

    }
}
