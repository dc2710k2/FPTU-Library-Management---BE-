using AutoMapper;
using CRUD.Models;
using CRUD.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly FPTULibContext _context;
        private readonly IMapper _mapper;

        public BooksController(FPTULibContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/Books
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDTO>>> GetBooks()
        {
            if (_context.Books == null)
            {
                return NotFound();
            }

            var books = await _context.Books
                .Include(b => b.Category)          // Bao gồm Category
                .Include(b => b.Subject)           // Bao gồm Subject
                .Include(b => b.LibraryNavigation) // Bao gồm Library
                .Include(b => b.StorageNavigation) // Bao gồm Storage
                .ToListAsync();

            var bookDtos = _mapper.Map<List<BookDTO>>(books);  // Ánh xạ từ Book sang BookDTO
            return Ok(bookDtos);
        }

        // GET: api/Books/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookDTO>> GetBook(int id)
        {
            if (_context.Books == null)
            {
                return NotFound();
            }

            var book = await _context.Books
                .Include(b => b.Category)          // Bao gồm Category
                .Include(b => b.Subject)           // Bao gồm Subject
                .Include(b => b.LibraryNavigation) // Bao gồm Library
                .Include(b => b.StorageNavigation) // Bao gồm Storage
                .FirstOrDefaultAsync(b => b.BookId == id);

            if (book == null)
            {
                return NotFound();
            }

            var bookDto = _mapper.Map<BookDTO>(book);  // Ánh xạ từ Book sang BookDTO
            return Ok(bookDto);
        }

        // PUT: api/Books/5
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
        [HttpPost]
        public async Task<ActionResult<BookDTO>> PostBook(Book book)
        {
            if (_context.Books == null)
            {
                return Problem("Entity set 'FPTULibContext.Books' is null.");
            }

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            var bookDto = _mapper.Map<BookDTO>(book);  // Ánh xạ từ Book sang BookDTO
            return CreatedAtAction("GetBook", new { id = book.BookId }, bookDto);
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
    }
}
