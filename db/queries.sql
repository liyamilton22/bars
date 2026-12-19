-- ЛР9: обязательные запросы

-- 1. Фильтр и сортировка
SELECT number, title, status, created_at
FROM tickets
WHERE status = 'New'
ORDER BY created_at DESC;

-- 2. JOIN
SELECT t.number, t.title, s.name AS site_name, t.status
FROM tickets AS t
JOIN sites AS s ON s.id = t.site_id
ORDER BY t.created_at DESC;

-- 3. GROUP BY
SELECT status, COUNT(*) AS count
FROM tickets
GROUP BY status
ORDER BY status;

-- 4. Проверка CHECK: статус Done должен быть отвергнут.
-- Раскомментируйте для демонстрации, затем уберите.
-- INSERT INTO tickets (number, title, description, site_id, status, created_by_user_id)
-- VALUES ('REC-9999', 'Проверка CHECK', 'Попытка вставить недопустимый статус', 1, 'Done', 1);