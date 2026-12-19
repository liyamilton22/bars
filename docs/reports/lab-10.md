# Отчёт по ЛР10

Студентка: Газизьянова Лия, группа ТРИС-3-23

## Цель
Сервер через EF Core пишет в PostgreSQL. Создали запись → перезапустили API → запись на месте. Строка подключения не в Git.

## Что сделано
- установлены пакеты `Microsoft.EntityFrameworkCore.Design` и `Npgsql.EntityFrameworkCore.PostgreSQL` (версия 8.0.11);
- установлен `dotnet-ef` 8.0.11;
- строка подключения вынесена в user-secrets (`ConnectionStrings:Default`), в Git не хранится;
- добавлены сущности `Site`, `User`, обновлён `Ticket` (навигационные свойства);
- создан `Data/AppDbContext.cs` с явной настройкой таблиц, связей, CHECK и индексов;
- `Program.cs`: `AddDbContext<AppDbContext>` с Npgsql, `ITicketService` → `Scoped`;
- `TicketService` переведён с in-memory на EF Core;
- создана и применена миграция `InitialCreate`, папка `Migrations/` в Git.

## Соответствие C# ↔ PostgreSQL

| C# | PostgreSQL |
|---|---|
| `Id` | `id` |
| `SiteId` | `site_id` |
| `CreatedAt` | `created_at` |
| `AssigneeUserId` | `assignee_user_id` |

## Рестарт-тест

1. Запущен PostgreSQL и API на `http://localhost:5000`.
2. Через `POST /api/tickets` создана заявка: `id = 5`, `number = REC-0005`, `title = "Проверка рестарта EF Core"`, `status = New`.
3. API остановлен (`Ctrl+C`) и запущен снова (`dotnet run`).
4. `GET /api/tickets/5` после рестарта вернул ту же заявку с тем же `id`, `number`, `title`, `status`.
5. В pgAdmin: `SELECT id, number, title, status FROM tickets WHERE id = 5;` — строка на месте.

## Чеклист
- [x] POST возвращает 201, запись в БД
- [x] GET списка — 200, данные из БД
- [x] GET по id — 200 или 404
- [x] PATCH assignee записывает в БД
- [x] PATCH status записывает в БД или 409
- [x] DELETE отсутствует
- [x] Миграции в Git (`Migrations/`)
- [x] Строка подключения не в Git (user-secrets)
- [x] Рестарт-тест: тот же id найден после перезапуска