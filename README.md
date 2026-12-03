# Книга рецептов

Веб-приложение с каталогом рецептов. Пользователь может просматривать и публиковать рецепты, добавлять их в избранное, оставлять оценки и комментарии. Для модерации предусмотрены отдельные страницы.

**Стек:** C#, ASP.NET Core MVC и Web API, .NET 7, Entity Framework Core, SQL Server.

## Запуск на Windows

Установите .NET SDK 7 и SQL Server. По умолчанию проект подключается к локальному `.\SQLEXPRESS` и базе `RecipesDatabase` через учётную запись Windows. Для другого экземпляра задайте строку подключения в переменной `RECIPES_DB_CONNECTION` в PowerShell, из которого запускаете миграции и API.

Из папки с `RecipesApp.sln`:

```powershell
dotnet dev-certs https --trust
dotnet tool install --global dotnet-ef --version 7.0.17
dotnet ef database update --project .\RecipesDatabaseImplement --startup-project .\RecipesRestApi
dotnet run --project .\RecipesRestApi --launch-profile https
```

Инструмент `dotnet-ef` устанавливается один раз. В другом терминале из той же папки запустите сайт:

```powershell
dotnet run --project .\RecipesApp --launch-profile https
```

- [Сайт рецептов](https://localhost:7202)
- [Swagger API](https://localhost:7057/swagger)


## Тесты

```powershell
dotnet test .\RecipesWebApp.UnitTests\RecipesWebApp.UnitTests.csproj
```

В тестовом проекте есть проверки CRUD-операций и интеграционные сценарии авторизации.


## Демонстрация

Зарегистрируйте локального пользователя, добавьте тестовый рецепт, откройте его страницу и попробуйте оставить оценку или добавить рецепт в избранное. Для работы со свежей базой наполните каталог тестовыми записями.

![Главная страница со списком рецептов](docs/image.png)\

*Главная страница со списком рецептов*

![Карточка рецепта](docs/image-1.png)

*Карточка рецепта с ингредиентами и шагами приготовления. Рецепт можно добавить в избранное.*

![Форма добавления нового рецепта](docs/image-4.png)

*Форма добавления нового рецепта*

![Фильтрация и сортировка рецептов](docs/image-3.png)

*Фильтрация и сортировка рецептов в административной панели*

![Страница профиля пользователя](docs/image-2.png)

*Страница профиля пользователя*