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
        //// GET: api/Books/by-registration-code?code=XX/XXXX######
        //[HttpGet("by-registration-code")]
        //public async Task<ActionResult<Book>> GetBookByRegistrationCode([FromQuery] string code)
        //{
        //    if (_context.Books == null)
        //    {
        //        return NotFound();
        //    }

        //    // Validate format of the registration code
        //    if (!IsValidRegistrationCode(code))
        //    {
        //        return BadRequest("Invalid registration code format. Expected format: 'XX/XXXX######'.");
        //    }

        //    // Find the book by registration code
        //    var book = await _context.Books
        //        .FirstOrDefaultAsync(b => b.RegistrationCode == code);

        //    if (book == null)
        //    {
        //        return NotFound();
        //    }

        //    return Ok(book);
        //}

        //// GET: api/Books/Search?title=someTitle
        //[HttpGet("by-title")]
        //public async Task<IActionResult> SearchBooksByTitle([FromQuery] string title)
        //{
        //    if (string.IsNullOrEmpty(title))
        //    {
        //        return BadRequest("Title is required.");
        //    }

        //    var books = _context.Books
        //        .Where(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase))
        //        .ToList();

        //    if (!books.Any())
        //    {
        //        return NotFound("No books found with the given title.");
        //    }

        //    return Ok(books);
        //}

        //// GET: api/Books/SearchByAuthor?author=John
        //[HttpGet("by-Author")]
        //public async Task<IActionResult> SearchBooksByAuthor([FromQuery] string author)
        //{
        //    if (string.IsNullOrEmpty(author))
        //    {
        //        return BadRequest("Author is required.");
        //    }

        //    var books = _context.Books
        //        .Where(b => b.Author != null && b.Author.Contains(author, StringComparison.OrdinalIgnoreCase))
        //        .ToList();

        //    if (!books.Any())
        //    {
        //        return NotFound("No books found with the given author.");
        //    }

        //    return Ok(books);
        //}
        //// GET: api/Books/SearchByPublisher?publisher=TechBooks
        //[HttpGet("by-Publisher")]
        //public async Task<IActionResult> SearchBooksByPublisher([FromQuery] string publisher)
        //{
        //    if (string.IsNullOrEmpty(publisher))
        //    {
        //        return BadRequest("Publisher is required.");
        //    }

        //    var books = _context.Books
        //        .Where(b => b.Publisher != null && b.Publisher.Contains(publisher, StringComparison.OrdinalIgnoreCase))
        //        .ToList();

        //    if (!books.Any())
        //    {
        //        return NotFound("No books found with the given publisher.");
        //    }

        //    return Ok(books);
        //}
        //// GET: api/Books/SearchBySubject?subject=Science
        //[HttpGet("By-Subject")]
        //public async Task<IActionResult> SearchBooksBySubject([FromQuery] string subject)
        //{
        //    if (string.IsNullOrEmpty(subject))
        //    {
        //        return BadRequest("Subject is required.");
        //    }

        //    var books = _context.Books
        //        .Where(b => b.Specialization != null && b.Specialization.Contains(subject, StringComparison.OrdinalIgnoreCase))
        //        .ToList();

        //    if (!books.Any())
        //    {
        //        return NotFound("No books found with the given subject.");
        //    }

        //    return Ok(books);
        //}

        //// GET: api/Books/SearchByISBN?isbn=123456789
        //[HttpGet("By-ISBN")]
        //public async Task<IActionResult> SearchBooksByISBN([FromQuery] string isbn)
        //{
        //    if (string.IsNullOrEmpty(isbn))
        //    {
        //        return BadRequest("ISBN is required.");
        //    }

        //    var books = _context.Books
        //        .Where(b => b.Isbn != null && b.Isbn.Equals(isbn, StringComparison.OrdinalIgnoreCase))
        //        .ToList();

        //    if (!books.Any())
        //    {
        //        return NotFound("No books found with the given ISBN.");
        //    }

        //    return Ok(books);
        //}
        [HttpGet("Search")]
        public async Task<IActionResult> SearchBooks([FromQuery] string searchType, [FromQuery] string searchValue)
        {
            if (string.IsNullOrEmpty(searchType) || string.IsNullOrEmpty(searchValue))
            {
                return BadRequest("Both searchType and searchValue are required.");
            }

            IQueryable<Book> query = _context.Books;

            switch (searchType.ToLower())
            {
                case "title":
                    query = query.Where(b => b.Title.ToLower().Contains(searchValue.ToLower()));
                    break;

                case "author":
                    query = query.Where(b => b.Author != null && b.Author.ToLower().Contains(searchValue.ToLower()));
                    break;

                case "publisher":
                    query = query.Where(b => b.Publisher != null && b.Publisher.ToLower().Contains(searchValue.ToLower()));
                    break;

                case "subject":
                    query = query.Where(b => b.Specialization != null && b.Specialization.ToLower().Contains(searchValue.ToLower()));
                    break;

                case "isbn":
                    query = query.Where(b => b.Isbn != null && b.Isbn.ToLower() == searchValue.ToLower());
                    break;

                default:
                    return BadRequest("Invalid searchType. Valid values are: title, author, publisher, subject, isbn.");
            }

            var books = await query.ToListAsync();

            if (!books.Any())
            {
                return NotFound("No books found matching the criteria.");
            }

            return Ok(books);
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
