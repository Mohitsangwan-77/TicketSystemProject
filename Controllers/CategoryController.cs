using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TicketSystem.Data;
using TicketSystem.Helpers;
using TicketSystem.Models;
using TicketSystem.Repository.IRepository;

namespace TicketSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ICategoryRepository _categoryRepository;
        public CategoryController(ApplicationDbContext context,ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
            _context = context;
        }
        [HttpGet("all")]
        public async Task<ApiResponse> GetAll()
        {
            return await _categoryRepository.GetAllAsync();
        }
        [HttpPost]
        public async Task<IActionResult> AddCategory([FromBody] Categories categories)
        {
            if (categories == null) return NotFound();
            if (!ModelState.IsValid) return BadRequest();
            var result = await _categoryRepository.AddAsync(categories);
            if(result.IsSuccess)
            {
                return Ok(result);
            }
            return BadRequest();
        }
        [HttpPut]
        public async Task<IActionResult> UpdateCategory([FromBody]Categories categories)
        {
            if (categories == null) return NotFound();
            if (!ModelState.IsValid) return BadRequest();
            var result = await _categoryRepository.UpdateAsync(categories);
            return Ok(result);
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var categoryInDb = await _context.Categories.FindAsync(id);
            if (categoryInDb == null) return NotFound();
            _context.Categories.Remove(categoryInDb);
            _context.SaveChanges();
            return Ok();
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return NotFound();
            return Ok(category);

        }
        [HttpGet("name")]
        public async Task<IActionResult> GetCategoryByName([FromQuery]String name)
        {
            var category = await _categoryRepository.GetByNameAsync(name);
            return Ok(category);

        }
    }
}
