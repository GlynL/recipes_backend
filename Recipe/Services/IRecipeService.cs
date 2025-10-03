using Recipe.Models;

namespace Recipe.Services;

public interface IRecipeService
{
    Task<IEnumerable<RecipeDTO>> GetAllRecipes();   
    Task<RecipeDTO?> GetRecipeById(Guid id);
    Task<bool> UpdateRecipe(Guid id, RecipeDTO recipe);
    Task<RecipeDTO> CreateRecipe(RecipeDTO recipe);
    Task<bool> DeleteRecipe(Guid id);
}