using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recipes.Data;
using Recipes.Models;

namespace Recipes.Controllers
{
    [Route("recipes")]
    public class RecipesController(RecipesDbContext db) : Controller
    {
        [HttpGet("/")]
        [HttpGet("")]
        public async Task<IActionResult> Index() =>
            View(await db.Recipes.OrderBy(r => r.Title).ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var recipe = await db.Recipes.FindAsync(id);
            return recipe is null ? NotFound() : View(recipe);
        }

        [HttpGet("create")]
        public IActionResult Create()
        {
            if (!AdminController.IsAdmin(HttpContext.Session))
                return RedirectToAction("Index", "Admin");

            return View(new Recipe());
        }

        [HttpPost("create")]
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

        [HttpGet("edit/{id:int}")]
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

        [HttpPost("edit/{id:int}")]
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

        [HttpPost("delete/{id:int}")]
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
