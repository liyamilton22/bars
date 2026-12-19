# Отчёт по ЛР8

Студентка: Газизьянова Лия, группа ТРИС-3-23

## Цель
REST главного объекта (заявка / Ticket): создать, прочитать, отдельно назначить исполнителя, отдельно сменить статус. Ответы 201 / 400 / 404 / 409. Ошибки на сервере логируются без stack trace клиенту.

## Что сделано
- модель `Ticket` и статусы `New`, `InProgress`, `Closed`, `Cancelled` (`Models/Ticket.cs`);
- DTO: `CreateTicketRequest`, `TicketResponse`, `AssignTicketRequest`, `ChangeStatusRequest`;
- `TicketService` — хранилище в памяти (список + счётчик), генерация `id`, `number` (`REC-0001`), `status: New`;
- `TicketsController` — маршруты:
  - `POST /api/tickets` → 201
  - `GET /api/tickets` → 200 (пустой список — `[]`)
  - `GET /api/tickets/{id}` → 200 / 404
  - `PATCH /api/tickets/{id}/assignee` → 200 / 404
  - `PATCH /api/tickets/{id}/status` → 200 / 404 / 409
- валидация: `title` 5–80, `description` 10–500, `siteId > 0` → 400;
- правило процесса: `InProgress` без исполнителя → 409;
- безопасный 500: клиенту ProblemDetails без stack trace, в лог — одна строка `CreateTicket failed; siteId=...; error=...`;
- коллекция Postman: `docs/api-collection/tickets.postman_collection.json`.

## Проверка

| Запрос | Ожидание | Факт |
|---|---|---|
| POST /api/tickets (валидный) | 201, id, number, New | 201 |
| POST /api/tickets (title = abc) | 400 | 400 |
| GET /api/tickets | 200, массив | 200 |
| GET /api/tickets/999999 | 404 | 404 |
| PATCH /api/tickets/1/status (без assignee) | 409 | 409 |
| PATCH /api/tickets/1/assignee | 200 | 200 |
| PATCH /api/tickets/1/status (после назначения) | 200 | 200 |

## Лог неожиданной ошибки

Временно в `Create` добавлено учебное исключение при `siteId == 2`. В консоли сервера появилась строка:
fail: backend.Controllers.TicketsController[0]
CreateTicket failed; siteId=2; error=InvalidOperationException

Клиент получил ProblemDetails без stack trace, абсолютных путей и тела запроса. Искусственный сбой удалён перед коммитом.

## Примечание про DI
Для хранения в памяти `ITicketService` зарегистрирован как `Singleton` — иначе список терялся бы между запросами. При переходе на EF (ЛР10) регистрация станет `Scoped`.

## Чеклист

- [x] POST создаёт запись и возвращает 201
- [x] Ответ содержит id, number, status: "New"
- [x] Короткий title возвращает 400
- [x] Несуществующий id возвращает 404
- [x] Нарушение правила процесса возвращает 409
- [x] Есть два разных PATCH
- [x] DELETE отсутствует
- [x] Все четыре статуса написаны одинаково
- [x] Коллекция лежит в /docs/api-collection/
- [x] В коллекции есть 201, 400, 404 и 409
- [x] README указывает http://localhost:5000
- [x] README говорит, что данные пока в памяти
- [x] В отчёте есть доказательство строки лога
- [x] Клиент не получает stack trace
- [x] Изменения добавлены в Git отдельным коммитом