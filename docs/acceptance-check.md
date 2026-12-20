# Приёмочная проверка (ЛР12)

Сценарий сквозной сборки: Vue (5173) + API (5000) + PostgreSQL (5432).

## Учётные записи

| Логин | Пароль | Роль |
|---|---|---|
| dispatcher | Passw0rd! | Dispatcher |
| executor | Passw0rd! | Executor |

## Сценарий

1. Принимающий входит как `dispatcher`.
2. Создаёт заявку через UI (`/new`).
3. Назначает исполнителя (`executor`, id = 5).
4. Исполнитель входит вторым пользователем (`executor`).
5. Ставит статус `InProgress`.
6. Один id виден в UI, Network и SQL.
7. После рестарта API запись остаётся.

## Доказательства

| Где | Что показано |
|---|---|
| UI | строка заявки с `number` |
| Network | `POST /api/tickets` → 201, Response с `id` |
| SQL | `SELECT id, number, title, status, assignee_user_id FROM tickets WHERE id = ...` |
| После рестарта | `GET /api/tickets/{id}` → 200, та же запись |

## Результат

Все шаги пройдены. Один id совпадает в UI, Network и SQL. После рестарта API запись сохранена в PostgreSQL.

## Проверка CORS
`Program.cs` разрешает origin `http://localhost:5173`. В Network запросы идут на `http://localhost:5000`, ответы читаются приложением.