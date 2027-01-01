namespace Recipes.Models
{
    public class Recipe
    {
        public string Slug { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ReferenceUrl { get; set; } = string.Empty;
        public List<string> Ingredients { get; set; } = [];
        public List<string> Steps { get; set; } = [];
    }
}
