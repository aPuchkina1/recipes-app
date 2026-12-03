using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;
using System.Security.Claims;

namespace RecipesWebApp.Controllers
{
    [Authorize]
    public class FavoritesController : Controller
    {
        [HttpGet]
        public IActionResult Index(string? search = null, int page = 1)
        {
            const int pageSize = 8;
            if (page < 1) page = 1;

            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId))
                return RedirectToAction("Login", "Home");

            var favorites = APIClient.PostRequest<FavoriteSearchModel, List<FavoriteViewModel>>(
                "api/favorite/getfiltered",
                new FavoriteSearchModel { UserId = userId }
            ) ?? new List<FavoriteViewModel>();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();

                favorites = favorites.Where(f =>
                {
                    try
                    {
                        var recipe = APIClient.GetRequest<RecipeViewModel>(
                            $"api/recipe/getbyid/{f.RecipeId}");
                        return recipe != null &&
                               recipe.Title.Contains(s, StringComparison.OrdinalIgnoreCase);
                    }
                    catch
                    {
                        return false;
                    }
                }).ToList();
            }

            var totalCount = favorites.Count;
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            if (totalPages < 1) totalPages = 1;
            if (page > totalPages) page = totalPages;

            var pageItems = favorites
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalCount = totalCount;
            ViewBag.Search = search ?? "";

            return View(pageItems);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int recipeId)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId))
            {
                return RedirectToAction("Login", "Home");
            }

            var model = new FavoriteBindingModel
            {
                UserId = userId,
                RecipeId = recipeId
            };

            APIClient.PostRequest("api/favorite/create", model);
            return RedirectToAction("Details", "Recipes", new { id = recipeId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int recipeId)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId))
            {
                return RedirectToAction("Login", "Home");
            }

            var model = new FavoriteBindingModel
            {
                UserId = userId,
                RecipeId = recipeId
            };

            APIClient.PostRequest("api/favorite/delete", model);

            return RedirectToAction("Index");
        }
    }
}
