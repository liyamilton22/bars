# Информационная система мониторинга сроков и этапов реконструкции сетевых объектов

Студентка: Газизьянова Лия, группа ТРИС-3-23.

## Стек
- Vue 3 + Vite (frontend, порт 5173)
- ASP.NET Core 8 Web API (backend, порт 5000)
- PostgreSQL 17 (порт 5432)
- EF Core + Npgsql, JWT-аутентификация

## Документация
- [ЛР1: техническое задание](docs/lab-01-requirements.md)
- [ЛР2: архитектура](docs/architecture.md)
- [ЛР2: модель данных](docs/data-model.md)
- [ЛР2: API-контракт](docs/api-contract.md)
- [ЛР8: REST](docs/reports/lab-08.md)
- [ЛР9: PostgreSQL и SQL](docs/reports/lab-09.md)
- [ЛР10: EF Core](docs/reports/lab-10.md)
- [ЛР11: Вход и права](docs/reports/lab-11.md)
- [ЛР11: матрица ролей](docs/role-matrix.md)
- [ЛР12: сквозная сборка](docs/reports/lab-12.md)
- [Приёмочная проверка](docs/acceptance-check.md)
- [Известные ограничения](docs/known-defects.md)
- [ЛР12: сквозная сборка](docs/reports/lab-12.md)
- [Приёмочная проверка](docs/acceptance-check.md)
- [ЛР13: предзащита](docs/reports/lab-13.md)
- [Предзащита — повтор критериев](docs/predefense-check.md)
- [Пояснительная записка](docs/kursovaya-zapiska.md)
- [Известные дефекты](docs/known-defects.md)

## Развёртывание

### 1. PostgreSQL
Создайте учебную БД `course_tickets` (pgAdmin или psql). Пароль пользователя `postgres` задайте локально.

### 2. Секреты (user-secrets)
cd backend
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_tickets;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet user-secrets set "Jwt:Key" "super-secret-key-for-lab11-bars-2026-very-long"
dotnet user-secrets set "Jwt:Issuer" "bars"
dotnet user-secrets set "Jwt:Audience" "bars-client"

### 3. Миграции и запуск backend
cd backend
dotnet ef database update
dotnet run
API: http://localhost:5000, Swagger: http://localhost:5000/swagger, /health, /info.

### 4. Запуск frontend
cd frontend
npm install
npm run dev
Открыть http://localhost:5173.

## Учебные учётки
| Логин | Пароль | Роль |
|---|---|---|
| dispatcher | Passw0rd! | Dispatcher |
| executor | Passw0rd! | Executor |

Пароли в БД — hash (ASP.NET Identity PasswordHasher).

## Проверочный сценарий
1. Войти как `dispatcher`.
2. Создать заявку через `/new`.
3. Назначить исполнителя `executor` (id = 5).
4. Выйти, войти как `executor`.
5. Поставить статус `InProgress` (через UI или Swagger).
6. Убедиться, что один id совпадает в UI, Network и SQL.
7. Перезапустить API — запись остаётся.

## Ограничения
- данные хранятся в PostgreSQL;
- операция DELETE отсутствует;
- JWT хранится в localStorage;
- подробнее — в [docs/known-defects.md](docs/known-defects.md).

### Секреты (user-secrets или пример конфига)

Строка подключения и JWT-ключ в Git не хранятся.

Вариант 1 — user-secrets:
cd backend
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_tickets;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet user-secrets set "Jwt:Key" "длинный-случайный-ключ-не-короче-32-символов"
dotnet user-secrets set "Jwt:Issuer" "bars"
dotnet user-secrets set "Jwt:Audience" "bars-client"

Вариант 2 — скопировать `backend/appsettings.Development.json.example` в `backend/appsettings.Development.json` и заменить плейсхолдеры `CHANGE_ME` на свои значения. Файл с реальными секретами в Git не коммитить.