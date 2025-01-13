using AutoMapper;
using CRUD.Models;
using CRUD.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Emgu.CV.Ocl;
using System.Web;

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
        public async Task<IActionResult> PutBook(int id, BookDTO bookDTO)
        {
            if (id != bookDTO.BookId)
            {
                return BadRequest();
            }

            _context.Entry(bookDTO).State = EntityState.Modified;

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
        // GET: api/Books/by-registration-code?code=XX/XXXX######
        [HttpGet("by-registration-code")]
        public async Task<ActionResult<BookDTO>> GetBookByRegistrationCode([FromQuery] string code)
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

            // Find the book by registration code
            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.RegistrationCode == code);

            if (book == null)
            {
                return NotFound();
            }

            var bookDto = _mapper.Map<BookDTO>(book);  // Ánh xạ từ Book sang BookDTO
            return Ok(bookDto);
        }

        [HttpGet("Search")]
        public async Task<IActionResult> SearchBooks([FromQuery] string searchType, [FromQuery] string searchValue)
        {
            if (string.IsNullOrEmpty(searchType) || string.IsNullOrEmpty(searchValue))
            {
                return BadRequest("Both searchType and searchValue are required.");
            }

            // Trim the search value to remove unnecessary spaces
            searchValue = searchValue.Trim();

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
                    query = query.Where(b => b.Subject.SubjectName != null && b.Subject.SubjectName.ToLower().Contains(searchValue.ToLower()));
                    break;

                case "isbn":
                    query = query.Where(b => b.Isbn != null && b.Isbn.ToLower() == searchValue.ToLower());
                    break;

                case "ddc":
                    query = query.Where(b => b.Ddc != null && b.Ddc.ToLower().Contains(searchValue.ToLower()));
                    break;

                case "specialization":
                    query = query.Where(b => b.Specialization != null && b.Specialization.ToLower().Contains(searchValue.ToLower()));
                    break;

                case "publicationyear":
                    if (int.TryParse(searchValue, out int year))
                    {
                        query = query.Where(b => b.PublicationYear == year);
                    }
                    else
                    {
                        return BadRequest("PublicationYear must be a valid integer.");
                    }
                    break;

                case "registrationcode":
                    query = query.Where(b => b.RegistrationCode.ToLower().Contains(searchValue.ToLower()));
                    break;

                default:
                    return BadRequest("Invalid searchType. Valid values are: title, author, publisher, subject, isbn, ddc, specialization, publicationyear, registrationcode.");
            }

            var books = await query.ToListAsync();

            if (!books.Any())
            {
                return NotFound("No books found matching the criteria.");
            }

            var bookDtos = _mapper.Map<List<BookDTO>>(books); // Map from Book to BookDTO
            return Ok(bookDtos);
        }



        [HttpPost]
        public async Task<ActionResult<BookDTO>> PostBook(Book book)
        {
            if (_context.Books == null)
            {
                return Problem("Entity set 'FPTULibContext.Books' is null.");
            }

            // Check for null input
            if (book == null)
            {
                return BadRequest("Book data is required.");
            }

            // Check if required fields are missing
            if (string.IsNullOrEmpty(book.Title) || string.IsNullOrEmpty(book.Isbn) || string.IsNullOrEmpty(book.RegistrationCode))
            {
                return BadRequest("Title, ISBN, and RegistrationCode are required fields.");
            }

            // Check for duplicate RegistrationCode
            bool isRegistrationCodeDuplicate = await _context.Books.AnyAsync(b => b.RegistrationCode == book.RegistrationCode);
            if (isRegistrationCodeDuplicate)
            {
                return BadRequest($"A book with RegistrationCode '{book.RegistrationCode}' already exists. Please use a unique RegistrationCode.");
            }

            try
            {
                // Add book to the database
                _context.Books.Add(book);
                await _context.SaveChangesAsync();

                // Map Book entity to BookDTO
                var bookDto = _mapper.Map<BookDTO>(book);

                // Return the created book as a response
                return CreatedAtAction("GetBook", new { id = book.BookId }, bookDto);
            }
            catch (Exception ex)
            {
                // Log the error for debugging
                return Problem($"An error occurred while creating the book: {ex.Message}");
            }
        }




        [HttpDelete("{registrationCode}")]
    public async Task<IActionResult> DeleteBook(string registrationCode)
    {
        // Decode registrationCode to handle encoded characters
        registrationCode = HttpUtility.UrlDecode(registrationCode);

        if (_context.Books == null)
        {
            return NotFound();
        }

        var relatedCarts = _context.Carts.Where(c => c.RegistrationCode == registrationCode);
        _context.Carts.RemoveRange(relatedCarts);

        var book = await _context.Books.FirstOrDefaultAsync(b => b.RegistrationCode == registrationCode);
        if (book == null)
        {
            return NotFound();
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
            var regex = new System.Text.RegularExpressions.Regex(@"^[A-Z]{2}/[A-Z]{4}\d{6}$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            return regex.IsMatch(code);
        }
    }
}
