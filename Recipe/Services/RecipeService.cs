using Microsoft.EntityFrameworkCore;
using Recipe.Models;

namespace Recipe.Services;

public class RecipeService: IRecipeService
{
    private readonly RecipeContext _context;

    public RecipeService(RecipeContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<RecipeDTO>> GetAllRecipes()
    {
        return await _context.Recipes
            .Include(x => x.Ingredients)
            .Include(x => x.Steps)
            .Select(x => RecipeToDTO(x))
            .ToListAsync();
    }

    public async Task<RecipeDTO?> GetRecipeById(Guid id)
    {
        var recipe = await _context.Recipes
            .Include(x => x.Ingredients)
            .Include(x => x.Steps)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (recipe == null)
        {
            return null;
        }
        
        return RecipeToDTO(recipe);
    }

    public async Task<bool> UpdateRecipe(Guid id, RecipeDTO recipeDTO)
    {
        var recipe = await _context.Recipes
            .Include(x => x.Ingredients)
            .Include(x => x.Steps)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (recipe == null)
        {
            return false;
        }
        
        recipe.Name = recipeDTO.Name;
        
        _context.Ingredients.RemoveRange(recipe.Ingredients);
        _context.Steps.RemoveRange(recipe.Steps);

        foreach (var ingredientDTO in recipeDTO.Ingredients)
        {
            var ingredient = new Models.Ingredient
            {
                Id = ingredientDTO.Id,
                Name = ingredientDTO.Name,
                RecipeId = recipe.Id
            };
            _context.Ingredients.Add(ingredient);
        }

        foreach (var stepDTO in recipeDTO.Steps)
        {
            var step = new Models.Step
            {
                Id = stepDTO.Id,
                Name = stepDTO.Name,
                RecipeId = recipe.Id,
                Order = stepDTO.Order,
            };
            _context.Steps.Add(step);
        }
        
        try
        {
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!RecipeExists(id))
            {
                return false;
            }
            else
            {
                throw;
            }
        }
    }

    public async Task<RecipeDTO> CreateRecipe(RecipeDTO recipeDTO)
    {
        var recipe = new Models.Recipe
        {
            Id = recipeDTO.Id,
            Name = recipeDTO.Name,
        };
        
            _context.Recipes.Add(recipe);
        
        foreach (var ingredientDTO in recipeDTO.Ingredients)
        {
            var ingredient = new Models.Ingredient
            {
                Id = ingredientDTO.Id,
                RecipeId = recipe.Id,
                Name = ingredientDTO.Name,
            };
        
            _context.Ingredients.Add(ingredient);
        }

        foreach (var stepDTO in recipeDTO.Steps)
        {
            var step = new Models.Step
            {
                Id = stepDTO.Id,
                RecipeId = recipe.Id,
                Name = stepDTO.Name,
                Order = stepDTO.Order
            };

            _context.Steps.Add(step);
        }
        
        await _context.SaveChangesAsync();

        return RecipeToDTO(recipe);
    }

    public async Task<bool> DeleteRecipe(Guid id)
    {
        var recipe = await _context.Recipes.FindAsync(id);
        if (recipe == null)
        {
            return false;
        }

        _context.Recipes.Remove(recipe);
        await _context.SaveChangesAsync();
        return true;
    }
    
    private bool RecipeExists(Guid id)
    {
        return _context.Recipes.Any(e => e.Id == id);
    }
    private IngredientDTO IngredientToDTO(Models.Ingredient ingredient) =>
        new IngredientDTO
        {
            Id = ingredient.Id,
            Name = ingredient.Name,
        };

    private StepDTO StepToDTO(Models.Step step) =>
        new StepDTO
        {
            Id = step.Id,
            Name = step.Name,
            Order = step.Order,
        };
    
    private RecipeDTO RecipeToDTO(Models.Recipe recipe)
        {
            var ingredientsDTO = new List<IngredientDTO>();
            
            foreach (var ingredient in recipe.Ingredients)
            {
                IngredientDTO ingredientDTO = IngredientToDTO(ingredient);
                ingredientsDTO.Add(ingredientDTO);
            }

            var stepsDTO = new List<StepDTO>();

            foreach (var step in recipe.Steps)
            {
                StepDTO stepDTO = StepToDTO(step);   
                stepsDTO.Add(stepDTO);
            }
            
            stepsDTO.Sort((a,b) => a.Order.CompareTo(b.Order));
            
            return new RecipeDTO
            {
                Id = recipe.Id,
                Name = recipe.Name,
                Ingredients = ingredientsDTO,
                Steps = stepsDTO,
            };
        }
}