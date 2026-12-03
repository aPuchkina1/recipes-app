using System.Net;
using System.Net.Http.Json;
using RecipesContracts.BindingModels;
using RecipesContracts.ViewModels;
using Xunit;

namespace RecipesWebApp.UnitTests.Integration
{
    public class AuthApiIntegrationTests : IClassFixture<TestApiFactory>
    {
        private readonly HttpClient _client;

        public AuthApiIntegrationTests(TestApiFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Register_Success_ShouldReturn200_AndUser()
        {
            var email = $"auth_{Guid.NewGuid():N}@test.local";
            var model = new AppUserBindingModel
            {
                UserName = "user",
                Email = email,
                PasswordHash = "pass"
            };

            var resp = await _client.PostAsJsonAsync("/api/AppUser/Register", model);
            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);

            var user = await resp.Content.ReadFromJsonAsync<AppUserViewModel>();
            Assert.NotNull(user);
            Assert.Equal(email, user!.Email);
        }

        [Fact]
        public async Task Register_DuplicateEmail_ShouldReturn409()
        {
            var email = $"dup_{Guid.NewGuid():N}@test.local";
            var model = new AppUserBindingModel
            {
                UserName = "user",
                Email = email,
                PasswordHash = "pass"
            };

            var first = await _client.PostAsJsonAsync("/api/AppUser/Register", model);
            Assert.Equal(HttpStatusCode.OK, first.StatusCode);

            var second = await _client.PostAsJsonAsync("/api/AppUser/Register", model);
            Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        }

        [Fact]
        public async Task Login_Success_ShouldReturn200()
        {
            var email = $"login_{Guid.NewGuid():N}@test.local";
            var pass = "pass123";

            var reg = await _client.PostAsJsonAsync("/api/AppUser/Register",
                new AppUserBindingModel { UserName = "u", Email = email, PasswordHash = pass });
            Assert.Equal(HttpStatusCode.OK, reg.StatusCode);

            var login = await _client.PostAsJsonAsync("/api/AppUser/Login",
                new AppUserLoginBindingModel { Email = email, PasswordHash = pass });

            Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        }

        [Fact]
        public async Task Login_WrongPassword_ShouldReturn401()
        {
            var login = await _client.PostAsJsonAsync("/api/AppUser/Login",
                new AppUserLoginBindingModel { Email = $"no_{Guid.NewGuid():N}@test.local", PasswordHash = "wrong" });

            Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
        }

        [Fact]
        public async Task Login_EmptyFields_ShouldReturn400()
        {
            var login = await _client.PostAsJsonAsync("/api/AppUser/Login",
                new AppUserLoginBindingModel { Email = "", PasswordHash = "" });

            Assert.Equal(HttpStatusCode.BadRequest, login.StatusCode);
        }
    }
}
