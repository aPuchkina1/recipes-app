using Moq;
using RecipesBusinessLogic.BusinessLogic;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;
using Xunit;

namespace RecipesWebApp.UnitTests.Cruds
{
    public class RecipeIngredientLogicCrudTests
    {
        private readonly Mock<IRecipeIngredientStorage> _s = new(MockBehavior.Strict);
        private readonly RecipeIngredientLogic _logic;

        public RecipeIngredientLogicCrudTests() => _logic = new RecipeIngredientLogic(_s.Object);

        private static RecipeIngredientBindingModel Valid(int id = 1) => new()
        {
            Id = id,
            RecipeId = 1,
            IngredientId = 1,
            Quantity = 100,
            Unit = "г"
        };

        [Fact]
        public void ReadList_Null_ReturnsFullList()
        {
            _s.Setup(x => x.GetFullList()).Returns(new List<RecipeIngredientViewModel> { new() { Id = 1, Quantity = 100, Unit = "г" } });

            Assert.NotNull(_logic.ReadList(null));

            _s.Verify(x => x.GetFullList(), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void ReadElement_ById_ReturnsElement()
        {
            var m = new RecipeIngredientSearchModel { Id = 1 };
            _s.Setup(x => x.GetElement(m)).Returns(new RecipeIngredientViewModel { Id = 1, Quantity = 100, Unit = "г" });

            Assert.NotNull(_logic.ReadElement(m));

            _s.Verify(x => x.GetElement(m), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Create_Valid_ReturnsTrue()
        {
            var bm = Valid();
            _s.Setup(x => x.Insert(bm)).Returns(new RecipeIngredientViewModel { Id = 1, Quantity = bm.Quantity, Unit = bm.Unit });

            Assert.True(_logic.Create(bm));

            _s.Verify(x => x.Insert(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Update_Existing_ReturnsTrue()
        {
            var bm = Valid(10);

            _s.Setup(x => x.GetElement(It.Is<RecipeIngredientSearchModel>(z => z.Id == bm.Id)))
              .Returns(new RecipeIngredientViewModel { Id = bm.Id, Quantity = bm.Quantity, Unit = bm.Unit });

            _s.Setup(x => x.Update(bm))
              .Returns(new RecipeIngredientViewModel { Id = bm.Id, Quantity = bm.Quantity, Unit = bm.Unit });

            Assert.True(_logic.Update(bm));

            _s.Verify(x => x.GetElement(It.Is<RecipeIngredientSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Update(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Delete_Existing_ReturnsTrue()
        {
            var bm = new RecipeIngredientBindingModel { Id = 5 };

            _s.Setup(x => x.GetElement(It.Is<RecipeIngredientSearchModel>(z => z.Id == bm.Id)))
              .Returns(new RecipeIngredientViewModel { Id = bm.Id, Quantity = 1, Unit = "г" });

            _s.Setup(x => x.Delete(bm))
              .Returns(new RecipeIngredientViewModel { Id = bm.Id, Quantity = 1, Unit = "г" });

            Assert.True(_logic.Delete(bm));

            _s.Verify(x => x.GetElement(It.Is<RecipeIngredientSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Delete(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Update_NotFound_ReturnsFalse()
        {
            var bm = Valid(999);

            _s.Setup(x => x.GetElement(It.Is<RecipeIngredientSearchModel>(z => z.Id == bm.Id)))
              .Returns((RecipeIngredientViewModel?)null);

            Assert.False(_logic.Update(bm));

            _s.Verify(x => x.GetElement(It.Is<RecipeIngredientSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Update(It.IsAny<RecipeIngredientBindingModel>()), Times.Never);
            _s.VerifyNoOtherCalls();
        }
    }
}
