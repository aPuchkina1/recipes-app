using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;

namespace RecipesWebApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminCommentsController : Controller
    {
        [HttpGet]
        public IActionResult Index(
            int? recipeId,
            string? text,
            string? user,
            string? status,
            string? sort,
            int page = 1)
        {
            const int pageSize = 10;
            if (page < 1) page = 1;

            var search = new CommentSearchModel();
            if (recipeId.HasValue && recipeId.Value > 0)
                search.RecipeId = recipeId;

            var comments = APIClient.PostRequest<CommentSearchModel, List<CommentViewModel>>(
                "api/comment/getfiltered",
                search
            ) ?? new List<CommentViewModel>();

            if (!string.IsNullOrWhiteSpace(text))
            {
                var t = text.Trim();
                comments = comments
                    .Where(c => !string.IsNullOrWhiteSpace(c.Text) &&
                                c.Text.Contains(t, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(user))
            {
                var u = user.Trim();

                comments = comments.Where(c =>
                        (!string.IsNullOrWhiteSpace(c.UserName) &&
                         c.UserName.Contains(u, StringComparison.OrdinalIgnoreCase))
                        || c.UserId.ToString() == u
                    )
                    .ToList();
            }

            status = string.IsNullOrWhiteSpace(status) ? "all" : status;
            comments = status switch
            {
                "active" => comments.Where(c => !c.IsDeleted).ToList(),
                "deleted" => comments.Where(c => c.IsDeleted).ToList(),
                _ => comments
            };

            sort = string.IsNullOrWhiteSpace(sort) ? "newest" : sort;
            comments = sort switch
            {
                "oldest" => comments.OrderBy(c => c.CreatedAt).ThenBy(c => c.Id).ToList(),
                _ => comments.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id).ToList(),
            };

            var totalCount = comments.Count;
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            if (totalPages < 1) totalPages = 1;
            if (page > totalPages) page = totalPages;

            var pageItems = comments
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var allRecipes = APIClient.GetRequest<List<RecipeViewModel>>("api/recipe/getall") ?? new();
            ViewBag.Recipes = allRecipes
                .OrderBy(r => r.Title)
                .Select(r => new { r.Id, r.Title })
                .ToList();

            ViewBag.RecipeId = recipeId ?? 0;
            ViewBag.Text = text ?? "";
            ViewBag.User = user ?? "";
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
        public IActionResult Hide(int id, string? returnUrl = null)
        {
            var comment = APIClient.GetRequest<CommentViewModel>($"api/comment/getbyid/{id}");
            if (comment == null) return NotFound();

            var model = new CommentBindingModel
            {
                Id = comment.Id,
                UserId = comment.UserId,
                RecipeId = comment.RecipeId,
                Text = comment.Text,
                CreatedAt = comment.CreatedAt,
                IsDeleted = true
            };

            APIClient.PostRequest("api/comment/update", model);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Restore(int id, string? returnUrl = null)
        {
            var comment = APIClient.GetRequest<CommentViewModel>($"api/comment/getbyid/{id}");
            if (comment == null) return NotFound();

            var model = new CommentBindingModel
            {
                Id = comment.Id,
                UserId = comment.UserId,
                RecipeId = comment.RecipeId,
                Text = comment.Text,
                CreatedAt = comment.CreatedAt,
                IsDeleted = false
            };

            APIClient.PostRequest("api/comment/update", model);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, string? returnUrl = null)
        {
            var comment = APIClient.GetRequest<CommentViewModel>($"api/comment/getbyid/{id}");
            if (comment == null) return NotFound();

            var model = new CommentBindingModel
            {
                Id = comment.Id,
                UserId = comment.UserId,
                RecipeId = comment.RecipeId,
                Text = comment.Text,
                CreatedAt = comment.CreatedAt,
                IsDeleted = comment.IsDeleted
            };

            APIClient.PostRequest("api/comment/delete", model);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index");
        }
    }
}
