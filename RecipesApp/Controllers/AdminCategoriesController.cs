using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipesContracts.BindingModels;
using RecipesContracts.ViewModels;

namespace RecipesWebApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminCategoriesController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var categories = APIClient.GetRequest<List<CategoryViewModel>>("api/category/getall");
            return View(categories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CategoryBindingModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            APIClient.PostRequest("api/category/create", model);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var category = APIClient.GetRequest<CategoryViewModel>($"api/category/getbyid/{id}");
            if (category == null) return NotFound();

            var model = new CategoryBindingModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(CategoryBindingModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            APIClient.PostRequest("api/category/update", model);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var category = APIClient.GetRequest<CategoryViewModel>($"api/category/getbyid/{id}");
            if (category == null) return NotFound();

            var model = new CategoryBindingModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };

            APIClient.PostRequest("api/category/delete", model);
            return RedirectToAction("Index");
        }
    }
}
