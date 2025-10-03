using System.ComponentModel.DataAnnotations;

namespace Recipe.Models;

public class RecipeDTO
{
    public Guid Id { get; set; }
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
    [Required]
    [MinLength(1)]
    public ICollection<IngredientDTO> Ingredients { get; set; }
    [Required]
    [MinLength(1)]
    public ICollection<StepDTO> Steps { get; set; }
}

public class IngredientDTO
{
    public Guid Id { get; set; }
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
}

public class StepDTO
{
    public Guid Id { get; set; }
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
    [Required]
    [Range(0, int.MaxValue)]
    public int Order { get; set; }
}
