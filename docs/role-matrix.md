# Матрица ролей (ЛР11)

Проект: система мониторинга сроков и этапов реконструкции сетевых объектов.
Роли: `Dispatcher` (диспетчер), `Executor` (исполнитель), гость (не вошёл).

## Учебные учётки

| Логин | Роль | Пароль (учебный) |
|---|---|---|
| dispatcher | Dispatcher | Passw0rd! |
| executor | Executor | Passw0rd! |

Пароли в PostgreSQL хранятся в виде hash (ASP.NET Identity `PasswordHasher`), не открытым текстом.

## Матрица «роль × действие»

| Действие | Dispatcher | Executor | Гость |
|---|---|---|---|
| POST /api/tickets — создать | да → 201 | нет → 403 | нет → 401 |
| PATCH /api/tickets/{id}/assignee — назначить | да → 200 | нет → 403 | нет → 401 |
| PATCH /api/tickets/{id}/status — своя заявка | да | да, если assignee = он | нет → 401 |
| PATCH /api/tickets/{id}/status — чужая заявка | да | нет → 403 | нет → 401 |
| GET /api/tickets | да | да | нет → 401 |
| GET /api/tickets/{id} | да | да | нет → 401 |

## Проверки

| Проверка | Ожидание |
|---|---|
| POST без входа | 401 |
| POST от Executor | 403 |
| PATCH assignee от Executor | 403 |
| PATCH status чужой заявки от Executor | 403 |
| PATCH status своей заявки от Executor | 200 |
| POST от Dispatcher | 201 |
| Пароль в БД | hash, не Passw0rd! |
| `<script>alert(1)</script>` в описании | текст на экране, без alert |