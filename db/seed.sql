-- ЛР9: учебные данные
INSERT INTO users (login, full_name, password_hash, role) VALUES
    ('dispatcher1', 'Иванов Иван',   'hash_dispatcher1', 'Dispatcher'),
    ('executor1',   'Петров Пётр',   'hash_executor1',   'Executor'),
    ('executor2',   'Сидоров Сидор', 'hash_executor2',   'Executor');

INSERT INTO sites (name) VALUES
    ('ПС Северная'),
    ('ПС Южная');

INSERT INTO tickets (number, title, description, site_id, status, created_by_user_id, assignee_user_id, created_at, planned_date, completed_at) VALUES
    ('REC-0001', 'Замена кабельной линии, этап 1', 'Контроль сроков замены кабеля на участке 1', 1, 'New',        1, NULL, now() - interval '4 days', CURRENT_DATE + 7,  NULL),
    ('REC-0002', 'Монтаж опоры, этап 2',          'Проверка сроков установки опоры на участке 2', 2, 'InProgress', 1, 2,    now() - interval '3 days', CURRENT_DATE + 5,  NULL),
    ('REC-0003', 'Ревизия трансформатора',        'Контроль завершения ревизии трансформатора',   1, 'Closed',     1, 2,    now() - interval '10 days', CURRENT_DATE - 2, now() - interval '1 day'),
    ('REC-0004', 'Обследование пролёта',          'Отменено: объект перенесён на следующий квартал', 2, 'Cancelled', 1, NULL, now() - interval '2 days', NULL, NULL);