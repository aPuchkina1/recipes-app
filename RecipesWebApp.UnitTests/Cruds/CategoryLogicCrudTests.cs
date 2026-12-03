using Moq;
using RecipesBusinessLogic.BusinessLogic;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;
using Xunit;

namespace RecipesWebApp.UnitTests.Cruds
{
    public class CategoryLogicCrudTests
    {
        private readonly Mock<ICategoryStorage> _s = new(MockBehavior.Strict);
        private readonly CategoryLogic _logic;

        public CategoryLogicCrudTests() => _logic = new CategoryLogic(_s.Object);

        private static CategoryBindingModel Valid(int id = 1) => new() { Id = id, Name = "Супы" };

        [Fact]
        public void ReadList_Null_ReturnsFullList()
        {
            _s.Setup(x => x.GetFullList()).Returns(new List<CategoryViewModel> { new() { Id = 1, Name = "Супы" } });

            Assert.NotNull(_logic.ReadList(null));

            _s.Verify(x => x.GetFullList(), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void ReadElement_ById_ReturnsElement()
        {
            var m = new CategorySearchModel { Id = 1 };
            _s.Setup(x => x.GetElement(m)).Returns(new CategoryViewModel { Id = 1, Name = "Супы" });

            Assert.NotNull(_logic.ReadElement(m));

            _s.Verify(x => x.GetElement(m), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Create_Valid_ReturnsTrue()
        {
            var bm = Valid();
            _s.Setup(x => x.Insert(bm)).Returns(new CategoryViewModel { Id = 1, Name = bm.Name });

            Assert.True(_logic.Create(bm));

            _s.Verify(x => x.Insert(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Update_Existing_ReturnsTrue()
        {
            var bm = Valid(10);

            _s.Setup(x => x.GetElement(It.Is<CategorySearchModel>(z => z.Id == bm.Id)))
              .Returns(new CategoryViewModel { Id = bm.Id, Name = bm.Name });

            _s.Setup(x => x.Update(bm))
              .Returns(new CategoryViewModel { Id = bm.Id, Name = bm.Name });

            Assert.True(_logic.Update(bm));

            _s.Verify(x => x.GetElement(It.Is<CategorySearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Update(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Delete_Existing_ReturnsTrue()
        {
            var bm = new CategoryBindingModel { Id = 5, Name = "x" };

            _s.Setup(x => x.GetElement(It.Is<CategorySearchModel>(z => z.Id == bm.Id)))
              .Returns(new CategoryViewModel { Id = bm.Id, Name = "x" });

            _s.Setup(x => x.Delete(bm))
              .Returns(new CategoryViewModel { Id = bm.Id, Name = "x" });

            Assert.True(_logic.Delete(bm));

            _s.Verify(x => x.GetElement(It.Is<CategorySearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Delete(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Update_NotFound_ReturnsFalse()
        {
            var bm = Valid(999);

            _s.Setup(x => x.GetElement(It.Is<CategorySearchModel>(z => z.Id == bm.Id)))
              .Returns((CategoryViewModel?)null);

            Assert.False(_logic.Update(bm));

            _s.Verify(x => x.GetElement(It.Is<CategorySearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Update(It.IsAny<CategoryBindingModel>()), Times.Never);
            _s.VerifyNoOtherCalls();
        }
    }
}
