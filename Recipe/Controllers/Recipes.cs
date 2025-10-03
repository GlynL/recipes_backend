using Microsoft.AspNetCore.Mvc;
using Recipe.Models;
using Recipe.Services;

// working with data - entity framework
// https://learn.microsoft.com/en-us/aspnet/web-api/overview/data/using-web-api-with-entity-framework/part-4

namespace Recipe.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Recipes : ControllerBase
    {
        private readonly IRecipeService _recipeService;

        public Recipes(IRecipeService recipeService)
        {
            _recipeService = recipeService;
        }

        // GET: api/Recipes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RecipeDTO>>> GetRecipes()
        {
            var recipes=  await _recipeService.GetAllRecipes();
            return Ok(recipes);
        }

        // GET: api/Recipes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RecipeDTO>> GetRecipe(Guid id)
        {
            var recipe = await _recipeService.GetRecipeById(id);
            if (recipe == null)
            {
                return NotFound();
            }

            return Ok(recipe);
        }

        // PUT: api/Recipes/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRecipe(Guid id, RecipeDTO recipeDTO)
        {
            if (id != recipeDTO.Id)
            {
                return BadRequest();
            }

            var success = await _recipeService.UpdateRecipe(id, recipeDTO);

            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // POST: api/Recipes
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<RecipeDTO>> PostRecipe(RecipeDTO recipeDTO)
        {
            var createdRecipeDTO = await _recipeService.CreateRecipe(recipeDTO);
            return CreatedAtAction(nameof(GetRecipe), new { id = createdRecipeDTO.Id }, createdRecipeDTO);
        }

        // DELETE: api/Recipes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRecipe(Guid id)
        {
            var success = await _recipeService.DeleteRecipe(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
