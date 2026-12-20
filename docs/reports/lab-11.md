# Отчёт по ЛР11

Студентка: Газизьянова Лия, группа ТРИС-3-23

## Цель
Вход и права: гость не создаёт, чужой исполнитель не двигает чужое, пароль — hash, опасный HTML в описании показывается текстом, не выполняется.

## Что сделано
- аутентификация — JWT (Bearer-токен), выдаётся `POST /api/auth/login`;
- пароли хэшируются `PasswordHasher<User>` (ASP.NET Identity), в БД — длинный hash;
- `TicketsController` защищён `[Authorize]`:
  - `POST /api/tickets` — только `Dispatcher`;
  - `PATCH .../assignee` — только `Dispatcher`;
  - `PATCH .../status` — `Executor` только для своих заявок (`assigneeUserId == CurrentUserId`), иначе 403;
- `CreatedByUserId` берётся из токена, а не хардкодится;
- фронтенд: экран `/login`, токен в `localStorage`, заголовок `Authorization: Bearer`;
- описание заявки выводится через `{{ }}` (интерполяция Vue), без `v-html`.

## Проверки

| Проверка | Ожидание | Факт |
|---|---|---|
| POST без входа | 401 | 401 |
| POST от Executor | 403 | 403 |
| POST от Dispatcher | 201 | 201 |
| PATCH assignee от Dispatcher | 200 | 200 |
| PATCH status своей заявки от Executor | 200 | 200 |
| PATCH status чужой заявки от Executor | 403 | 403 |
| Пароль в БД | hash | hash (длина > 20, не Passw0rd!) |
| `<script>alert(1)</script>` в описании | текст, не alert | текст |

## Чеклист
- [x] POST без входа → 401
- [x] Пользователь без роли → 403
- [x] Исполнитель меняет чужую → 403
- [x] Правильный пользователь → успех
- [x] Пароль в таблице — hash
- [x] `<script>` в описании — текст, не alert
- [x] Матрица ролей в `/docs/role-matrix.md`
- [x] Секреты не в Git (JWT-ключ и строка подключения — user-secrets)