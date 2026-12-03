using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipesContracts.BindingModels;
using System.Security.Claims;

namespace RecipesWebApp.Controllers
{
    [Authorize]
    public class CommentsController : Controller
    {
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(int recipeId, string text)
        {
            if (recipeId <= 0)
                return RedirectToAction("Index", "Home");

            if (string.IsNullOrWhiteSpace(text))
                return RedirectToAction("Details", "Recipes", new { id = recipeId });

            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId))
                return RedirectToAction("Login", "Home");

            var model = new CommentBindingModel
            {
                UserId = userId,
                RecipeId = recipeId,
                Text = text.Trim(),
                IsDeleted = false
            };

            APIClient.PostRequest("api/comment/create", model);

            return RedirectToAction("Details", "Recipes", new { id = recipeId });
        }
    }
}
