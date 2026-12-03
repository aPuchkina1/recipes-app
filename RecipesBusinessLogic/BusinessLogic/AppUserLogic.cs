using RecipesContracts.BindingModels;
using RecipesContracts.BusinessLogicContracts;
using RecipesContracts.SearchModels;
using RecipesContracts.StoragesContracts;
using RecipesContracts.ViewModels;

namespace RecipesBusinessLogic.BusinessLogic
{
    public class AppUserLogic : IAppUserLogic
    {
        private readonly IAppUserStorage _userStorage;

        public AppUserLogic(IAppUserStorage userStorage)
        {
            _userStorage = userStorage;
        }

        public List<AppUserViewModel>? ReadList(AppUserSearchModel? model)
        {
            if (model == null)
                return _userStorage.GetFullList();
            return _userStorage.GetFilteredList(model);
        }

        public AppUserViewModel? ReadElement(AppUserSearchModel model)
        {
            if (model == null)
                return null;
            return _userStorage.GetElement(model);
        }

        public bool Create(AppUserBindingModel model)
        {
            ValidateModel(model);
            var result = _userStorage.Insert(model);
            return result != null;
        }

        public bool Update(AppUserBindingModel model)
        {
            ValidateModel(model);
            var existing = _userStorage.GetElement(new AppUserSearchModel { Id = model.Id });
            if (existing == null)
                return false;
            var result = _userStorage.Update(model);
            return result != null;
        }

        public bool Delete(AppUserBindingModel model)
        {
            var existing = _userStorage.GetElement(new AppUserSearchModel { Id = model.Id });
            if (existing == null)
                return false;
            var result = _userStorage.Delete(model);
            return result != null;
        }

        private void ValidateModel(AppUserBindingModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (string.IsNullOrWhiteSpace(model.UserName))
                throw new ArgumentException("Имя пользователя обязательно");
            if (string.IsNullOrWhiteSpace(model.Email))
                throw new ArgumentException("Email обязателен");
            if (string.IsNullOrWhiteSpace(model.PasswordHash))
                throw new ArgumentException("Пароль обязателен");
        }
    }
}
