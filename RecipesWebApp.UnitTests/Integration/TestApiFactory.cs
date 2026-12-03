extern alias api;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RecipesDatabaseImplement;
using ApiProgram = api::Program;

namespace RecipesWebApp.UnitTests.Integration
{
    public class TestApiFactory : WebApplicationFactory<ApiProgram>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");

            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(d =>
                    d.ServiceType == typeof(DbContextOptions<RecipesDatabase>));

                if (descriptor != null)
                    services.Remove(descriptor);

                services.AddDbContext<RecipesDatabase>(options =>
                    options.UseInMemoryDatabase("RecipesTestDb"));
            });
        }
    }
}
