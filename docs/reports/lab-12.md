# Отчёт по ЛР12

Студентка: Газизьянова Лия, группа ТРИС-3-23

## Цель
Развёрнутый стенд Vue + API + Postgres: один номер на экране, в Network и в таблице. Три критерия из ТЗ — без недокументированных ручных правок в базе.

## Что сделано
- frontend работает с реальным API (`VITE_API_BASE_URL=http://localhost:5000`), mock отключён;
- CORS разрешён для `http://localhost:5173`;
- пройден сквозной сценарий: вход dispatcher → создание заявки → назначение executor → вход executor → статус InProgress;
- один id проверен в UI, Network и SQL;
- после рестарта API запись сохранена в PostgreSQL;
- README обновлён: команды развёртывания, порты, учётные записи, сценарий, ограничения;
- добавлены `docs/acceptance-check.md` и `docs/known-defects.md`.

## Порты

| Узел | Адрес |
|---|---|
| Vue | http://localhost:5173 |
| ASP.NET Core | http://localhost:5000 |
| PostgreSQL | localhost:5432 |

## Сквозной сценарий

| Шаг | Результат |
|---|---|
| Вход dispatcher | 200, токен |
| Создание заявки через UI | 201, id = ..., number = REC-... |
| Назначение executor (id=5) | 200 |
| Вход executor | 200, токен |
| Статус InProgress | 200 |
| id в UI / Network / SQL | совпадает |
| Рестарт API | запись на месте |

## Чеклист
- [x] Mock отключён, запросы идут на 5000
- [x] CORS для 5173
- [x] Один id в UI, Network, SQL
- [x] После рестарта запись сохраняется
- [x] README позволяет развернуть на чистом месте
- [x] acceptance-check.md и known-defects.md
- [x] Секреты не в Git