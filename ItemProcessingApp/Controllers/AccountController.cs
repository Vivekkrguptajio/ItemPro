using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

public class AccountController : Controller
{
    private readonly IConfiguration _config;

    public AccountController(IConfiguration config)
    {
        _config = config;
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(LoginViewModel model)
    {
        string connStr = _config.GetConnectionString("DefaultConnection");

        using (SqliteConnection conn = new SqliteConnection(connStr))
        {
            conn.Open();

            string query = "SELECT COUNT(*) FROM Users WHERE Email=@Email AND Password=@Password";

            SqliteCommand cmd = new SqliteCommand(query, conn);
            cmd.Parameters.AddWithValue("@Email", model.Email);
            cmd.Parameters.AddWithValue("@Password", model.Password);

            long count = (long)cmd.ExecuteScalar();

            if (count > 0)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Error = "Invalid login";
                return View();
            }
        }
    }

    public IActionResult Logout()
    {
        return RedirectToAction("Login");
    }
}