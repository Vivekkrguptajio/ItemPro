# How To Install & Run — ItemProcessingApp

A step-by-step guide to set up and run the **ItemProcessingApp** on your machine.

---

## Prerequisites

| Requirement        | Details                                                              |
|--------------------|----------------------------------------------------------------------|
| **.NET 8 SDK**     | Download from: https://dotnet.microsoft.com/download/dotnet/8.0      |
| **Visual Studio**  | 2022 or later with **ASP.NET and web development** workload          |
| **Git** (optional) | To clone the repository                                              |

> **No SQL Server or any external database is required.**
> The app uses **SQLite** — the database file is created automatically on first run.

---

## Step 1: Clone the Repository

```bash
git clone https://github.com/Vivekkrguptajio/ItemPro.git
cd ItemPro
```

---

## Step 2: Open in Visual Studio

1. Open **Visual Studio 2022**
2. Click **Open a project or solution**
3. Navigate to the cloned folder and open `ItemProcessingApp.sln`
4. Wait for NuGet packages to restore automatically

---

## Step 3: Run the Application

### Option A — Using Visual Studio

1. Press **F5** or click the **▶ Run** button
2. The app will open in your default browser

### Option B — Using Terminal

```bash
cd ItemProcessingApp
dotnet run
```

Then open the URL shown in the terminal (e.g., `https://localhost:5001`).

---

## Step 4: Login

On first run, the database (`ItemProcessingDB.db`) is created automatically with a default admin account:

| Field      | Value               |
|------------|---------------------|
| **Email**  | `admin@example.com` |
| **Password** | `admin123`       |

---

## Project Structure

```
ItemProcessingApp-copy/
├── ItemProcessingApp.sln          ← Solution file (open this in VS)
├── DBRead.md                      ← Database documentation
├── HowToInstall.md                ← This file
└── ItemProcessingApp/
    ├── Program.cs                 ← App entry point + DB initialization
    ├── appsettings.json           ← Configuration (SQLite connection string)
    ├── ItemProcessingApp.csproj   ← Project file (NuGet packages)
    ├── Controllers/
    │   ├── AccountController.cs   ← Login/Logout
    │   ├── ItemController.cs      ← CRUD operations for Items
    │   └── ProcessController.cs   ← Process items + Tree view
    ├── Models/
    │   ├── Item.cs
    │   ├── LoginViewModel.cs
    │   ├── ProcessedItem.cs
    │   └── ErrorViewModel.cs
    ├── Views/
    │   ├── Account/               ← Login page
    │   ├── Home/                  ← Dashboard
    │   └── Shared/                ← Layout, partials
    └── wwwroot/                   ← Static files (CSS, JS, images)
```

---

## Troubleshooting

| Problem                          | Solution                                                         |
|----------------------------------|------------------------------------------------------------------|
| **Build errors**                 | Run `dotnet restore` in the `ItemProcessingApp` folder           |
| **DB file not created**          | Ensure the app has write permission in its working directory     |
| **Login not working**            | Delete `ItemProcessingDB.db` and restart — admin will be re-seeded |
| **Port already in use**          | Close other apps on that port, or change port in `launchSettings.json` |
| **NuGet packages not restored**  | Right-click solution in VS → **Restore NuGet Packages**         |

---

## Technology Stack

| Component      | Technology                   |
|----------------|------------------------------|
| **Framework**  | ASP.NET Core MVC (.NET 8)    |
| **Database**   | SQLite (`Microsoft.Data.Sqlite`) |
| **Frontend**   | HTML, CSS, JavaScript, jsTree |
| **Data Access** | ADO.NET (raw SQL queries)   |
