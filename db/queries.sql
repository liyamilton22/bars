-- ЛР9: обязательные запросы

-- 1. Фильтр и сортировка
SELECT t.number, t.title, s.code AS status, t.created_at
FROM tickets AS t
JOIN statuses AS s ON s.id = t.status_id
WHERE s.code = 'New'
ORDER BY t.created_at DESC;

-- 2. JOIN
SELECT t.number, t.title, st.name AS site_name, s.code AS status
FROM tickets AS t
JOIN sites AS st ON st.id = t.site_id
JOIN statuses AS s ON s.id = t.status_id
ORDER BY t.created_at DESC;

-- 3. GROUP BY
SELECT s.code AS status, COUNT(*) AS count
FROM tickets AS t
JOIN statuses AS s ON s.id = t.status_id
GROUP BY s.code
ORDER BY s.code;