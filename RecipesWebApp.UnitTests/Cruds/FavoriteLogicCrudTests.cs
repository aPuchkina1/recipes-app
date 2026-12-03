using Moq;
using RecipesBusinessLogic.BusinessLogic;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;
using Xunit;

namespace RecipesWebApp.UnitTests.Cruds
{
    public class FavoriteLogicCrudTests
    {
        private readonly Mock<IFavoriteStorage> _s = new(MockBehavior.Strict);
        private readonly FavoriteLogic _logic;

        public FavoriteLogicCrudTests() => _logic = new FavoriteLogic(_s.Object);

        private static FavoriteBindingModel Valid(int id = 1) => new() { Id = id, UserId = 1, RecipeId = 1 };

        [Fact]
        public void ReadList_Null_ReturnsFullList()
        {
            _s.Setup(x => x.GetFullList()).Returns(new List<FavoriteViewModel> { new() { Id = 1, UserId = 1, RecipeId = 1 } });

            Assert.NotNull(_logic.ReadList(null));

            _s.Verify(x => x.GetFullList(), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void ReadElement_ById_ReturnsElement()
        {
            var m = new FavoriteSearchModel { Id = 1 };
            _s.Setup(x => x.GetElement(m)).Returns(new FavoriteViewModel { Id = 1, UserId = 1, RecipeId = 1 });

            Assert.NotNull(_logic.ReadElement(m));

            _s.Verify(x => x.GetElement(m), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Create_New_ReturnsTrue()
        {
            var bm = Valid();

            _s.Setup(x => x.GetElement(It.Is<FavoriteSearchModel>(m => m.UserId == bm.UserId && m.RecipeId == bm.RecipeId)))
              .Returns((FavoriteViewModel?)null);

            _s.Setup(x => x.Insert(bm))
              .Returns(new FavoriteViewModel { Id = 1, UserId = bm.UserId, RecipeId = bm.RecipeId });

            Assert.True(_logic.Create(bm));

            _s.Verify(x => x.GetElement(It.Is<FavoriteSearchModel>(m => m.UserId == bm.UserId && m.RecipeId == bm.RecipeId)), Times.Once);
            _s.Verify(x => x.Insert(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Update_Existing_ReturnsTrue()
        {
            var bm = Valid(10);

            _s.Setup(x => x.GetElement(It.Is<FavoriteSearchModel>(z => z.Id == bm.Id)))
              .Returns(new FavoriteViewModel { Id = bm.Id, UserId = bm.UserId, RecipeId = bm.RecipeId });

            _s.Setup(x => x.Update(bm))
              .Returns(new FavoriteViewModel { Id = bm.Id, UserId = bm.UserId, RecipeId = bm.RecipeId });

            Assert.True(_logic.Update(bm));

            _s.Verify(x => x.GetElement(It.Is<FavoriteSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Update(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Delete_Existing_ReturnsTrue()
        {
            var bm = new FavoriteBindingModel { Id = 5 };

            _s.Setup(x => x.GetElement(It.Is<FavoriteSearchModel>(z => z.Id == bm.Id)))
              .Returns(new FavoriteViewModel { Id = bm.Id, UserId = 1, RecipeId = 1 });

            _s.Setup(x => x.Delete(bm))
              .Returns(new FavoriteViewModel { Id = bm.Id, UserId = 1, RecipeId = 1 });

            Assert.True(_logic.Delete(bm));

            _s.Verify(x => x.GetElement(It.Is<FavoriteSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Delete(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Update_NotFound_ReturnsFalse()
        {
            var bm = Valid(999);

            _s.Setup(x => x.GetElement(It.Is<FavoriteSearchModel>(z => z.Id == bm.Id)))
              .Returns((FavoriteViewModel?)null);

            Assert.False(_logic.Update(bm));

            _s.Verify(x => x.GetElement(It.Is<FavoriteSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Update(It.IsAny<FavoriteBindingModel>()), Times.Never);
            _s.VerifyNoOtherCalls();
        }
    }
}
