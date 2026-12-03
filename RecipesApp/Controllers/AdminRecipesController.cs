using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipesContracts.BindingModels;
using RecipesContracts.ViewModels;

namespace RecipesWebApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminRecipesController : Controller
    {
        [HttpGet]
        public IActionResult Index(
            string? title,
            int? categoryId,
            int? authorId,
            string? status,
            string? sort,
            int page = 1)
        {
            const int pageSize = 10;
            if (page < 1) page = 1;

            var recipes = APIClient.GetRequest<List<RecipeViewModel>>("api/recipe/getall") ?? new List<RecipeViewModel>();

            if (!string.IsNullOrWhiteSpace(title))
            {
                var t = title.Trim();
                recipes = recipes
                    .Where(r => !string.IsNullOrWhiteSpace(r.Title) &&
                                r.Title.Contains(t, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (categoryId.HasValue && categoryId.Value > 0)
                recipes = recipes.Where(r => r.CategoryId == categoryId.Value).ToList();

            if (authorId.HasValue && authorId.Value > 0)
                recipes = recipes.Where(r => r.AuthorId == authorId.Value).ToList();

            status = string.IsNullOrWhiteSpace(status) ? "all" : status;
            recipes = status switch
            {
                "published" => recipes.Where(r => r.IsPublished).ToList(),
                "hidden" => recipes.Where(r => !r.IsPublished).ToList(),
                _ => recipes
            };

            sort = string.IsNullOrWhiteSpace(sort) ? "newest" : sort;
            recipes = sort switch
            {
                "oldest" => recipes.OrderBy(r => r.CreatedAt).ThenBy(r => r.Id).ToList(),
                "rating_desc" => recipes.OrderByDescending(r => r.AverageRating).ThenByDescending(r => r.CreatedAt).ToList(),
                "rating_asc" => recipes.OrderBy(r => r.AverageRating).ThenByDescending(r => r.CreatedAt).ToList(),
                "title" => recipes.OrderBy(r => r.Title).ThenByDescending(r => r.CreatedAt).ToList(),
                _ => recipes.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id).ToList(),
            };

            var totalCount = recipes.Count;
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            if (totalPages < 1) totalPages = 1;
            if (page > totalPages) page = totalPages;

            var pageItems = recipes
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var categories = APIClient.GetRequest<List<CategoryViewModel>>("api/category/getall") ?? new();
            ViewBag.Categories = categories.OrderBy(c => c.Name).ToList();

            ViewBag.Title = title ?? "";
            ViewBag.CategoryId = categoryId ?? 0;
            ViewBag.AuthorId = authorId ?? 0;
            ViewBag.Status = status;
            ViewBag.Sort = sort;

            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalCount = totalCount;
            ViewBag.PageSize = pageSize;

            return View(pageItems);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Publish(int id, string? returnUrl = null)
        {
            var recipe = APIClient.GetRequest<RecipeViewModel>($"api/recipe/getbyid/{id}");
            if (recipe == null) return NotFound();

            var model = new RecipeBindingModel
            {
                Id = recipe.Id,
                Title = recipe.Title,
                Description = recipe.Description,
                Instructions = recipe.Instructions,
                PrepTimeMinutes = recipe.PrepTimeMinutes,
                CookTimeMinutes = recipe.CookTimeMinutes,
                Servings = recipe.Servings,
                ImagePath = recipe.ImagePath,
                CategoryId = recipe.CategoryId,
                AuthorId = recipe.AuthorId,
                CreatedAt = recipe.CreatedAt,
                UpdatedAt = DateTime.Now,
                IsPublished = true
            };

            APIClient.PostRequest("api/recipe/update", model);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Hide(int id, string? returnUrl = null)
        {
            var recipe = APIClient.GetRequest<RecipeViewModel>($"api/recipe/getbyid/{id}");
            if (recipe == null) return NotFound();

            var model = new RecipeBindingModel
            {
                Id = recipe.Id,
                Title = recipe.Title,
                Description = recipe.Description,
                Instructions = recipe.Instructions,
                PrepTimeMinutes = recipe.PrepTimeMinutes,
                CookTimeMinutes = recipe.CookTimeMinutes,
                Servings = recipe.Servings,
                ImagePath = recipe.ImagePath,
                CategoryId = recipe.CategoryId,
                AuthorId = recipe.AuthorId,
                CreatedAt = recipe.CreatedAt,
                UpdatedAt = DateTime.Now,
                IsPublished = false
            };

            APIClient.PostRequest("api/recipe/update", model);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, string? returnUrl = null)
        {
            var recipe = APIClient.GetRequest<RecipeViewModel>($"api/recipe/getbyid/{id}");
            if (recipe == null) return NotFound();

            var model = new RecipeBindingModel
            {
                Id = recipe.Id,
                Title = recipe.Title,
                Description = recipe.Description ?? "",
                Instructions = recipe.Instructions ?? "",
                PrepTimeMinutes = recipe.PrepTimeMinutes,
                CookTimeMinutes = recipe.CookTimeMinutes,
                Servings = recipe.Servings,
                ImagePath = recipe.ImagePath,
                CategoryId = recipe.CategoryId,
                AuthorId = recipe.AuthorId,
                CreatedAt = recipe.CreatedAt,
                UpdatedAt = recipe.UpdatedAt,
                IsPublished = recipe.IsPublished
            };

            APIClient.PostRequest("api/recipe/delete", model);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index");
        }
    }
}
