using Moq;
using RecipesBusinessLogic.BusinessLogic;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;
using Xunit;

namespace RecipesWebApp.UnitTests.Cruds
{
    public class RatingLogicCrudTests
    {
        private readonly Mock<IRatingStorage> _s = new(MockBehavior.Strict);
        private readonly RatingLogic _logic;

        public RatingLogicCrudTests() => _logic = new RatingLogic(_s.Object);

        private static RatingBindingModel Valid(int id = 1) => new()
        {
            Id = id,
            UserId = 1,
            RecipeId = 1,
            Score = 5
        };

        [Fact]
        public void ReadList_Null_ReturnsFullList()
        {
            _s.Setup(x => x.GetFullList()).Returns(new List<RatingViewModel> { new() { Id = 1, Score = 5 } });

            Assert.NotNull(_logic.ReadList(null));

            _s.Verify(x => x.GetFullList(), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void ReadElement_ById_ReturnsElement()
        {
            var m = new RatingSearchModel { Id = 1 };
            _s.Setup(x => x.GetElement(m)).Returns(new RatingViewModel { Id = 1, Score = 5 });

            Assert.NotNull(_logic.ReadElement(m));

            _s.Verify(x => x.GetElement(m), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Create_Valid_ReturnsTrue()
        {
            var bm = Valid();
            _s.Setup(x => x.Insert(bm)).Returns(new RatingViewModel { Id = 1, Score = bm.Score });

            Assert.True(_logic.Create(bm));

            _s.Verify(x => x.Insert(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Update_Existing_ReturnsTrue()
        {
            var bm = Valid(10);

            _s.Setup(x => x.GetElement(It.Is<RatingSearchModel>(z => z.Id == bm.Id)))
              .Returns(new RatingViewModel { Id = bm.Id, Score = bm.Score });

            _s.Setup(x => x.Update(bm))
              .Returns(new RatingViewModel { Id = bm.Id, Score = bm.Score });

            Assert.True(_logic.Update(bm));

            _s.Verify(x => x.GetElement(It.Is<RatingSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Update(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Delete_Existing_ReturnsTrue()
        {
            var bm = new RatingBindingModel { Id = 5 };

            _s.Setup(x => x.GetElement(It.Is<RatingSearchModel>(z => z.Id == bm.Id)))
              .Returns(new RatingViewModel { Id = bm.Id, Score = 5 });

            _s.Setup(x => x.Delete(bm))
              .Returns(new RatingViewModel { Id = bm.Id, Score = 5 });

            Assert.True(_logic.Delete(bm));

            _s.Verify(x => x.GetElement(It.Is<RatingSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Delete(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Update_NotFound_ReturnsFalse()
        {
            var bm = Valid(999);

            _s.Setup(x => x.GetElement(It.Is<RatingSearchModel>(z => z.Id == bm.Id)))
              .Returns((RatingViewModel?)null);

            Assert.False(_logic.Update(bm));

            _s.Verify(x => x.GetElement(It.Is<RatingSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Update(It.IsAny<RatingBindingModel>()), Times.Never);
            _s.VerifyNoOtherCalls();
        }
    }
}
