using Moq;
using RecipesBusinessLogic.BusinessLogic;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;
using Xunit;

namespace RecipesWebApp.UnitTests.Cruds
{
    public class CommentLogicCrudTests
    {
        private readonly Mock<ICommentStorage> _s = new(MockBehavior.Strict);
        private readonly CommentLogic _logic;

        public CommentLogicCrudTests() => _logic = new CommentLogic(_s.Object);

        private static CommentBindingModel Valid(int id = 1) => new()
        {
            Id = id,
            UserId = 1,
            RecipeId = 1,
            Text = "Ок"
        };

        [Fact]
        public void ReadList_Null_ReturnsFullList()
        {
            _s.Setup(x => x.GetFullList()).Returns(new List<CommentViewModel> { new() { Id = 1, Text = "Ок" } });

            Assert.NotNull(_logic.ReadList(null));

            _s.Verify(x => x.GetFullList(), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void ReadElement_ById_ReturnsElement()
        {
            var m = new CommentSearchModel { Id = 1 };
            _s.Setup(x => x.GetElement(m)).Returns(new CommentViewModel { Id = 1, Text = "Ок" });

            Assert.NotNull(_logic.ReadElement(m));

            _s.Verify(x => x.GetElement(m), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Create_Valid_ReturnsTrue()
        {
            var bm = Valid();
            _s.Setup(x => x.Insert(bm)).Returns(new CommentViewModel { Id = 1, Text = bm.Text });

            Assert.True(_logic.Create(bm));

            _s.Verify(x => x.Insert(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Update_Existing_ReturnsTrue()
        {
            var bm = Valid(10);

            _s.Setup(x => x.GetElement(It.Is<CommentSearchModel>(z => z.Id == bm.Id)))
              .Returns(new CommentViewModel { Id = bm.Id, Text = bm.Text });

            _s.Setup(x => x.Update(bm))
              .Returns(new CommentViewModel { Id = bm.Id, Text = bm.Text });

            Assert.True(_logic.Update(bm));

            _s.Verify(x => x.GetElement(It.Is<CommentSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Update(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Delete_Existing_ReturnsTrue()
        {
            var bm = new CommentBindingModel { Id = 5 };

            _s.Setup(x => x.GetElement(It.Is<CommentSearchModel>(z => z.Id == bm.Id)))
              .Returns(new CommentViewModel { Id = bm.Id, Text = "x" });

            _s.Setup(x => x.Delete(bm))
              .Returns(new CommentViewModel { Id = bm.Id, Text = "x" });

            Assert.True(_logic.Delete(bm));

            _s.Verify(x => x.GetElement(It.Is<CommentSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Delete(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Update_NotFound_ReturnsFalse()
        {
            var bm = Valid(999);

            _s.Setup(x => x.GetElement(It.Is<CommentSearchModel>(z => z.Id == bm.Id)))
              .Returns((CommentViewModel?)null);

            Assert.False(_logic.Update(bm));

            _s.Verify(x => x.GetElement(It.Is<CommentSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Update(It.IsAny<CommentBindingModel>()), Times.Never);
            _s.VerifyNoOtherCalls();
        }
    }
}
