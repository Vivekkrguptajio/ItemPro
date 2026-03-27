# Database Setup Guide — ItemProcessingApp

This document explains the database setup for the **ItemProcessingApp** project.

---

## Database Details

| Property            | Value                                  |
|---------------------|----------------------------------------|
| **Database Type**   | SQLite (file-based)                    |
| **Database File**   | `ItemProcessingDB.db` (auto-created)   |
| **Data Access**     | ADO.NET (`Microsoft.Data.Sqlite`)      |

> **No external database server (SQL Server, SSMS, etc.) is required.**
> The database file is automatically created when the application starts for the first time.

---

## Automatic Setup

When the app starts, `Program.cs` automatically:

1. Creates the `ItemProcessingDB.db` file (if it doesn't exist)
2. Creates the `Users` and `Items` tables (if they don't exist)
3. Seeds a default admin user (if the Users table is empty)

**Default Login Credentials:**

| Field      | Value               |
|------------|---------------------|
| Email      | `admin@example.com` |
| Password   | `admin123`          |

---

## Database Schema

### Users Table

```sql
CREATE TABLE IF NOT EXISTS Users (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    Email     TEXT NOT NULL,
    Password  TEXT NOT NULL
);
```

| Column     | Type            | Description              |
|------------|-----------------|--------------------------|
| `Id`       | INTEGER (PK)    | Unique user ID           |
| `Email`    | TEXT            | User email for login     |
| `Password` | TEXT            | User password            |

---

### Items Table

```sql
CREATE TABLE IF NOT EXISTS Items (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    Name      TEXT NOT NULL,
    Weight    REAL NOT NULL DEFAULT 0,
    Status    TEXT DEFAULT 'unprocessed',
    ParentId  INTEGER NULL,
    FOREIGN KEY (ParentId) REFERENCES Items(Id)
);
```

| Column     | Type            | Description                                         |
|------------|-----------------|-----------------------------------------------------|
| `Id`       | INTEGER (PK)    | Unique item ID                                      |
| `Name`     | TEXT            | Item name (e.g., Wheat, Maida, Suji)                |
| `Weight`   | REAL            | Item weight in kg                                   |
| `Status`   | TEXT            | `'unprocessed'` (default) or `'processed'`          |
| `ParentId` | INTEGER (NULL)  | Foreign key to self — links child to parent item    |

---

## Database Diagram (ER Diagram)

```
┌──────────────────────────┐
│         Users            │
├──────────────────────────┤
│ Id        INTEGER (PK)   │
│ Email     TEXT            │
│ Password  TEXT            │
└──────────────────────────┘

┌──────────────────────────────┐
│           Items              │
├──────────────────────────────┤
│ Id        INTEGER (PK)       │
│ Name      TEXT               │
│ Weight    REAL               │
│ Status    TEXT               │
│ ParentId  INTEGER (FK→Items) │──── Self-referencing FK
└──────────────────────────────┘
```

---

## How the Database is Used in Code

| Controller           | Table Used | Operations                              |
|----------------------|------------|-----------------------------------------|
| `AccountController`  | `Users`    | SELECT — Login authentication           |
| `ItemController`     | `Items`    | INSERT, UPDATE, DELETE, SELECT — CRUD   |
| `ProcessController`  | `Items`    | UPDATE — Mark processed, link children  |

---

## Troubleshooting

| Problem                              | Solution                                                     |
|--------------------------------------|--------------------------------------------------------------|
| Database file not created            | Make sure the app has write permission in its working dir     |
| Login not working                    | Delete `ItemProcessingDB.db` and restart — admin will be re-seeded |
| Table does not exist                 | Delete the DB file and restart the app                       |
| Foreign key error on delete          | The app handles this — it unlinks children before deleting   |
