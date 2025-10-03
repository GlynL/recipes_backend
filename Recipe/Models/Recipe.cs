namespace Recipe.Models;

public class Recipe
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public ICollection<Ingredient> Ingredients { get; } = new List<Ingredient>();
    public ICollection<Step> Steps { get; } = new List<Step>();
}

public class Ingredient
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Guid RecipeId { get; set; }
    
    // public Recipe Recipe { get; set; } -- if you want to be able to reference the recipe from the ingredient
}

public class Step
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public int Order { get; set; }
    public Guid RecipeId { get; set; }
    // public Recipe Recipe { get; set; } -- if you want to be able to reference the recipe from the ingredient
}