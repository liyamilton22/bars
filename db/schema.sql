-- ЛР9: схема БД (varchar(n), справочники roles/statuses, FK)
DROP TABLE IF EXISTS tickets CASCADE;
DROP TABLE IF EXISTS users CASCADE;
DROP TABLE IF EXISTS sites CASCADE;
DROP TABLE IF EXISTS statuses CASCADE;
DROP TABLE IF EXISTS roles CASCADE;

-- Справочник ролей
CREATE TABLE roles (
    id   SERIAL PRIMARY KEY,
    code VARCHAR(20) NOT NULL UNIQUE
);

-- Справочник статусов
CREATE TABLE statuses (
    id   SERIAL PRIMARY KEY,
    code VARCHAR(20) NOT NULL UNIQUE
);

-- Справочник сетевых объектов
CREATE TABLE sites (
    id   SERIAL PRIMARY KEY,
    name VARCHAR(120) NOT NULL UNIQUE
);

-- Пользователи
CREATE TABLE users (
    id            SERIAL PRIMARY KEY,
    login         VARCHAR(50)  NOT NULL UNIQUE,
    full_name     VARCHAR(150) NOT NULL,
    password_hash VARCHAR(256) NOT NULL,
    role_id       INTEGER      NOT NULL REFERENCES roles (id)
);

-- Главный объект: заявка
CREATE TABLE tickets (
    id                  SERIAL PRIMARY KEY,
    number              VARCHAR(20)  NOT NULL UNIQUE,
    title               VARCHAR(80)  NOT NULL CHECK (char_length(title) BETWEEN 5 AND 80),
    description         VARCHAR(500) NOT NULL CHECK (char_length(description) BETWEEN 10 AND 500),
    site_id             INTEGER      NOT NULL REFERENCES sites (id),
    status_id           INTEGER      NOT NULL REFERENCES statuses (id),
    created_at          TIMESTAMPTZ  NOT NULL DEFAULT now(),
    created_by_user_id  INTEGER      NOT NULL REFERENCES users (id),
    assignee_user_id    INTEGER      NULL REFERENCES users (id),
    planned_date        DATE         NULL,
    completed_at        TIMESTAMPTZ  NULL
);

CREATE INDEX tickets_status_idx ON tickets (status_id);
CREATE INDEX tickets_site_id_idx ON tickets (site_id);