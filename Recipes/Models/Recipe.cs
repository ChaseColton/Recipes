using System.ComponentModel.DataAnnotations;

namespace Recipes.Models
{
    public class Recipe
    {
        public int Id { get; set; }

        [Required]
        public string Slug { get; set; } = string.Empty;

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Url]
        public string ReferenceUrl { get; set; } = string.Empty;

        public List<string> Ingredients { get; set; } = [];
        public List<string> Steps { get; set; } = [];
    }
}
