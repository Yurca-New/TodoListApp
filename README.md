# Приложение «Список дел»

В этом проекте необходимо спроектировать и разработать веб-приложение в соответствии с требованиями, указанными в описании задания. В зависимости от уровня подготовки можно выбрать один из двух архитектурных подходов.

## Варианты архитектуры

### Вариант 1: Монолитное MVC-приложение (рекомендуется обычным студентам)
* Приложение состоит из одного [приложения ASP.NET Core MVC](https://learn.microsoft.com/en-us/aspnet/core/mvc/overview), которое отвечает как за пользовательский интерфейс, так и за обработку данных.
* В качестве хранилища данных необходимо использовать реляционную СУБД, например SQL Server Express.
* Для доступа к данным приложения необходимо использовать [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/).
* Для управления пользователями, паролями и данными профилей необходимо использовать [ASP.NET Core Identity API](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity).
* Этот подход проще и позволяет сосредоточиться на изучении основ ASP.NET Core MVC.

### Вариант 2: Трёхуровневая архитектура с отдельным Web API (только для продвинутых студентов)
* Приложение содержит два отдельных веб-компонента: веб-приложение и приложение Web API.
* Веб-приложение представляет собой [ASP.NET Core MVC](https://learn.microsoft.com/en-us/aspnet/core/mvc/overview), обеспечивающее пользовательский интерфейс.
* Приложение Web API представляет собой [ASP.NET Core Web API на основе контроллеров](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/apis), выполняющее операции с данными.
* MVC-приложение взаимодействует с Web API посредством HTTP-запросов REST.
* В качестве хранилища данных необходимо использовать реляционную СУБД, например SQL Server Express.
* Для доступа к данным приложение Web API должно использовать [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/).
* Для управления пользователями, паролями и данными профилей необходимо использовать [ASP.NET Core Identity API](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity).
* Этот подход сложнее, но позволяет изучить архитектуру распределённых приложений и проектирование API.

## Бэклог

Функциональные требования к приложению описаны в документе [Функциональные требования](https://github.com/aharshkalep/aspnet-practical-exercise/blob/main/functional-requirements.md).

[Бэклог пользовательских историй](https://en.wikipedia.org/wiki/Product_backlog), которые необходимо реализовать, приведён в таблице ниже. Полный список историй с описаниями содержится в документе [Пользовательские истории](https://github.com/aharshkalep/aspnet-practical-exercise/blob/main/user-stories.md).

Рекомендации:
* Отмечайте завершённые истории в файле [README.md](README.md). После реализации истории отметьте её в столбце «Выполнено?» (используйте «+» или любой другой текст). Это поможет наставнику, проверяющему проект, понять, какая функциональность реализована, а какая нет.
* Сосредоточьтесь на качестве. Реализуйте как можно больше историй, но если не успеваете завершить все, доведите до совершенства уже реализованные.

| Эпик | Пользовательская история | Описание | Выполнено? |
|---|---|---|---|
| EP01 | US01 | Просмотр моих списков дел. | |
| EP01 | US02 | Добавление нового списка дел. | |
| EP01 | US03 | Удаление списка дел. | |
| EP01 | US04 | Редактирование списка дел. | |
| EP02 | US05 | Просмотр задач в списке дел. | |
| EP02 | US06 | Просмотр страницы сведений о задаче. | |
| EP02 | US07 | Добавление новой задачи. | |
| EP02 | US08 | Удаление задачи. | |
| EP02 | US09 | Редактирование задачи. | |
| EP02 | US10 | Выделение просроченных задач. | |
| EP03 | US11 | Просмотр списка назначенных мне задач. | |
| EP03 | US12 | Фильтрация назначенных мне задач. | |
| EP03 | US13 | Сортировка назначенных мне задач. | |
| EP03 | US14 | Изменение статуса задачи из списка назначенных задач. | |
| EP04 | US15 | Поиск задач с заданным текстом в названии. | |
| EP04 | US16 | Выделение просроченных задач на странице результатов поиска. | |
| EP05 | US17 | Просмотр списка тегов на странице сведений о задаче. | |
| EP05 | US18 | Просмотр всех тегов. | |
| EP05 | US19 | Просмотр списка задач с определённым тегом. | |
| EP05 | US20 | Добавление тега к задаче. | |
| EP05 | US21 | Удаление тега из задачи. | |
| EP06 | US22 | Просмотр комментариев на странице сведений о задаче. | |
| EP06 | US23 | Добавление нового комментария к задаче. | |
| EP06 | US24 | Удаление комментария к задаче. | |
| EP06 | US25 | Редактирование нового комментария. | |
| EP07 | US26 | Регистрация. | |
| EP07 | US27 | Вход. | |
| EP07 | US28 | Выход. | |
| EP07 | US29 | Восстановление пароля. | |
| EP08 | US30 | Меню приложения. | |

## Архитектура программного обеспечения

Архитектура приложения описана в документе [Архитектура программного обеспечения](https://github.com/aharshkalep/aspnet-practical-exercise/blob/main/software-architecture.md).

## Требования к решению

Требования к приложению описаны в документе [Требования к решению](https://github.com/aharshkalep/aspnet-practical-exercise/blob/main/solution-requirements.md).

## План реализации

[План реализации](https://github.com/aharshkalep/aspnet-practical-exercise/blob/main/delivery-plan.md) содержит список технических задач, распределённых по неделям, в которые эти задачи необходимо выполнить.

## Оценивание проекта

Проект оценивается как по техническим критериям, так и по объёму и качеству реализации пользовательских историй.

## Project implementation

### Architecture

The project uses the monolithic ASP.NET Core MVC architecture.

### Technology stack

- C#
- .NET 10
- ASP.NET Core MVC
- Entity Framework Core
- ASP.NET Core Identity
- PostgreSQL
- Npgsql
- Razor Views
- Bootstrap
- StyleCop Analyzers

### Prerequisites

- .NET 10 SDK
- PostgreSQL server
- Entity Framework Core CLI tools

### Database configuration

Navigate to the web application directory:

```bash
cd TodoListApp.WebApp
```

Install EF Core CLI tools if necessary:

```bash
dotnet tool install --global dotnet-ef --version "10.0.16"
```

Restore dependencies:

```bash
dotnet restore
```

Configure the database connection using User Secrets:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=todolist_db;Username=YOUR_USER;Password=YOUR_PASSWORD"
```

Replace the connection values with your PostgreSQL configuration.

Apply database migrations:

```bash
dotnet ef database update -- --environment Development
```

### Database seeding

Configure a strong development test password:

```bash
dotnet user-secrets set "SeedData:Password" "YOUR_TEST_PASSWORD"
```

Run the application with database seeding enabled:

```bash
dotnet run -- --SeedData:Enabled=true
```

Database seeding is available only in the Development environment.

Development accounts:

| Username | Email |
|---|---|
| seed.alice | alice@example.test |
| seed.bob | bob@example.test |
| seed.charlie | charlie@example.test |

All development users initially use the configured seed password.

### Running the application

```bash
dotnet run
```

Open the URL displayed in the terminal.

### Project progress

- [x] Phase 0 — Project Setup and Entity Framework
- [ ] Phase 1 — To-Do Lists
- [ ] Phase 2 — Tasks and Assigned Tasks
- [ ] Phase 3 — Search and Tagging Tasks
- [ ] Phase 4 — Comments, Users, Menu and UI
