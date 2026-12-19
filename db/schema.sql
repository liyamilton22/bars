-- ЛР9: схема БД для системы мониторинга сроков реконструкции
DROP TABLE IF EXISTS tickets CASCADE;
DROP TABLE IF EXISTS users CASCADE;
DROP TABLE IF EXISTS sites CASCADE;

CREATE TABLE sites (
    id   SERIAL PRIMARY KEY,
    name TEXT NOT NULL UNIQUE
);

CREATE TABLE users (
    id            SERIAL PRIMARY KEY,
    login         TEXT NOT NULL UNIQUE,
    full_name     TEXT NOT NULL,
    password_hash TEXT NOT NULL,
    role          TEXT NOT NULL CHECK (role IN ('Dispatcher', 'Executor'))
);

CREATE TABLE tickets (
    id                  SERIAL PRIMARY KEY,
    number              TEXT NOT NULL UNIQUE,
    title               TEXT NOT NULL CHECK (char_length(title) BETWEEN 5 AND 80),
    description         TEXT NOT NULL CHECK (char_length(description) BETWEEN 10 AND 500),
    site_id             INTEGER NOT NULL REFERENCES sites (id),
    status              TEXT NOT NULL CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    created_at          TIMESTAMPTZ NOT NULL DEFAULT now(),
    created_by_user_id  INTEGER NOT NULL REFERENCES users (id),
    assignee_user_id    INTEGER NULL REFERENCES users (id),
    planned_date        DATE NULL,
    completed_at        TIMESTAMPTZ NULL
);

-- Ускоряет фильтр по статусу: WHERE status = 'New' ORDER BY created_at DESC
CREATE INDEX tickets_status_idx ON tickets (status);

-- Ускоряет JOIN и фильтр по объекту: JOIN sites ON sites.id = tickets.site_id
CREATE INDEX tickets_site_id_idx ON tickets (site_id);