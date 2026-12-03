using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.ViewModels;
using RecipesWebApp.Services.Pdf;
using System.Globalization;
using System.Security.Claims;


namespace RecipesWebApp.Controllers
{
    public class RecipesController : Controller
    {
        private readonly IWebHostEnvironment _env;

        public RecipesController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var recipes = APIClient.GetRequest<List<RecipeViewModel>>("api/recipe/getall");
            return View(recipes);
        }

        [HttpGet]
        public IActionResult Details(int id, int commentPage = 1)
        {
            var recipe = APIClient.GetRequest<RecipeViewModel>($"api/recipe/getbyid/{id}");
            if (recipe == null) return NotFound();

            var ingredients = APIClient.PostRequest<RecipeIngredientSearchModel, List<RecipeIngredientViewModel>>(
                "api/recipeingredient/getfiltered",
                new RecipeIngredientSearchModel { RecipeId = id });

            const int pageSize = 5;
            if (commentPage < 1) commentPage = 1;

            var comments = APIClient.PostRequest<CommentSearchModel, List<CommentViewModel>>(
                "api/comment/getfiltered",
                new CommentSearchModel { RecipeId = id });

            var filteredComments = (comments ?? new List<CommentViewModel>())
                .Where(c => !c.IsDeleted)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();

            var totalComments = filteredComments.Count;
            var totalPages = (int)Math.Ceiling(totalComments / (double)pageSize);
            if (totalPages < 1) totalPages = 1;
            if (commentPage > totalPages) commentPage = totalPages;

            ViewBag.Comments = filteredComments
                .Skip((commentPage - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CommentPage = commentPage;
            ViewBag.CommentTotalPages = totalPages;
            ViewBag.CommentPageSize = pageSize;
            ViewBag.CommentTotalCount = totalComments;

            ViewBag.Ingredients = ingredients ?? new List<RecipeIngredientViewModel>();

            bool isFavorite = false;
            int? favoriteId = null;

            if (User.Identity?.IsAuthenticated == true)
            {
                var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(userIdStr, out var userId))
                {
                    var favorites = APIClient.PostRequest<FavoriteSearchModel, List<FavoriteViewModel>>(
                        "api/favorite/getfiltered",
                        new FavoriteSearchModel
                        {
                            UserId = userId,
                            RecipeId = id
                        });

                    var fav = favorites?.FirstOrDefault();
                    if (fav != null)
                    {
                        isFavorite = true;
                        favoriteId = fav.Id;
                    }
                }
            }

            int? userRating = null;

            if (User.Identity?.IsAuthenticated == true)
            {
                var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(userIdStr, out var userId))
                {
                    var ratings = APIClient.PostRequest<RatingSearchModel, List<RatingViewModel>>(
                        "api/rating/getfiltered",
                        new RatingSearchModel { UserId = userId, RecipeId = id });

                    var r = ratings?.FirstOrDefault();
                    if (r != null) userRating = r.Score;
                }
            }

            ViewBag.UserRating = userRating;
            ViewBag.IsFavorite = isFavorite;
            ViewBag.FavoriteId = favoriteId;

            return View(recipe);
        }

        [Authorize]
        [HttpGet]
        public IActionResult Create()
        {
            var categories = APIClient.GetRequest<List<CategoryViewModel>>("api/category/getall");
            ViewBag.Categories = categories;

            var ingredients = APIClient.GetRequest<List<IngredientViewModel>>("api/ingredient/getall");
            ViewBag.Ingredients = ingredients ?? new List<IngredientViewModel>();

            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(
            RecipeBindingModel model,
            IFormFile? imageFile,
            List<string> IngredientNames,
            List<string> IngredientQuantities,
            List<string> IngredientUnits)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = APIClient.GetRequest<List<CategoryViewModel>>("api/category/getall") ?? new();
                ViewBag.Ingredients = APIClient.GetRequest<List<IngredientViewModel>>("api/ingredient/getall") ?? new();
                return View(model);
            }

