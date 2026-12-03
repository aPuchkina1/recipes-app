using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipesContracts.ViewModels;

namespace RecipesWebApp.Controllers
{
    [Authorize]
    public class MyRecipesController : Controller
    {
        [HttpGet]
        public IActionResult Index(string? search = null, int page = 1)
        {
            const int pageSize = 8;
            if (page < 1) page = 1;

            if (APIClient.User == null)
                return RedirectToAction("Login", "Home");

            var allRecipes = APIClient.GetRequest<List<RecipeViewModel>>("api/recipe/getall")
                             ?? new List<RecipeViewModel>();

            var myRecipes = allRecipes
                .Where(r => r.AuthorId == APIClient.User.Id)
                .ToList();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                myRecipes = myRecipes
                    .Where(r => r.Title.Contains(s, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            var totalCount = myRecipes.Count;
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            if (totalPages < 1) totalPages = 1;
            if (page > totalPages) page = totalPages;

            var pageItems = myRecipes
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalCount = totalCount;
            ViewBag.Search = search ?? "";

            return View(pageItems);
        }
    }
}
