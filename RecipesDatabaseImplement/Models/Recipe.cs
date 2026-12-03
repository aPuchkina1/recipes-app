using RecipesContracts.BindingModels;
using RecipesContracts.ViewModels;
using RecipesDataModels.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipesDatabaseImplement.Models
{
    public class Recipe : IRecipe
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        public string Instructions { get; set; } = string.Empty;

        public int PrepTimeMinutes { get; set; }

        public int CookTimeMinutes { get; set; }

        public int Servings { get; set; }

        public string? ImagePath { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int AuthorId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public bool IsPublished { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }

        [ForeignKey("AuthorId")]
        public virtual AppUser? Author { get; set; }

        public virtual List<RecipeIngredient> RecipeIngredients { get; set; } = new();
        public virtual List<Comment> Comments { get; set; } = new();
        public virtual List<Rating> Ratings { get; set; } = new();
        public virtual List<Favorite> Favorites { get; set; } = new();

        public static Recipe Create(RecipeBindingModel model)
        {
            if (model == null) return null!;
            return new Recipe
            {
                Id = model.Id,
                Title = model.Title,
                Description = model.Description,
                Instructions = model.Instructions,
                PrepTimeMinutes = model.PrepTimeMinutes,
                CookTimeMinutes = model.CookTimeMinutes,
                Servings = model.Servings,
                ImagePath = model.ImagePath ?? string.Empty,
                CategoryId = model.CategoryId,
                AuthorId = model.AuthorId,
                CreatedAt = DateTime.Now,
                UpdatedAt = null,
                IsPublished = true
            };
        }

        public void Update(RecipeBindingModel? model)
        {
            if (model == null) return;
            Title = model.Title;
            Description = model.Description;
            Instructions = model.Instructions;
            PrepTimeMinutes = model.PrepTimeMinutes;
            CookTimeMinutes = model.CookTimeMinutes;
            Servings = model.Servings;
            ImagePath = model.ImagePath;
            CategoryId = model.CategoryId;
            UpdatedAt = DateTime.Now;
            IsPublished = model.IsPublished;
        }

        public RecipeViewModel GetViewModel => new()
        {
            Id = Id,
            Title = Title,
            Description = Description,
            Instructions = Instructions,
            PrepTimeMinutes = PrepTimeMinutes,
            CookTimeMinutes = CookTimeMinutes,
            Servings = Servings,
            ImagePath = ImagePath,
            CategoryId = CategoryId,
            AuthorId = AuthorId,
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt,
            IsPublished = IsPublished,
            AverageRating = Ratings.Any() ? Ratings.Average(r => r.Score) : 0,
            CategoryName = Category?.Name
        };
    }
}