            if (APIClient.User == null)
                return RedirectToAction("Login", "Home");

            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "images");
                Directory.CreateDirectory(uploadsFolder);

                var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                imageFile.CopyTo(stream);

                model.ImagePath = "/images/" + fileName;
            }

            model.AuthorId = APIClient.User.Id;

            APIClient.PostRequest("api/recipe/create", model);

            var createdList = APIClient.PostRequest<RecipeSearchModel, List<RecipeViewModel>>(
                "api/recipe/getfiltered",
                new RecipeSearchModel
                {
                    Title = model.Title,
                    AuthorId = model.AuthorId
                });

            var createdRecipe = createdList?
                .OrderByDescending(r => r.Id)
                .FirstOrDefault();

            if (createdRecipe == null)
            {
                ModelState.AddModelError("", "Рецепт создан, но не удалось получить его Id.");
                ViewBag.Categories = APIClient.GetRequest<List<CategoryViewModel>>("api/category/getall") ?? new();
                ViewBag.Ingredients = APIClient.GetRequest<List<IngredientViewModel>>("api/ingredient/getall") ?? new();
                return View(model);
            }

            var count = Math.Min(
                IngredientNames?.Count ?? 0,
                Math.Min(IngredientQuantities?.Count ?? 0, IngredientUnits?.Count ?? 0));

            for (int i = 0; i < count; i++)
            {
                var name = IngredientNames[i]?.Trim();
                var unitRaw = IngredientUnits[i]?.Trim();
                var qtyRaw = IngredientQuantities[i]?.Trim();

                if (string.IsNullOrWhiteSpace(name) &&
                    string.IsNullOrWhiteSpace(unitRaw) &&
                    string.IsNullOrWhiteSpace(qtyRaw))
                    continue;

                if (string.IsNullOrWhiteSpace(name))
                    continue;

                var existing = APIClient.PostRequest<IngredientSearchModel, List<IngredientViewModel>>(
                    "api/ingredient/getfiltered",
                    new IngredientSearchModel { Name = name });

                int ingredientId;

                if (existing != null && existing.Any())
                {
                    ingredientId = existing.First().Id;
                }
                else
                {
                    APIClient.PostRequest("api/ingredient/create", new IngredientBindingModel { Name = name });

                    var createdIngList = APIClient.PostRequest<IngredientSearchModel, List<IngredientViewModel>>(
                        "api/ingredient/getfiltered",
                        new IngredientSearchModel { Name = name });

                    var createdIng = createdIngList?.FirstOrDefault();
                    if (createdIng == null)
                        continue;

                    ingredientId = createdIng.Id;
                }

                decimal quantity = 0m;
                if (!string.IsNullOrWhiteSpace(qtyRaw))
                {
                    if (!decimal.TryParse(qtyRaw, NumberStyles.Any, CultureInfo.CurrentCulture, out quantity))
                    {
                        decimal.TryParse(qtyRaw.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out quantity);
                    }
                }
                if (quantity <= 0m) quantity = 1m;

                var unit = string.IsNullOrWhiteSpace(unitRaw) ? "шт" : unitRaw;

                APIClient.PostRequest("api/recipeingredient/create", new RecipeIngredientBindingModel
                {
                    RecipeId = createdRecipe.Id,
                    IngredientId = ingredientId,
                    Quantity = quantity,
                    Unit = unit
                });
            }

            return RedirectToAction("Details", new { id = createdRecipe.Id });
        }

        [Authorize]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var recipe = APIClient.GetRequest<RecipeViewModel>($"api/recipe/getbyid/{id}");
            if (recipe == null) return NotFound();

            var categories = APIClient.GetRequest<List<CategoryViewModel>>("api/category/getall");
            ViewBag.Categories = categories ?? new List<CategoryViewModel>();

            var allIngredients = APIClient.GetRequest<List<IngredientViewModel>>("api/ingredient/getall");
            ViewBag.Ingredients = allIngredients ?? new List<IngredientViewModel>();

            var recipeIngredients = APIClient.PostRequest<RecipeIngredientSearchModel, List<RecipeIngredientViewModel>>(
                "api/recipeingredient/getfiltered",
                new RecipeIngredientSearchModel { RecipeId = id }
            ) ?? new List<RecipeIngredientViewModel>();

            ViewBag.RecipeIngredients = recipeIngredients;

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
                IsPublished = recipe.IsPublished
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(
            RecipeBindingModel model,
            IFormFile? imageFile,
            List<string> IngredientNames,
            List<string> IngredientQuantities,
            List<string> IngredientUnits)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = APIClient.GetRequest<List<CategoryViewModel>>("api/category/getall") ?? new();
                ViewBag.Ingredients = APIClient.GetRequest<List<IngredientViewModel>>("api/ingredient/getall") ?? new();
                ViewBag.RecipeIngredients = APIClient.PostRequest<RecipeIngredientSearchModel, List<RecipeIngredientViewModel>>(
                    "api/recipeingredient/getfiltered",
                    new RecipeIngredientSearchModel { RecipeId = model.Id }
                ) ?? new();

                return View(model);
            }

            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "images");
                Directory.CreateDirectory(uploadsFolder);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                model.ImagePath = "/images/" + fileName;
            }

            var existingRecipe = APIClient.GetRequest<RecipeViewModel>($"api/recipe/getbyid/{model.Id}");
            if (existingRecipe == null)
                return NotFound();

            var updateModel = new RecipeBindingModel
            {
                Id = existingRecipe.Id,

                Title = string.IsNullOrWhiteSpace(model.Title) ? existingRecipe.Title : model.Title.Trim(),
                Description = model.Description ?? existingRecipe.Description ?? string.Empty,
                Instructions = string.IsNullOrWhiteSpace(model.Instructions) ? existingRecipe.Instructions : model.Instructions,

                PrepTimeMinutes = model.PrepTimeMinutes,
                CookTimeMinutes = model.CookTimeMinutes,
                Servings = model.Servings,

                CategoryId = model.CategoryId > 0 ? model.CategoryId : existingRecipe.CategoryId,
                ImagePath = string.IsNullOrWhiteSpace(model.ImagePath) ? existingRecipe.ImagePath : model.ImagePath,

                AuthorId = existingRecipe.AuthorId,
                CreatedAt = existingRecipe.CreatedAt,
                IsPublished = existingRecipe.IsPublished,

                UpdatedAt = DateTime.Now
            };

            APIClient.PostRequest("api/recipe/update", updateModel);

            var existingLinks = APIClient.PostRequest<RecipeIngredientSearchModel, List<RecipeIngredientViewModel>>(
                "api/recipeingredient/getfiltered",
                new RecipeIngredientSearchModel { RecipeId = model.Id }
            ) ?? new List<RecipeIngredientViewModel>();

            foreach (var link in existingLinks)
            {
                APIClient.PostRequest("api/recipeingredient/delete", new RecipeIngredientBindingModel
                {
                    Id = link.Id,
                    RecipeId = link.RecipeId,
                    IngredientId = link.IngredientId,
                    Quantity = link.Quantity,
                    Unit = link.Unit
                });
            }

            var count = Math.Min(
                IngredientNames?.Count ?? 0,
                Math.Min(IngredientQuantities?.Count ?? 0, IngredientUnits?.Count ?? 0));

            for (int i = 0; i < count; i++)
            {
                var name = IngredientNames[i]?.Trim();
                var unitRaw = IngredientUnits[i]?.Trim();
                var qtyRaw = IngredientQuantities[i]?.Trim();

                if (string.IsNullOrWhiteSpace(name) &&
                    string.IsNullOrWhiteSpace(unitRaw) &&
                    string.IsNullOrWhiteSpace(qtyRaw))
                    continue;

                if (string.IsNullOrWhiteSpace(name))
                    continue;

                var existing = APIClient.PostRequest<IngredientSearchModel, List<IngredientViewModel>>(
                    "api/ingredient/getfiltered",
                    new IngredientSearchModel { Name = name });

                int ingredientId;

                if (existing != null && existing.Any())
                {
                    ingredientId = existing.First().Id;
                }
                else
                {
                    APIClient.PostRequest("api/ingredient/create", new IngredientBindingModel { Name = name });

                    var createdIngList = APIClient.PostRequest<IngredientSearchModel, List<IngredientViewModel>>(
                        "api/ingredient/getfiltered",
                        new IngredientSearchModel { Name = name });

                    var createdIng = createdIngList?.FirstOrDefault();
                    if (createdIng == null)
                        continue;

                    ingredientId = createdIng.Id;
                }

                decimal quantity = 0m;
                if (!string.IsNullOrWhiteSpace(qtyRaw))
                {
                    if (!decimal.TryParse(qtyRaw, NumberStyles.Any, CultureInfo.CurrentCulture, out quantity))
                    {
                        decimal.TryParse(qtyRaw.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out quantity);
                    }
                }
                if (quantity <= 0m) quantity = 1m;

                var unit = string.IsNullOrWhiteSpace(unitRaw) ? "шт" : unitRaw;

                APIClient.PostRequest("api/recipeingredient/create", new RecipeIngredientBindingModel
                {
                    RecipeId = model.Id,
                    IngredientId = ingredientId,
                    Quantity = quantity,
                    Unit = unit
                });
            }

            return RedirectToAction("Details", new { id = model.Id });
        }

        [Authorize]
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var recipe = APIClient.GetRequest<RecipeViewModel>($"api/recipe/getbyid/{id}");
            if (recipe == null) return NotFound();

            return View(recipe);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(RecipeBindingModel model)
        {
            var recipe = APIClient.GetRequest<RecipeViewModel>($"api/recipe/getbyid/{model.Id}");
            if (recipe == null) return NotFound();

            var links = APIClient.PostRequest<RecipeIngredientSearchModel, List<RecipeIngredientViewModel>>(
                "api/recipeingredient/getfiltered",
                new RecipeIngredientSearchModel { RecipeId = recipe.Id }
            ) ?? new List<RecipeIngredientViewModel>();

            foreach (var link in links)
            {
                APIClient.PostRequest("api/recipeingredient/delete", new RecipeIngredientBindingModel
                {
                    Id = link.Id,
                    RecipeId = link.RecipeId,
                    IngredientId = link.IngredientId,
                    Quantity = link.Quantity,
                    Unit = link.Unit
                });
            }

            var comments = APIClient.PostRequest<CommentSearchModel, List<CommentViewModel>>(
                "api/comment/getfiltered",
                new CommentSearchModel { RecipeId = recipe.Id }
            ) ?? new List<CommentViewModel>();

            foreach (var c in comments)
            {
                APIClient.PostRequest("api/comment/delete", new CommentBindingModel
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    RecipeId = c.RecipeId,
                    Text = c.Text,
                    CreatedAt = c.CreatedAt,
                    IsDeleted = c.IsDeleted
                });
            }

            var ratings = APIClient.PostRequest<RatingSearchModel, List<RatingViewModel>>(
                "api/rating/getfiltered",
                new RatingSearchModel { RecipeId = recipe.Id }
            ) ?? new List<RatingViewModel>();

            foreach (var r in ratings)
            {
                APIClient.PostRequest("api/rating/delete", new RatingBindingModel
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    RecipeId = r.RecipeId,
                    Score = r.Score
                });
            }

            var favorites = APIClient.PostRequest<FavoriteSearchModel, List<FavoriteViewModel>>(
                "api/favorite/getfiltered",
                new FavoriteSearchModel { RecipeId = recipe.Id }
            ) ?? new List<FavoriteViewModel>();

            foreach (var f in favorites)
            {
                APIClient.PostRequest("api/favorite/delete", new FavoriteBindingModel
                {
                    UserId = f.UserId,
                    RecipeId = f.RecipeId
                });
            }

            var deleteModel = new RecipeBindingModel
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

            APIClient.PostRequest("api/recipe/delete", deleteModel);

            return RedirectToAction("Index", "MyRecipes");

        }

        [HttpGet]
        public IActionResult DownloadPdf(int id)
        {
            var recipe = APIClient.GetRequest<RecipeViewModel>($"api/recipe/getbyid/{id}");
            if (recipe == null) return NotFound();

            var ingredients = APIClient.PostRequest<RecipeIngredientSearchModel, List<RecipeIngredientViewModel>>(
                "api/recipeingredient/getfiltered",
                new RecipeIngredientSearchModel { RecipeId = id }
            ) ?? new List<RecipeIngredientViewModel>();

            var fontPath = Path.Combine(_env.WebRootPath, "fonts", "DejaVuSans.ttf");
            if (!System.IO.File.Exists(fontPath))
                return BadRequest("Не найден шрифт для PDF: wwwroot/fonts/DejaVuSans.ttf");
            byte[]? imageBytes = null;

            if (!string.IsNullOrWhiteSpace(recipe.ImagePath))
            {
                var relPath = recipe.ImagePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString());
                var absPath = Path.Combine(_env.WebRootPath, relPath);

                if (System.IO.File.Exists(absPath))
                {
                    imageBytes = System.IO.File.ReadAllBytes(absPath);
                }
            }

            var bytes = RecipePdfGenerator.Generate(recipe, ingredients, fontPath, imageBytes);


            var safeTitle = string.Join("_", (recipe.Title ?? "recipe")
                .Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));

            var fileName = $"{safeTitle}.pdf";

            return File(bytes, "application/pdf", fileName);
        }

    }
}
