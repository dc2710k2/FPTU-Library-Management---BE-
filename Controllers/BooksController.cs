using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CRUD.Models;
using NuGet.DependencyResolver;
using static System.Reflection.Metadata.BlobBuilder;

namespace CRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly FPTULibContext _context;

        public BooksController(FPTULibContext context)
        {
            _context = context;
        }

        // GET: api/Books
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
        {
          if (_context.Books == null)
          {
              return NotFound();
          }
            var result =  await _context.Books.ToListAsync();
            return result;
        }

        // GET: api/Books/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBook(int id)
        {
          if (_context.Books == null)
          {
              return NotFound();
          }
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            return book;
        }
        // GET: api/Books/by-registration-code?code=XX/XXXX######
        [HttpGet("by-registration-code")]
        public async Task<ActionResult<Book>> GetBookByRegistrationCode([FromQuery] string code)
        {
            if (_context.Books == null)
            {
                return NotFound();
            }

            // Validate format of the registration code
            if (!IsValidRegistrationCode(code))
            {
                return BadRequest("Invalid registration code format. Expected format: 'XX/XXXX######'.");
            }

            var books = await _context.Books.ToListAsync();

            var book = books.FirstOrDefault(b =>
                (b.RegistrationCode?.Replace(" ", "") ?? string.Empty) == code);

            if (book == null)
            {
                return NotFound();
            }

            return Ok(book);
        }



        // PUT: api/Books/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBook(int id, Book book)
        {
            if (id != book.BookId)
            {
                return BadRequest();
            }

            _context.Entry(book).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookExists(id))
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

        // POST: api/Books
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Book>> PostBook(Book book)
        {
          if (_context.Books == null)
          {
              return Problem("Entity set 'FPTULibContext.Books'  is null.");
          }
            _context.Books.Add(book);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (BookExists(book.BookId))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetBook", new { id = book.BookId }, book);
        }

        // DELETE: api/Books/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            if (_context.Books == null)
            {
                return NotFound();
            }
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NoContent();
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BookExists(int id)
        {
            return (_context.Books?.Any(e => e.BookId == id)).GetValueOrDefault();
        }
        private bool IsValidRegistrationCode(string code)
        {
            // Regular expression to match "XX/XXXX######" format
            var regex = new System.Text.RegularExpressions.Regex(@"^[A-Z]{2}/[A-Z]{4}\d{6}$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            return regex.IsMatch(code);
        }
        
    }
}
