# SQL Script — ItemProcessingApp (SQLite)

Below are the SQL commands used by the application. The app auto-creates these tables on startup, so **you do NOT need to run these manually**. This file is for reference only.

---

## Create Users Table

```sql
CREATE TABLE IF NOT EXISTS Users (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    Email     TEXT NOT NULL,
    Password  TEXT NOT NULL
);
```

---

## Create Items Table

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

---

## Seed Default Admin User

```sql
INSERT INTO Users (Email, Password) VALUES ('admin@example.com', 'admin123');
```

---

## Sample Data (Optional — for testing)

```sql
INSERT INTO Items (Name, Weight, Status) VALUES ('Wheat', 100, 'unprocessed');
INSERT INTO Items (Name, Weight, Status) VALUES ('Rice', 80, 'unprocessed');
INSERT INTO Items (Name, Weight, Status) VALUES ('Sugar', 50, 'unprocessed');
```

---

## Queries Used in Controllers

### Login Check (AccountController)
```sql
SELECT COUNT(*) FROM Users WHERE Email=@Email AND Password=@Password;
```

### Get All Items (ItemController)
```sql
SELECT * FROM Items;
```

### Add Item (ItemController)
```sql
INSERT INTO Items (Name, Weight, Status) VALUES (@Name, @Weight, 'unprocessed');
SELECT last_insert_rowid();
```

### Edit Item (ItemController)
```sql
UPDATE Items SET Name=@Name, Weight=@Weight WHERE Id=@Id;
```

### Delete Item (ItemController)
```sql
-- Step 1: Unlink children
UPDATE Items SET ParentId=NULL WHERE ParentId=@Id;
-- Step 2: Delete item
DELETE FROM Items WHERE Id=@Id;
```

### Search Items (ItemController)
```sql
SELECT * FROM Items WHERE Name LIKE @Query;
```

### Process Item (ProcessController)
```sql
-- Mark parent as processed
UPDATE Items SET Status='processed' WHERE Id=@Id;
-- Link each child to parent
UPDATE Items SET ParentId=@ParentId WHERE Id=@ChildId;
```
