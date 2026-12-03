using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipesContracts.BindingModels;
using RecipesContracts.ViewModels;
using RecipesWebApp.Models;
using System.Security.Claims;

namespace RecipesWebApp.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index(string? search = null, int page = 1)
        {
            const int pageSize = 12;
            if (page < 1) page = 1;

            var recipes = APIClient.GetRequest<List<RecipeViewModel>>("api/Recipe/GetAll")
                         ?? new List<RecipeViewModel>();

            recipes = recipes.Where(r => r.IsPublished).ToList();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                recipes = recipes
                    .Where(r => !string.IsNullOrWhiteSpace(r.Title) &&
                                r.Title.Contains(s, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            recipes = recipes
                .OrderByDescending(r => r.AverageRating)
                .ThenByDescending(r => r.CreatedAt)
                .ToList();

            var totalCount = recipes.Count;
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            if (totalPages < 1) totalPages = 1;
            if (page > totalPages) page = totalPages;

            var pageItems = recipes
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalCount = totalCount;
            ViewBag.Search = search ?? "";

            return View(pageItems);
        }



        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login() => View();

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            try
            {
                var user = APIClient.PostRequest<AppUserLoginBindingModel, AppUserViewModel>(
                    "/api/AppUser/Login",
                    new AppUserLoginBindingModel
                    {
                        Email = email,
                        PasswordHash = password
                    });


                if (user == null)
                    throw new Exception("Неверный логин или пароль");

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Role, user.Role.ToString())
                };

                var identity = new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme
                );

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(identity));

                APIClient.User = user;

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register() => View();

        [AllowAnonymous]
        [HttpPost]
        public IActionResult Register(AppUserBindingModel model)
        {
            try
            {
                APIClient.PostRequest("api/AppUser/Register", model);
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(model);
            }
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            APIClient.User = null;

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = HttpContext.TraceIdentifier
            });
        }
    }
}
