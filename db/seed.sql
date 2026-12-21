-- ЛР9: учебные данные

INSERT INTO roles (code) VALUES ('Dispatcher'), ('Executor');

INSERT INTO statuses (code) VALUES ('New'), ('InProgress'), ('Closed'), ('Cancelled');

INSERT INTO sites (name) VALUES ('ПС Северная'), ('ПС Южная');

-- Пароль для обеих учёток: Passw0rd! (в БД — hash ASP.NET Identity)
INSERT INTO users (login, full_name, password_hash, role_id) VALUES
    ('dispatcher', 'Ершов А.А.',  'AQAAAAIAAYagAAAAEJm+ASuIog3Vp46xrSYlPkwawEYFumsZUcZsPkapgEbxmhyLLgvjb6eYX5JsSYmzzg==', (SELECT id FROM roles WHERE code = 'Dispatcher')),
    ('executor',   'Иванов Г.П.', 'AQAAAAIAAYagAAAAEIEwYMx3rL7afm9d5+pUxUZmixWvXLL9iAk+Y4WsQtOT8pXiYu+RiMa7w2DzhoiynA==', (SELECT id FROM roles WHERE code = 'Executor'));

INSERT INTO tickets (number, title, description, site_id, status_id, created_by_user_id, assignee_user_id, created_at, planned_date, completed_at) VALUES
    ('REC-0001', 'Замена кабельной линии, этап 1', 'Контроль сроков замены кабеля на участке 1', 1, (SELECT id FROM statuses WHERE code = 'New'),        1, NULL, now() - interval '4 days',  CURRENT_DATE + 7,  NULL),
    ('REC-0002', 'Монтаж опоры, этап 2',          'Проверка сроков установки опоры на участке 2', 2, (SELECT id FROM statuses WHERE code = 'InProgress'), 1, 2,    now() - interval '3 days',  CURRENT_DATE + 5,  NULL),
    ('REC-0003', 'Ревизия трансформатора',        'Контроль завершения ревизии трансформатора',   1, (SELECT id FROM statuses WHERE code = 'Closed'),     1, 2,    now() - interval '10 days', CURRENT_DATE - 2,  now() - interval '1 day'),
    ('REC-0004', 'Обследование пролёта',          'Отменено: объект перенесён на следующий квартал', 2, (SELECT id FROM statuses WHERE code = 'Cancelled'), 1, NULL, now() - interval '2 days',  NULL, NULL);