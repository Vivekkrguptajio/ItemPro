using Microsoft.Data.Sqlite;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// --- SQLite DB Initialization ---
{
    string connStr = app.Configuration.GetConnectionString("DefaultConnection");
    using var conn = new SqliteConnection(connStr);
    conn.Open();

    // Create Users table
    using (var cmd = conn.CreateCommand())
    {
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Users (
                Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                Email     TEXT NOT NULL,
                Password  TEXT NOT NULL
            );";
        cmd.ExecuteNonQuery();
    }

    // Create Items table
    using (var cmd = conn.CreateCommand())
    {
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Items (
                Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                Name      TEXT NOT NULL,
                Weight    REAL NOT NULL DEFAULT 0,
                Status    TEXT DEFAULT 'unprocessed',
                ParentId  INTEGER NULL,
                FOREIGN KEY (ParentId) REFERENCES Items(Id)
            );";
        cmd.ExecuteNonQuery();
    }

    // Seed default admin user if table is empty
    using (var cmd = conn.CreateCommand())
    {
        cmd.CommandText = "SELECT COUNT(*) FROM Users";
        long count = (long)cmd.ExecuteScalar();
        if (count == 0)
        {
            cmd.CommandText = "INSERT INTO Users (Email, Password) VALUES ('admin@example.com', 'admin123')";
            cmd.ExecuteNonQuery();
        }
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
