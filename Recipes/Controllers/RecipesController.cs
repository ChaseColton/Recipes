using Microsoft.AspNetCore.Mvc;
using Recipes.Models;

namespace Recipes.Controllers
{
    [Route("recipes")]
    public class RecipesController : Controller
    {
        private static readonly List<Recipe> _recipes =
        [
            new Recipe
            {
                Slug = "white-chili",
                Title = "White Chili",
                Description = "Creamy slow-cooker white chicken chili with optional vegetarian and roasted pepper variations.",
                ReferenceUrl = "https://thechunkychef.com",
                Ingredients =
                [
                    "1 lb trimmed boneless chicken breasts",
                    "1 diced yellow onion",
                    "2 minced garlic cloves",
                    "24 oz chicken broth",
                    "2 cans (15 oz) drained Great Northern beans",
                    "2 cans (4 oz) diced green chiles",
                    "1 can (15 oz) drained whole kernel corn",
                    "1/2 tsp salt",
                    "1/2 tsp black pepper",
                    "1 tsp cumin",
                    "3/4 tsp oregano",
                    "1/2 tsp chili powder",
                    "1/4 tsp cayenne pepper",
                    "4 oz softened cream cheese",
                    "1/4 cup half and half"
                ],
                Steps =
                [
                    "Layer chicken, spices, onion, garlic, beans, chiles, corn, and broth in a slow cooker.",
                    "Cook on LOW for 8 hours or HIGH for 3–4 hours.",
                    "Shred the chicken in a bowl and return it to the pot.",
                    "Mix in cream cheese and half-and-half, cook on HIGH 15 minutes until creamy, and serve with toppings."
                ]
            },
            new Recipe
            {
                Slug = "doro-wat",
                Title = "Doro Wat",
                Description = "Spicy Ethiopian chicken stew simmered with caramelized onions, berbere, and hard-boiled eggs.",
                ReferenceUrl = "https://daringgourmet.com",
                Ingredients =
                [
                    "2.5 to 3 lbs cut chicken thighs or breasts",
                    "2 tbsp fresh lemon juice",
                    "2 tbsp niter kibbeh or butter",
                    "3 tbsp butter",
                    "2 tbsp extra virgin olive oil",
                    "3 cups pureed yellow onions",
                    "1 tbsp minced garlic",
                    "1 tbsp minced ginger",
                    "1/4 cup Ethiopian berbere",
                    "1 1/2 tsp salt",
                    "1/2 cup Tej honey wine (or white wine with 1 tsp honey)",
                    "1 cup chicken stock",
                    "4 peeled, pierced hard-boiled eggs (or 12 quail eggs)"
                ],
                Steps =
                [
                    "Toss cut chicken with lemon juice and let marinate at room temperature for 30 minutes.",
                    "Cook pureed onions in niter kibbeh and olive oil over low heat, covered, for 45 minutes.",
                    "Stir in garlic, ginger, and 1 tbsp butter; cook covered on low for 20 minutes.",
                    "Mix in berbere and remaining 2 tbsp butter; simmer covered on low for 30 minutes.",
                    "Add chicken, stock, salt, and wine; bring to a boil, then simmer covered on low for 45 minutes.",
                    "Taste and adjust berbere, add pierced boiled eggs, and simmer covered for 15 minutes.",
                    "Slice the eggs and serve the stew hot alongside injera, bread, or rice."
                ]
            },
            new Recipe
            {
                Slug = "pastel-de-choclo",
                Title = "Pastel de Choclo",
                Description = "Chilean layered casserole with seasoned ground beef, sweet pureed corn topping, boiled eggs, and olives.",
                ReferenceUrl = "https://www.lafujimama.com/pastel-de-choclo/",
                Ingredients =
                [
                    "[Filling] 1 lb ground beef",
                    "[Filling] 2 large chopped onions",
                    "[Filling] 2 tsp olive oil",
                    "[Filling] 2 finely chopped garlic cloves",
                    "[Filling] 1 tbsp beef bouillon powder",
                    "[Filling] 1/2 tsp garlic salt",
                    "[Filling] 1 1/2 tsp paprika",
                    "[Filling] 1/2 tsp ground cumin",
                    "[Filling] 1/2 tsp dried oregano",
                    "[Corn Topping] 40 oz thawed corn kernels",
                    "[Corn Topping] 1 can (14.75 oz) creamed corn",
                    "[Corn Topping] 3/4 tsp dried basil",
                    "[Corn Topping] 3 tbsp vegetable shortening",
                    "[Corn Topping] 1 1/2 tsp beef bouillon powder",
                    "[Corn Topping] 1/2 tsp fine sea salt",
                    "[Assembly] 2 large thinly sliced hardboiled eggs",
                    "[Assembly] 3 oz sliced black olives",
                    "[Assembly] Granulated sugar for sprinkling on top"
                ],
                Steps =
                [
                    "[Filling] Brown beef and chopped onions in olive oil over medium-high heat.",
                    "[Filling] Stir in garlic, 1 tbsp bouillon, garlic salt, paprika, cumin, and oregano; cook through, adjust salt, and simmer on medium-low until onions are soft.",
                    "[Corn Topping] Pulse corn kernels, creamed corn, and basil in batches in a blender until pureed but slightly textured.",
                    "[Corn Topping] Boil the corn puree in a pot with shortening, 1 1/2 tsp bouillon, and sea salt, stirring constantly for 5 minutes after boiling.",
                    "[Assembly] Grease a 13x9-inch dish and spread a thin base layer of the corn mixture.",
                    "[Assembly] Layer all of the beef mixture on top, scatter sliced eggs and olives over it, and cover with the remaining corn topping.",
                    "[Assembly] Score the top with a fork and sprinkle lightly with granulated sugar.",
                    "[Baking] Bake at 350°F for 30 minutes until bubbling at the edges, then broil on high until golden brown and rest 10 minutes before serving."
                ]
            }
        ];

        [HttpGet("")]
        public IActionResult Index()
        {
            return View(_recipes);
        }

        [HttpGet("{slug}")]
        public IActionResult Details(string slug)
        {
            var recipe = _recipes.FirstOrDefault(r =>
                r.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));

            if (recipe is null)
            {
                return NotFound();
            }

            return View(recipe);
        }
    }
}
