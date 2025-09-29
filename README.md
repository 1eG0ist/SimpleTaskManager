# Task Manager API (ASP.NET Core, Clean Architecture)

Минимальный каркас REST API для менеджера задач на ASP.NET Core (.NET 9) с разделением на слои:
- TaskManager.Api — Web API (Controllers, Swagger, Health Checks)
- TaskManager.Application — DTO, валидаторы, бизнес-сервисы
- TaskManager.Domain — сущности и enum'ы домена
- TaskManager.Infrastructure — EF Core + PostgreSQL (DbContext, конфигурации)

Включены Dockerfile (в корне проекта) и docker-compose (API + PostgreSQL 14).

## Быстрый старт (Docker)

Требования:
- Docker и Docker Compose установлены

Шаги:
1. Собрать и запустить контейнеры:
   ```bash
   docker compose up -d --build
   ```
2. Проверить здоровье сервисов:
   - БД: `docker logs taskmanager_db` (ожидайте сообщения о готовности)
   - API: `http://localhost:8080/health` (должен вернуть 200 OK)
3. Открыть Swagger UI:
   - http://localhost:8080/swagger

### Переменные окружения

По умолчанию `docker-compose.yml` прокидывает:
- `ConnectionStrings__Default=Host=db;Port=5432;Database=taskmanager;Username=postgres;Password=postgres`

Измените при необходимости.

## Локальный запуск без Docker

1. Установите .NET 9 SDK.
2. Запустите PostgreSQL локально или поднимите только БД в Docker:
   ```bash
   docker compose up -d db
   ```
3. Установите строку подключения для API:
   - Если БД запущена в Docker (через шаг 2), а API запускается локально на машине, используйте:
     ```
     Host=localhost;Port=5432;Database=taskmanager;Username=postgres;Password=postgres
     ```
   - Если и API, и БД работают в Docker (через `docker compose up` всего стека), используйте:
     ```
     Host=db;Port=5432;Database=taskmanager;Username=postgres;Password=postgres
     ```
4. Запуск API:
   ```bash
   dotnet restore
   dotnet build
   dotnet run --project TaskManager.Api
   ```
   По умолчанию приложение будет доступно по https://localhost:5001 и/или http://localhost:5000 (или по вашему профилю запуска).

Примечание: В демо-проекте при старте вызывается `EnsureCreated`, чтобы автоматически создать схему БД. Для реальных проектов используйте миграции EF Core.

## Структура API

Контроллеры:
- `UsersController`:
  - `GET /api/users` — список пользователей
  - `POST /api/users` — создание пользователя
- `TasksController`:
  - `GET /api/tasks?status=New|InProgress|Done` — список задач (с необязательным фильтром по статусу)
  - `POST /api/tasks` — создание задачи

Валидация:
- `FluentValidation` для входящих DTO.
- Ошибки валидации автоматически возвращаются с кодом 400.

## Модель данных

- `User` (Id, Email, Name, CreatedAt)
- `TaskItem` (Id, Title, Description, Status, DueDate, AssignedUserId?, CreatedAt, UpdatedAt?)
- `TaskStatusProgress` (New, InProgress, Done)

Связи:
- `TaskItem.AssignedUserId` (FK) с `OnDelete(SetNull)`

## Конфигурация

- Строка подключения читается из `ConnectionStrings:Default`.
- Swagger доступен по `/swagger`.
- Health check — `/health`.
- CORS по умолчанию открыт (для демо), в продакшне сузьте политику.

## Примеры запросов

Создание пользователя:
