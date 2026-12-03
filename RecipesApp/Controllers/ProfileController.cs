using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipesContracts.BindingModels;
using RecipesContracts.ViewModels;
using System.Security.Claims;

namespace RecipesWebApp.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private int? GetCurrentUserId()
        {
            var idString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(idString, out var id))
                return id;
            return null;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return RedirectToAction("Login", "Home");

            var user = APIClient.GetRequest<AppUserViewModel>($"api/appuser/getbyid/{userId}");
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpGet]
        public IActionResult Edit()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return RedirectToAction("Login", "Home");

            var user = APIClient.GetRequest<AppUserViewModel>($"api/appuser/getbyid/{userId}");
            if (user == null) return NotFound();

            var model = new AppUserBindingModel
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                PasswordHash = user.PasswordHash,
                Role = user.Role,
                CreatedAt = user.CreatedAt,
                IsBlocked = user.IsBlocked
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(AppUserBindingModel model)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return RedirectToAction("Login", "Home");

            if (!ModelState.IsValid)
                return View(model);

            model.Id = userId.Value;

            var existing = APIClient.GetRequest<AppUserViewModel>($"api/appuser/getbyid/{userId}");
            if (existing != null)
            {
                model.Role = existing.Role;
                model.CreatedAt = existing.CreatedAt;
                model.IsBlocked = existing.IsBlocked;
            }

            APIClient.PostRequest("api/appuser/update", model);
            return RedirectToAction("Index");
        }
    }
}
