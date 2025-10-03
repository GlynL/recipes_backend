using Microsoft.EntityFrameworkCore;

namespace Recipe.Models;

public class RecipeContext : DbContext
{
    public RecipeContext(DbContextOptions<RecipeContext> options)
        :base(options)
    {}

    public DbSet<Recipe> Recipes { get; set; } = null!;
    public DbSet<Ingredient> Ingredients { get; set; } = null!;
    public DbSet<Step> Steps { get; set; } = null!;
}