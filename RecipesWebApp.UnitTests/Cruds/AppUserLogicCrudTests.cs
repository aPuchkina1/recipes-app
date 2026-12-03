using Moq;
using RecipesBusinessLogic.BusinessLogic;
using RecipesContracts.BindingModels;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;
using Xunit;

namespace RecipesWebApp.UnitTests.Cruds
{
    public class AppUserLogicCrudTests
    {
        private readonly Mock<IAppUserStorage> _s = new(MockBehavior.Strict);
        private readonly AppUserLogic _logic;

        public AppUserLogicCrudTests() => _logic = new AppUserLogic(_s.Object);

        private static AppUserBindingModel Valid(int id = 1) => new()
        {
            Id = id,
            UserName = "user",
            Email = "u@u.ru",
            PasswordHash = "hash"
        };

        [Fact]
        public void ReadList_Null_ReturnsFullList()
        {
            _s.Setup(x => x.GetFullList()).Returns(new List<AppUserViewModel> { new() { Id = 1, UserName = "user" } });
            Assert.NotNull(_logic.ReadList(null));
            _s.Verify(x => x.GetFullList(), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void ReadElement_ById_ReturnsElement()
        {
            var m = new AppUserSearchModel { Id = 1 };
            _s.Setup(x => x.GetElement(m)).Returns(new AppUserViewModel { Id = 1, UserName = "user" });
            Assert.NotNull(_logic.ReadElement(m));
            _s.Verify(x => x.GetElement(m), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Create_Valid_ReturnsTrue()
        {
            var bm = Valid();
            _s.Setup(x => x.Insert(bm)).Returns(new AppUserViewModel { Id = 1, UserName = bm.UserName });
            Assert.True(_logic.Create(bm));
            _s.Verify(x => x.Insert(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Update_Existing_ReturnsTrue()
        {
            var bm = Valid(10);

            _s.Setup(x => x.GetElement(It.Is<AppUserSearchModel>(z => z.Id == bm.Id)))
              .Returns(new AppUserViewModel { Id = bm.Id, UserName = bm.UserName });

            _s.Setup(x => x.Update(bm))
              .Returns(new AppUserViewModel { Id = bm.Id, UserName = bm.UserName });

            Assert.True(_logic.Update(bm));

            _s.Verify(x => x.GetElement(It.Is<AppUserSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Update(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Delete_Existing_ReturnsTrue()
        {
            var bm = new AppUserBindingModel { Id = 5 };

            _s.Setup(x => x.GetElement(It.Is<AppUserSearchModel>(z => z.Id == bm.Id)))
              .Returns(new AppUserViewModel { Id = bm.Id, UserName = "x" });

            _s.Setup(x => x.Delete(bm))
              .Returns(new AppUserViewModel { Id = bm.Id, UserName = "x" });

            Assert.True(_logic.Delete(bm));

            _s.Verify(x => x.GetElement(It.Is<AppUserSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Delete(bm), Times.Once);
            _s.VerifyNoOtherCalls();
        }

        [Fact]
        public void Update_NotFound_ReturnsFalse()
        {
            var bm = Valid(999);

            _s.Setup(x => x.GetElement(It.Is<AppUserSearchModel>(z => z.Id == bm.Id)))
              .Returns((AppUserViewModel?)null);

            Assert.False(_logic.Update(bm));

            _s.Verify(x => x.GetElement(It.Is<AppUserSearchModel>(m => m.Id == bm.Id)), Times.Once);
            _s.Verify(x => x.Update(It.IsAny<AppUserBindingModel>()), Times.Never);
            _s.VerifyNoOtherCalls();
        }

    }
}
