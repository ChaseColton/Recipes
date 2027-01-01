using Microsoft.EntityFrameworkCore;
using Recipes.Data;
using Recipes.Models;

var builder = WebApplication.CreateBuilder(args);

var homePath = Environment.GetEnvironmentVariable("HOME");
var dataDir = !string.IsNullOrEmpty(homePath)
    ? Path.Combine(homePath, "data")
    : Path.Combine(builder.Environment.ContentRootPath, "App_Data");

Directory.CreateDirectory(dataDir);
var dbPath = Path.Combine(dataDir, "recipes.db");

builder.Services.AddDbContext<RecipesDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RecipesDbContext>();
    db.Database.EnsureCreated();

    // Add OtherNotes column if recipes.db already existed before the column was added
    var conn = db.Database.GetDbConnection();
    conn.Open();
    using (var cmd = conn.CreateCommand())
    {
        cmd.CommandText = "SELECT COUNT(*) FROM pragma_table_info('Recipes') WHERE name = 'OtherNotes';";
        var exists = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        if (!exists)
        {
            cmd.CommandText = "ALTER TABLE Recipes ADD COLUMN OtherNotes TEXT NULL;";
            cmd.ExecuteNonQuery();
        }
    }

    if (!db.Recipes.Any())
    {
        db.Recipes.AddRange(
            new Recipe { Title = "White Chili", Description = "Creamy slow-cooker white chicken chili.", ReferenceUrl = "https://thechunkychef.com", Ingredients = ["1 lb chicken breasts", "24 oz chicken broth"], Steps = ["Cook on low 8 hours.", "Add cream cheese and serve."] },
            new Recipe { Title = "Doro Wat", Description = "Spicy Ethiopian chicken stew.", ReferenceUrl = "https://daringgourmet.com", Ingredients = ["3 lbs chicken", "1/4 cup berbere"], Steps = ["Simmer onions and spices.", "Cook chicken and add boiled eggs."] },
            new Recipe { Title = "Pastel de Choclo", Description = "Chilean beef and corn casserole.", ReferenceUrl = "https://lafujimama.com", Ingredients = ["1 lb ground beef", "40 oz corn kernels"], Steps = ["Brown beef filling.", "Top with pureed corn and bake at 350°F."] }
        );
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
