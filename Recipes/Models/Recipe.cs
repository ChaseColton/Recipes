using System.ComponentModel.DataAnnotations;

namespace Recipes.Models
{
    public class Recipe
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter a recipe title.")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Url(ErrorMessage = "Please enter a valid URL starting with http:// or https://")]
        public string? ReferenceUrl { get; set; }

        public List<string> Ingredients { get; set; } = [];
        public List<string> Steps { get; set; } = [];

        public string? OtherNotes { get; set; }
    }
}
