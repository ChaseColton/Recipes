using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recipes.Data;
using Recipes.Models;

namespace Recipes.Controllers
{
    [Route("recipes")]
    public class RecipesController(RecipesDbContext db) : Controller
    {
        [HttpGet("")]
        public async Task<IActionResult> Index() =>
            View(await db.Recipes.OrderBy(r => r.Title).ToListAsync());

        [HttpGet("create", Order = 1)]
        public IActionResult Create() => View(new Recipe());

        [HttpPost("create", Order = 1)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Recipe recipe, string? ingredientsText, string? stepsText)
        {
            recipe.Ingredients = SplitLines(ingredientsText);
            recipe.Steps = SplitLines(stepsText);
            recipe.Slug = await GenerateUniqueSlugAsync(recipe.Title);

            if (!ModelState.IsValid)
            {
                ViewBag.IngredientsText = ingredientsText;
                ViewBag.StepsText = stepsText;
                return View(recipe);
            }

            db.Recipes.Add(recipe);
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { slug = recipe.Slug });
        }

        [HttpGet("edit/{id:int}", Order = 1)]
        public async Task<IActionResult> Edit(int id)
        {
            var recipe = await db.Recipes.FindAsync(id);
            if (recipe is null) return NotFound();

            ViewBag.IngredientsText = string.Join(Environment.NewLine, recipe.Ingredients);
            ViewBag.StepsText = string.Join(Environment.NewLine, recipe.Steps);
            return View(recipe);
        }

        [HttpPost("edit/{id:int}", Order = 1)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Recipe recipe, string? ingredientsText, string? stepsText)
        {
            if (id != recipe.Id) return BadRequest();

            recipe.Ingredients = SplitLines(ingredientsText);
            recipe.Steps = SplitLines(stepsText);
            recipe.Slug = await GenerateUniqueSlugAsync(recipe.Title, recipe.Id);

            if (!ModelState.IsValid)
            {
                ViewBag.IngredientsText = ingredientsText;
                ViewBag.StepsText = stepsText;
                return View(recipe);
            }

            db.Update(recipe);
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { slug = recipe.Slug });
        }

        [HttpGet("{slug}", Order = 2)]
        public async Task<IActionResult> Details(string slug)
        {
            var recipe = await db.Recipes.FirstOrDefaultAsync(r => r.Slug == slug);
            return recipe is null ? NotFound() : View(recipe);
        }

        private async Task<string> GenerateUniqueSlugAsync(string title, int? excludeId = null)
        {
            var cleaned = new string((title ?? "recipe").ToLowerInvariant()
                .Select(c => char.IsLetterOrDigit(c) ? c : '-')
                .ToArray());

            var baseSlug = string.Join("-", cleaned.Split('-', StringSplitOptions.RemoveEmptyEntries));
            if (string.IsNullOrEmpty(baseSlug)) baseSlug = "recipe";

            var slug = baseSlug;
            var counter = 2;

            while (await db.Recipes.AnyAsync(r => r.Slug == slug && r.Id != excludeId))
            {
                slug = $"{baseSlug}-{counter++}";
            }

            return slug;
        }

        private static List<string> SplitLines(string? text) =>
            (text ?? string.Empty)
                .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
    }
}
