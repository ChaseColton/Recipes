using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recipes.Data;
using Recipes.Models;

namespace Recipes.Controllers
{
    public class HomeController(RecipesDbContext db) : Controller
    {
        [HttpGet("/")]
        [HttpGet("home")]
        public async Task<IActionResult> Index(string? search)
        {
            var recipes = await db.Recipes
                .OrderBy(r => r.Title)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                recipes = recipes
                    .Where(r =>
                        r.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                        (!string.IsNullOrEmpty(r.Description) && r.Description.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrEmpty(r.OtherNotes) && r.OtherNotes.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                        r.Ingredients.Any(i => i.Contains(term, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            ViewBag.Search = search;
            return View(recipes);
        }

        [HttpGet("home/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var recipe = await db.Recipes.FindAsync(id);
            return recipe is null ? NotFound() : View(recipe);
        }

        [HttpGet("home/create")]
        public IActionResult Create()
        {
            if (!AdminController.IsAdmin(HttpContext.Session))
                return RedirectToAction("Index", "Admin");

            return View(new Recipe());
        }

        [HttpPost("home/create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Recipe recipe, string? ingredientsText, string? stepsText)
        {
            if (!AdminController.IsAdmin(HttpContext.Session))
                return RedirectToAction("Index", "Admin");

            recipe.Ingredients = SplitLines(ingredientsText);
            recipe.Steps = SplitLines(stepsText);

            if (!ModelState.IsValid)
            {
                ViewBag.IngredientsText = ingredientsText;
                ViewBag.StepsText = stepsText;
                return View(recipe);
            }

            db.Recipes.Add(recipe);
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = recipe.Id });
        }

        [HttpGet("home/edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            if (!AdminController.IsAdmin(HttpContext.Session))
                return RedirectToAction("Index", "Admin");

            var recipe = await db.Recipes.FindAsync(id);
            if (recipe is null) return NotFound();

            ViewBag.IngredientsText = string.Join(Environment.NewLine, recipe.Ingredients);
            ViewBag.StepsText = string.Join(Environment.NewLine, recipe.Steps);
            return View(recipe);
        }

        [HttpPost("home/edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Recipe recipe, string? ingredientsText, string? stepsText)
        {
            if (!AdminController.IsAdmin(HttpContext.Session))
                return RedirectToAction("Index", "Admin");

            if (id != recipe.Id) return BadRequest();

            recipe.Ingredients = SplitLines(ingredientsText);
            recipe.Steps = SplitLines(stepsText);

            if (!ModelState.IsValid)
            {
                ViewBag.IngredientsText = ingredientsText;
                ViewBag.StepsText = stepsText;
                return View(recipe);
            }

            db.Update(recipe);
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = recipe.Id });
        }

        [HttpPost("home/delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!AdminController.IsAdmin(HttpContext.Session))
                return RedirectToAction("Index", "Admin");

            var recipe = await db.Recipes.FindAsync(id);
            if (recipe is not null)
            {
                db.Recipes.Remove(recipe);
                await db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private static List<string> SplitLines(string? text) =>
            (text ?? string.Empty)
                .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
    }
}
