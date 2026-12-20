# Предзащита — повтор трёх критериев (ЛР13)


## Критерий 1. Создать
- **Дано:** принимающий вошёл как `dispatcher` (`Ершов А.А.`).
- **Когда:** заполнил форму `/new` и нажал «Создать».
- **Тогда:** `POST /api/tickets` → 201, статус `New`.
- **Где в UI:** строка в списке с `ID` и `number`, исполнитель «не назначен».
- **Network:** `POST /api/tickets` → 201, Response с `id`.
- **SQL:** `SELECT id, number, title, status, assignee_user_id FROM tickets WHERE id = ___;` — строка есть, `status = New`, `assignee_user_id IS NULL`.
- **После рестарта:** `GET /api/tickets/{id}` → 200, та же запись.

## Критерий 2. Назначить
- **Дано:** запись `New`.
- **Когда:** через Swagger под токеном `dispatcher` выполнен `PATCH /api/tickets/{id}/assignee` с `{"assigneeUserId": 5}`.
- **Тогда:** 200, `assigneeUserId = 5`, `assigneeUserName = "Иванов Г.П."`.
- **Где в UI:** колонка «Исполнитель» показывает `Иванов Г.П.`.
- **SQL:** `SELECT assignee_user_id FROM tickets WHERE id = ___;` → 5.
- **После рестарта:** значение сохранилось.

## Критерий 3. В работу
- **Дано:** вошёл назначенный `executor` (`Иванов Г.П.`).
- **Когда:** через Swagger под токеном `executor` выполнен `PATCH /api/tickets/{id}/status` с `{"status":"InProgress"}`.
- **Тогда:** 200, `status = InProgress`.
- **Где в UI:** колонка «Статус» показывает «В работе».
- **SQL:** `SELECT status FROM tickets WHERE id = ___;` → `InProgress`.
- **После рестарта:** статус сохранился.

## Защита и сохранность
- `POST /api/tickets` без входа → **401**.
- `PATCH /api/tickets/{id}/status` под `executor` для чужой заявки → **403**.
- Рестарт API (`Ctrl+C` → `dotnet run`) — запись на месте, статус и исполнитель сохранены.

## Результат
Все три критерия пройдены на одном новом id. Совпадает UI (ID, исполнитель, статус), Network, SQL и состояние после рестарта. Назначение и смена статуса выполняются через Swagger (ограничение D-01).