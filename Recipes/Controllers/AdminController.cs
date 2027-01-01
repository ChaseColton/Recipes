using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Recipes.Data;

namespace Recipes.Controllers
{
    [Route("admin")]
    public class AdminController(RecipesDbContext db, IConfiguration config, IWebHostEnvironment env) : Controller
    {
        public const string SessionKey = "IsRecipeAdmin";

        public static bool IsAdmin(ISession session) =>
            session.GetString(SessionKey) == "true";

        [HttpGet("")]
        public IActionResult Index()
        {
            ViewBag.IsAdmin = IsAdmin(HttpContext.Session);
            return View();
        }

        [HttpPost("unlock")]
        [ValidateAntiForgeryToken]
        public IActionResult Unlock(string? pin, string? returnUrl)
        {
            var expectedPin = config["AdminPin"] ?? "1234";
            if (!string.IsNullOrEmpty(pin) && pin == expectedPin)
            {
                HttpContext.Session.SetString(SessionKey, "true");
                TempData["StatusMessage"] = "Admin mode unlocked.";
                return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : "/recipes");
            }

            TempData["ErrorMessage"] = "Invalid PIN.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("lock")]
        [ValidateAntiForgeryToken]
        public IActionResult Lock(string? returnUrl)
        {
            HttpContext.Session.Remove(SessionKey);
            TempData["StatusMessage"] = "Admin mode locked.";
            return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : "/recipes");
        }

        [HttpGet("backup")]
        public async Task<IActionResult> Backup()
        {
            if (!IsAdmin(HttpContext.Session)) return Unauthorized();

            // Flush WAL changes into the main recipes.db file before downloading
            await db.Database.ExecuteSqlRawAsync("PRAGMA wal_checkpoint(TRUNCATE);");
            SqliteConnection.ClearAllPools();

            var dbPath = GetDbPath();
            if (!System.IO.File.Exists(dbPath)) return NotFound("Database file not found.");

            var bytes = await System.IO.File.ReadAllBytesAsync(dbPath);
            var fileName = $"recipes-backup-{DateTime.Now:yyyyMMdd-HHmmss}.db";
            return File(bytes, "application/octet-stream", fileName);
        }

        [HttpPost("restore")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(IFormFile? backupFile)
        {
            if (!IsAdmin(HttpContext.Session)) return Unauthorized();

            if (backupFile is null || backupFile.Length < 16)
            {
                TempData["ErrorMessage"] = "Please select a valid .db backup file.";
                return RedirectToAction(nameof(Index));
            }

            // Verify SQLite magic header ("SQLite format 3\0")
            using var stream = backupFile.OpenReadStream();
            var header = new byte[16];
            await stream.ReadExactlyAsync(header);
            if (System.Text.Encoding.ASCII.GetString(header) != "SQLite format 3\0")
            {
                TempData["ErrorMessage"] = "Uploaded file is not a valid SQLite database.";
                return RedirectToAction(nameof(Index));
            }

            stream.Position = 0;

            await db.Database.CloseConnectionAsync();
            SqliteConnection.ClearAllPools();

            var dbPath = GetDbPath();
            foreach (var ext in new[] { "", "-wal", "-shm" })
            {
                var target = dbPath + ext;
                if (System.IO.File.Exists(target))
                    System.IO.File.Delete(target);
            }

            await using (var fs = new FileStream(dbPath, FileMode.Create, FileAccess.Write))
            {
                await stream.CopyToAsync(fs);
            }

            db.Database.EnsureCreated();
            TempData["StatusMessage"] = "Database restored successfully.";
            return RedirectToAction(nameof(Index));
        }

        private string GetDbPath()
        {
            var homePath = Environment.GetEnvironmentVariable("HOME");
            var dataDir = !string.IsNullOrEmpty(homePath)
                ? Path.Combine(homePath, "data")
                : Path.Combine(env.ContentRootPath, "App_Data");
            return Path.Combine(dataDir, "recipes.db");
        }
    }
}
