using Moq;
using RecipesBusinessLogic.BusinessLogic;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;
using Xunit;

namespace RecipesWebApp.UnitTests.Cruds
{
    public class IngredientLogicCrudTests
    {
        private readonly Mock<IIngredientStorage> _s = new(MockBehavior.Strict);
        private readonly IngredientLogic _logic;

        public IngredientLogicCrudTests() => _logic = new IngredientLogic(_s.Object);

        private static IngredientBindingModel Valid(int id = 1) => new() { Id = id, Name = "Мука" };

        [Fact]
        public void ReadList_Null_ReturnsFullList()
        {
            _s.Setup(x => x.GetFullList()).Returns(new List<IngredientViewModel> { new() { Id = 1, Name = "Мука" } });

            Assert.NotNull(_logic.ReadList(null));

            _s.Verify(x => x.GetFullList(), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void ReadElement_ById_ReturnsElement()
        {
            var m = new IngredientSearchModel { Id = 1 };
            _s.Setup(x => x.GetElement(m)).Returns(new IngredientViewModel { Id = 1, Name = "Мука" });

            Assert.NotNull(_logic.ReadElement(m));

            _s.Verify(x => x.GetElement(m), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Create_Valid_ReturnsTrue()
        {
            var bm = Valid();
            _s.Setup(x => x.Insert(bm)).Returns(new IngredientViewModel { Id = 1, Name = bm.Name });

            Assert.True(_logic.Create(bm));

            _s.Verify(x => x.Insert(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Update_Existing_ReturnsTrue()
        {
            var bm = Valid(10);

            _s.Setup(x => x.GetElement(It.Is<IngredientSearchModel>(z => z.Id == bm.Id)))
              .Returns(new IngredientViewModel { Id = bm.Id, Name = bm.Name });

            _s.Setup(x => x.Update(bm))
              .Returns(new IngredientViewModel { Id = bm.Id, Name = bm.Name });

            Assert.True(_logic.Update(bm));

            _s.Verify(x => x.GetElement(It.Is<IngredientSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Update(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Delete_Existing_ReturnsTrue()
        {
            var bm = new IngredientBindingModel { Id = 5, Name = "x" };

            _s.Setup(x => x.GetElement(It.Is<IngredientSearchModel>(z => z.Id == bm.Id)))
              .Returns(new IngredientViewModel { Id = bm.Id, Name = "x" });

            _s.Setup(x => x.Delete(bm))
              .Returns(new IngredientViewModel { Id = bm.Id, Name = "x" });

            Assert.True(_logic.Delete(bm));

            _s.Verify(x => x.GetElement(It.Is<IngredientSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Delete(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Update_NotFound_ReturnsFalse()
        {
            var bm = Valid(999);

            _s.Setup(x => x.GetElement(It.Is<IngredientSearchModel>(z => z.Id == bm.Id)))
              .Returns((IngredientViewModel?)null);

            Assert.False(_logic.Update(bm));

            _s.Verify(x => x.GetElement(It.Is<IngredientSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Update(It.IsAny<IngredientBindingModel>()), Times.Never);
            _s.VerifyNoOtherCalls();
        }
    }
}
