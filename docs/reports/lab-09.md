# Отчёт по ЛР9

Студентка: Газизьянова Лия, группа ТРИС-3-23

## Цель
Схема PostgreSQL под проект: таблицы со связями, четыре статуса, учебные данные и запросы с фильтром, сортировкой, JOIN и GROUP BY.

## Что сделано
- `db/schema.sql` — таблицы `sites`, `users`, `tickets`, PK, FK, CHECK на статусы и длины полей, индексы `tickets_status_idx` и `tickets_site_id_idx`;
- `db/seed.sql` — 3 пользователя, 2 сетевых объекта, 4 заявки (все четыре статуса: New, InProgress, Closed, Cancelled);
- `db/queries.sql` — фильтр + сортировка, JOIN, GROUP BY;
- проверка CHECK: вставка статуса `Done` отвергнута PostgreSQL.

## Схема

| Таблица | Назначение |
|---|---|
| `sites` | справочник сетевых объектов |
| `users` | пользователи (Dispatcher / Executor) |
| `tickets` | заявки на контроль этапа реконструкции |

Связи: `tickets.site_id → sites.id`, `tickets.created_by_user_id → users.id`, `tickets.assignee_user_id → users.id` (NULL допустим — новая заявка не назначена).

## Пересоздание схемы
В начале `schema.sql` — `DROP TABLE IF EXISTS ... CASCADE` для учебного пересоздания. В приложении операция DELETE по-прежнему отсутствует.

## Результаты запросов

### 1. Фильтр и сортировка (WHERE status = 'New' ORDER BY created_at DESC)
Возвращены только новые заявки, свежие сверху.

### 2. JOIN
Возвращены `number`, `title`, `site_name` (название справочника, не только `site_id`), `status`.

### 3. GROUP BY
Возвращены 4 группы: `New`, `InProgress`, `Closed`, `Cancelled` с количеством.

## Проверка CHECK
INSERT INTO tickets (number, title, description, site_id, status, created_by_user_id)
VALUES ('REC-9999', 'Проверка CHECK', 'Попытка вставить недопустимый статус', 1, 'Done', 1);

ERROR: новая строка в отношении "tickets" нарушает ограничение-проверку "tickets_status_check"
SQL state: 23514

Ошибочная вставка в `seed.sql` не оставлена.

## Чеклист
- [x] Справочник вынесен в отдельную таблицу, в `tickets` хранится `site_id`
- [x] Внешние ключи REFERENCES
- [x] CHECK на статусы (4 значения)
- [x] В seed присутствуют все четыре статуса
- [x] JOIN возвращает название справочника
- [x] GROUP BY с COUNT
- [x] Имена в snake_case
- [x] Описано безопасное пересоздание схемы
- [x] Паролей в Git нет
- [x] Три SQL-файла в `db/`