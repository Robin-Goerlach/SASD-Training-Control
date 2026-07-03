# Database Migration Strategy

## Goal

The SQLite database must evolve safely without losing user data.

## Principles

1. Every schema change gets a migration number.
2. The database stores its current schema version.
3. Migrations run in order.
4. Migrations run inside transactions where possible.
5. A backup should be recommended before schema upgrades.
6. Destructive migrations require special review.

## Version table

The schema contains:

```sql
CREATE TABLE schema_version (
    id INTEGER PRIMARY KEY CHECK (id = 1),
    version INTEGER NOT NULL,
    applied_at_utc TEXT NOT NULL
);
```

## Migration file naming

```text
migrations/
  001_initial_schema.sql
  002_add_course_rating.sql
  003_add_export_profiles.sql
```

## Startup behavior

On startup:

1. Resolve AppData path.
2. Ensure directories exist.
3. Check whether database exists.
4. If not, create it with latest baseline schema.
5. If yes, read schema version.
6. Apply missing migrations.
7. Log only schema version metadata.

## Test requirements

- Can create a fresh database.
- Can apply migrations to an older temporary database.
- Migration failure leaves database unchanged where transactionally possible.
- Unknown future schema version stops startup with a clear message.
