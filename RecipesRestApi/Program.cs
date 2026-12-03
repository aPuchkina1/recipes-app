using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using RecipesBusinessLogic.BusinessLogic;
using RecipesContracts.BusinessLogicContracts;
using RecipesContracts.StoragesContracts;
using RecipesDatabaseImplement;
using RecipesDatabaseImplement.Implements;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<RecipesDatabase>();

// Storages
builder.Services.AddTransient<IAppUserStorage, AppUserStorage>();
builder.Services.AddTransient<ICategoryStorage, CategoryStorage>();
builder.Services.AddTransient<IIngredientStorage, IngredientStorage>();
builder.Services.AddTransient<IRecipeStorage, RecipeStorage>();
builder.Services.AddTransient<IRecipeIngredientStorage, RecipeIngredientStorage>();
builder.Services.AddTransient<IRatingStorage, RatingStorage>();
builder.Services.AddTransient<ICommentStorage, CommentStorage>();
builder.Services.AddTransient<IFavoriteStorage, FavoriteStorage>();

// Logic
builder.Services.AddTransient<IAppUserLogic, AppUserLogic>();
builder.Services.AddTransient<ICategoryLogic, CategoryLogic>();
builder.Services.AddTransient<IIngredientLogic, IngredientLogic>();
builder.Services.AddTransient<IRecipeLogic, RecipeLogic>();
builder.Services.AddTransient<IRecipeIngredientLogic, RecipeIngredientLogic>();
builder.Services.AddTransient<IRatingLogic, RatingLogic>();
builder.Services.AddTransient<ICommentLogic, CommentLogic>();
builder.Services.AddTransient<IFavoriteLogic, FavoriteLogic>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new OpenApiInfo
{
    Title = "RecipesRestApi",
    Version = "v1"
}));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "RecipesRestApi v1"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }