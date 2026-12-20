# bars
#РИС и Web

## Студенка

Лия Газизьянова

## Группа

ТРИС-3-23

## Тема

Информационная система мониторинга сроков и этапов выполнения работ при реконструкции сетевых объектов.

## Стек

Vue 3 + ASP.NET Core + PostgreSQL
## Документация

- [Предложение темы](docs/project-proposal.md)
- [ЛР1: техническое задание](docs/lab-01-requirements.md)
- [ЛР2: архитектура](docs/architecture.md)
- [ЛР2: модель данных](docs/data-model.md)
- [ЛР2: API-контракт](docs/api-contract.md)
- [ЛР2: матрица требований](docs/requirements-matrix.md)
- [ЛР8: REST — создание, чтение, назначение и статус](docs/reports/lab-08.md)
- [Коллекция Postman для ЛР8](docs/api-collection/tickets.postman_collection.json)
- [ЛР9: PostgreSQL и SQL](docs/reports/lab-09.md)
- [ЛР10: EF Core — сервер пишет в базу](docs/reports/lab-10.md)
- [ЛР11: Вход и права](docs/reports/lab-11.md)
- [Матрица ролей](docs/role-matrix.md)

- ## Запуск клиента

```
cd frontend
npm install
npm run dev
```

Открыть адрес Vite, обычно http://localhost:5173
## Запуск backend

```
cd backend
dotnet restore
dotnet run
```

- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger
- Проверка живости: http://localhost:5000/health
- Информация о приложении: http://localhost:5000/info

Данные заявок пока хранятся в памяти и после перезапуска пропадают (это нормально для ЛР8).

Ресурс: `tickets`. Поля: `id`, `number` (`REC-0001`), `title`, `description`, `status`, `siteId`, `createdByUserId`, `assigneeUserId`, `createdAt`, `plannedDate`, `completedAt`.

Ограничения ЛР7:
- данные заявок пока хранятся в памяти и после перезапуска пропадут;
- `/health` проверяет только то, что процесс жив, а не создание заявки;
- настоящее создание заявки (POST /api/tickets) появится в ЛР8.

## База данных (ЛР9)

SQL-файлы лежат в `db/`:
- `db/schema.sql` — схема (таблицы, связи, CHECK, индексы);
- `db/seed.sql` — учебные данные (4 статуса);
- `db/queries.sql` — фильтр, сортировка, JOIN, GROUP BY.

Запуск через pgAdmin: создать БД `course_tickets`, выполнить файлы по очереди в Query Tool.

Пароли в Git не хранятся.
## EF Core (ЛР10)

Сервер использует EF Core + Npgsql. Строка подключения хранится в user-secrets (вне Git):
cd backend
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_tickets;Username=postgres;Password=..."

Миграции: `backend/Migrations/`. Применить: `dotnet ef database update`.

## Аутентификация (ЛР11)

JWT (Bearer-токен). Вход: `POST /api/auth/login` с `{"login":"dispatcher","password":"Passw0rd!"}`.
Учебные учётки: `dispatcher` / `executor`, пароль `Passw0rd!` (в БД хранится hash).
JWT-ключ задаётся в user-secrets (`Jwt:Key`), в Git не хранится.