-- File: docs/database/020_SQLite_Schema_Draft.sql
-- Purpose: Initial SQLite schema draft for SASD-Training-Control.
-- Date: 2026-07-03

PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS app_metadata (
    key TEXT PRIMARY KEY,
    value TEXT NOT NULL
);

INSERT OR IGNORE INTO app_metadata(key, value) VALUES ('schema_version', '1');

CREATE TABLE IF NOT EXISTS providers (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL UNIQUE,
    website_url TEXT NULL,
    notes TEXT NULL,
    created_at_utc TEXT NOT NULL,
    updated_at_utc TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS courses (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    title TEXT NOT NULL,
    provider_id INTEGER NULL REFERENCES providers(id) ON DELETE SET NULL,
    provider_name_snapshot TEXT NULL,
    main_url TEXT NULL,
    description TEXT NULL,
    category TEXT NULL,
    status INTEGER NOT NULL,
    priority INTEGER NOT NULL,
    progress_percent INTEGER NOT NULL,
    estimated_hours REAL NULL,
    logged_hours REAL NOT NULL DEFAULT 0,
    start_date TEXT NULL,
    completed_date TEXT NULL,
    internal_comment TEXT NULL,
    created_at_utc TEXT NOT NULL,
    updated_at_utc TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_courses_status ON courses(status);
CREATE INDEX IF NOT EXISTS ix_courses_priority ON courses(priority);
CREATE INDEX IF NOT EXISTS ix_courses_category ON courses(category);

CREATE TABLE IF NOT EXISTS skills (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL UNIQUE,
    category TEXT NULL,
    level INTEGER NOT NULL DEFAULT 0,
    notes TEXT NULL,
    created_at_utc TEXT NOT NULL,
    updated_at_utc TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS course_skills (
    course_id INTEGER NOT NULL REFERENCES courses(id) ON DELETE CASCADE,
    skill_id INTEGER NOT NULL REFERENCES skills(id) ON DELETE CASCADE,
    relevance INTEGER NOT NULL DEFAULT 1,
    PRIMARY KEY(course_id, skill_id)
);

CREATE TABLE IF NOT EXISTS learning_links (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    course_id INTEGER NULL REFERENCES courses(id) ON DELETE SET NULL,
    title TEXT NOT NULL,
    url TEXT NOT NULL,
    kind INTEGER NOT NULL,
    comment TEXT NULL,
    tags TEXT NULL,
    is_archived INTEGER NOT NULL DEFAULT 0,
    created_at_utc TEXT NOT NULL,
    updated_at_utc TEXT NOT NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_learning_links_url ON learning_links(url);

CREATE TABLE IF NOT EXISTS learning_notes (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    course_id INTEGER NULL REFERENCES courses(id) ON DELETE SET NULL,
    title TEXT NOT NULL,
    markdown TEXT NOT NULL,
    visibility INTEGER NOT NULL DEFAULT 0,
    tags TEXT NULL,
    created_at_utc TEXT NOT NULL,
    updated_at_utc TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS certificates (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    course_id INTEGER NULL REFERENCES courses(id) ON DELETE SET NULL,
    title TEXT NOT NULL,
    relative_file_path TEXT NOT NULL,
    issued_date TEXT NULL,
    notes TEXT NULL,
    created_at_utc TEXT NOT NULL,
    updated_at_utc TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS learning_tasks (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    course_id INTEGER NULL REFERENCES courses(id) ON DELETE SET NULL,
    title TEXT NOT NULL,
    notes TEXT NULL,
    due_date TEXT NULL,
    priority INTEGER NOT NULL DEFAULT 1,
    status INTEGER NOT NULL DEFAULT 0,
    created_at_utc TEXT NOT NULL,
    updated_at_utc TEXT NOT NULL
);
