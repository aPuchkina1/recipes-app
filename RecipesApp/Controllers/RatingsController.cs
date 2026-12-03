using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;
using System.Security.Claims;

namespace RecipesWebApp.Controllers
{
    [Authorize]
    public class RatingsController : Controller
    {
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Rate(int recipeId, int score)
        {
            if (recipeId <= 0)
                return RedirectToAction("Index", "Home");

            if (score < 1 || score > 10)
                return RedirectToAction("Details", "Recipes", new { id = recipeId });

            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId))
                return RedirectToAction("Login", "Home");

            var existingRatings = APIClient.PostRequest<RatingSearchModel, List<RatingViewModel>>(
                "api/rating/getfiltered",
                new RatingSearchModel
                {
                    UserId = userId,
                    RecipeId = recipeId
                });

            var existing = existingRatings?.FirstOrDefault();

            if (existing != null)
            {
                var updateModel = new RatingBindingModel
                {
                    Id = existing.Id,
                    UserId = userId,
                    RecipeId = recipeId,
                    Score = score
                };

                APIClient.PostRequest("api/rating/update", updateModel);
            }
            else
            {
                var createModel = new RatingBindingModel
                {
                    UserId = userId,
                    RecipeId = recipeId,
                    Score = score
                };

                APIClient.PostRequest("api/rating/create", createModel);
            }

            return RedirectToAction("Details", "Recipes", new { id = recipeId });
        }
    }
}
