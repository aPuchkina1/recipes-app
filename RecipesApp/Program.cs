using Microsoft.AspNetCore.Authentication.Cookies;
using QuestPDF.Infrastructure;
using RecipesBusinessLogic.BusinessLogic;
using RecipesContracts.BusinessLogicContracts;
using RecipesContracts.StoragesContracts;
using RecipesDatabaseImplement.Implements;

var builder = WebApplication.CreateBuilder(args);

QuestPDF.Settings.License = LicenseType.Community;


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

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Home/Login";
        options.LogoutPath = "/Home/Logout";
        options.AccessDeniedPath = "/Home/Login";
    });


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

public partial class Program { };
