using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookLibraryApiProj.DataBase;
using BookLibraryApiProj.Models;

namespace BookLibraryApiProj.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookCategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BookCategoriesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/BookCategories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookCategory>>> GetBookCategories()
        {
            return await _context.BookCategories.ToListAsync();
        }

        // GET: api/BookCategories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookCategory>> GetBookCategory(int id)
        {
            var category = await _context.BookCategories.FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return category;
        }

        // POST: api/BookCategories
        [HttpPost]
        public async Task<ActionResult<BookCategory>> PostBookCategory(BookCategory category)
        {
            _context.BookCategories.Add(category);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBookCategory), new { id = category.BookCategoryId }, category);
        }

        // PUT: api/BookCategories/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBookCategory(int id, BookCategory category)
        {
            if (id != category.BookCategoryId)
            {
                return BadRequest();
            }

            _context.Entry(category).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.BookCategories.Any(e => e.BookCategoryId == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/BookCategories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBookCategory(int id)
        {
            var category = await _context.BookCategories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            _context.BookCategories.Remove(category);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
