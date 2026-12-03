using Moq;
using RecipesBusinessLogic.BusinessLogic;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;
using Xunit;

namespace RecipesWebApp.UnitTests.Cruds
{
    public class RecipeLogicCrudTests
    {
        private readonly Mock<IRecipeStorage> _s = new(MockBehavior.Strict);
        private readonly RecipeLogic _logic;

        public RecipeLogicCrudTests() => _logic = new RecipeLogic(_s.Object);

        private static RecipeBindingModel Valid(int id = 1) => new()
        {
            Id = id,
            Title = "Блины",
            Description = "Классика",
            Instructions = "Смешать, пожарить",
            PrepTimeMinutes = 5,
            CookTimeMinutes = 10,
            Servings = 2,
            CategoryId = 1,
            AuthorId = 1,
            CreatedAt = DateTime.UtcNow,
            IsPublished = true
        };

        [Fact]
        public void ReadList_Null_ReturnsFullList()
        {
            _s.Setup(x => x.GetFullList()).Returns(new List<RecipeViewModel> { new() { Id = 1, Title = "Блины" } });

            Assert.NotNull(_logic.ReadList(null));

            _s.Verify(x => x.GetFullList(), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void ReadElement_ById_ReturnsElement()
        {
            var search = new RecipeSearchModel { Id = 1 };
            _s.Setup(x => x.GetElement(search)).Returns(new RecipeViewModel { Id = 1, Title = "Блины" });

            Assert.NotNull(_logic.ReadElement(search));

            _s.Verify(x => x.GetElement(search), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Create_Valid_ReturnsTrue()
        {
            var bm = Valid();
            _s.Setup(x => x.Insert(bm)).Returns(new RecipeViewModel { Id = 1, Title = bm.Title });

            Assert.True(_logic.Create(bm));

            _s.Verify(x => x.Insert(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Update_Existing_ReturnsTrue()
        {
            var bm = Valid(10);

            _s.Setup(x => x.GetElement(It.Is<RecipeSearchModel>(m => m.Id == bm.Id)))
              .Returns(new RecipeViewModel { Id = bm.Id, Title = bm.Title });

            _s.Setup(x => x.Update(bm))
              .Returns(new RecipeViewModel { Id = bm.Id, Title = bm.Title });

            Assert.True(_logic.Update(bm));

            _s.Verify(x => x.GetElement(It.Is<RecipeSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Update(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Delete_Existing_ReturnsTrue()
        {
            var bm = new RecipeBindingModel { Id = 5 };

            _s.Setup(x => x.GetElement(It.Is<RecipeSearchModel>(m => m.Id == bm.Id)))
              .Returns(new RecipeViewModel { Id = bm.Id, Title = "x" });

            _s.Setup(x => x.Delete(bm))
              .Returns(new RecipeViewModel { Id = bm.Id, Title = "x" });

            Assert.True(_logic.Delete(bm));

            _s.Verify(x => x.GetElement(It.Is<RecipeSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Delete(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Update_NotFound_ReturnsFalse()
        {
            var bm = Valid(999);

            _s.Setup(x => x.GetElement(It.Is<RecipeSearchModel>(m => m.Id == bm.Id)))
              .Returns((RecipeViewModel?)null);

            Assert.False(_logic.Update(bm));

            _s.Verify(x => x.GetElement(It.Is<RecipeSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Update(It.IsAny<RecipeBindingModel>()), Times.Never);
            _s.VerifyNoOtherCalls();
        }
    }
}
