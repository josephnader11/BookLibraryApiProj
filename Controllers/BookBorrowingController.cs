using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookLibraryApiProj.Models;
using BookLibraryApiProj.DataBase;

namespace BookLibraryApiProj.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookBorrowingController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BookBorrowingController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/BookBorrowing
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookBorrowing>>> GetBookBorrowings()
        {
            try
            {
                var borrowings = await _context.BookBorrowings
                    .Include(b => b.Book)
                    .ToListAsync();
                return Ok(borrowings);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/BookBorrowing/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookBorrowing>> GetBookBorrowing(int id)
        {
            try
            {
                var bookBorrowing = await _context.BookBorrowings
                    .Include(b => b.Book)
                    .FirstOrDefaultAsync(b => b.BookId == id);

                if (bookBorrowing == null)
                {
                    return NotFound($"Book borrowing record with BookId {id} not found.");
                }

                return Ok(bookBorrowing);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // POST: api/BookBorrowing
        [HttpPost]
        public async Task<ActionResult<BookBorrowing>> CreateBookBorrowing(BookBorrowing bookBorrowing)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if book exists
                var bookExists = await _context.Books.AnyAsync(b => b.Id == bookBorrowing.BookId);
                if (!bookExists)
                {
                    return BadRequest($"Book with Id {bookBorrowing.BookId} does not exist.");
                }

                // Check if book is already borrowed
                var existingBorrowing = await _context.BookBorrowings
                    .FirstOrDefaultAsync(b => b.BookId == bookBorrowing.BookId && b.Status == "Borrowed");

                if (existingBorrowing != null)
                {
                    return BadRequest("This book is already borrowed.");
                }

                // Set default values
                if (bookBorrowing.BorrowDate == default)
                {
                    bookBorrowing.BorrowDate = DateTime.Now;
                }

                _context.BookBorrowings.Add(bookBorrowing);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetBookBorrowing),
                    new { id = bookBorrowing.BookId }, bookBorrowing);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // PUT: api/BookBorrowing/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBookBorrowing(int id, BookBorrowing bookBorrowing)
        {
            try
            {
                if (id != bookBorrowing.BookId)
                {
                    return BadRequest("BookId mismatch.");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingBorrowing = await _context.BookBorrowings.FindAsync(id);
                if (existingBorrowing == null)
                {
                    return NotFound($"Book borrowing record with BookId {id} not found.");
                }

                // Update properties
                existingBorrowing.BorrowerName = bookBorrowing.BorrowerName;
                existingBorrowing.BorrowerNumber = bookBorrowing.BorrowerNumber;
                existingBorrowing.BorrowDate = bookBorrowing.BorrowDate;
                existingBorrowing.ReturnDate = bookBorrowing.ReturnDate;
                existingBorrowing.Status = bookBorrowing.Status;

                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookBorrowingExists(id))
                {
                    return NotFound();
                }
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // DELETE: api/BookBorrowing/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBookBorrowing(int id)
        {
            try
            {
                var bookBorrowing = await _context.BookBorrowings.FindAsync(id);
                if (bookBorrowing == null)
                {
                    return NotFound($"Book borrowing record with BookId {id} not found.");
                }

                _context.BookBorrowings.Remove(bookBorrowing);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // PATCH: api/BookBorrowing/5/return - Special endpoint for returning books
        [HttpPatch("{id}/return")]
        public async Task<IActionResult> ReturnBook(int id)
        {
            try
            {
                var bookBorrowing = await _context.BookBorrowings.FindAsync(id);
                if (bookBorrowing == null)
                {
                    return NotFound($"Book borrowing record with BookId {id} not found.");
                }

                if (bookBorrowing.Status == "Available")
                {
                    return BadRequest("Book is already available.");
                }

                bookBorrowing.ReturnDate = DateTime.Now;
                bookBorrowing.Status = "Available";

                await _context.SaveChangesAsync();
                return Ok(new { message = "Book returned successfully", returnDate = bookBorrowing.ReturnDate });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/BookBorrowing/available - Get available books
        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<BookBorrowing>>> GetAvailableBooks()
        {
            try
            {
                var availableBooks = await _context.BookBorrowings
                    .Include(b => b.Book)
                    .Where(b => b.Status == "Available")
                    .ToListAsync();

                return Ok(availableBooks);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/BookBorrowing/borrowed - Get borrowed books
        [HttpGet("borrowed")]
        public async Task<ActionResult<IEnumerable<BookBorrowing>>> GetBorrowedBooks()
        {
            try
            {
                var borrowedBooks = await _context.BookBorrowings
                    .Include(b => b.Book)
                    .Where(b => b.Status == "Borrowed")
                    .ToListAsync();

                return Ok(borrowedBooks);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/BookBorrowing/borrower/{borrowerNumber} - Get books by borrower
        [HttpGet("borrower/{borrowerNumber}")]
        public async Task<ActionResult<IEnumerable<BookBorrowing>>> GetBooksByBorrower(string borrowerNumber)
        {
            try
            {
                var borrowerBooks = await _context.BookBorrowings
                    .Include(b => b.Book)
                    .Where(b => b.BorrowerNumber == borrowerNumber)
                    .ToListAsync();

                if (!borrowerBooks.Any())
                {
                    return NotFound($"No borrowing records found for borrower number: {borrowerNumber}");
                }

                return Ok(borrowerBooks);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Helper method
        private bool BookBorrowingExists(int id)
        {
            return _context.BookBorrowings.Any(e => e.BookId == id);
        }
    }
}