using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CRUD.Models;

namespace CRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartsController : ControllerBase
    {
        private readonly FPTULibContext _context;

        public CartsController(FPTULibContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cart>>> GetCarts()
        {
            if (_context.Carts == null)
            {
                return NotFound();
            }
            return await _context.Carts.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cart>> GetCart(int id)
        {
            if (_context.Carts == null)
            {
                return NotFound();
            }
            var cart = await _context.Carts.FindAsync(id);

            if (cart == null)
            {
                return NotFound();
            }

            return cart;
        }
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Cart>>> GetCartsByUserId(int userId)
        {
            if (_context.Carts == null)
            {
                return NotFound();
            }
            var carts = await _context.Carts.Where(c => c.UserId == userId).ToListAsync();

            if (carts == null || !carts.Any())
            {
                return NotFound();
            }

            return Ok(carts);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCart(int id, Cart cart)
        {
            if (id != cart.CartId)
            {
                return BadRequest();
            }

            _context.Entry(cart).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CartExists(id))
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

        [HttpPost]
        public async Task<ActionResult<Cart>> PostCart(Cart cart)
        {
            if (_context.Carts == null)
            {
                return Problem("Entity set 'FPTULibContext.Carts'  is null.");
            }
            _context.Carts.Add(cart);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (CartExists(cart.CartId))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetCart", new { id = cart.CartId }, cart);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCart(int id)
        {
            if (_context.Carts == null)
            {
                return NotFound();
            }
            var cart = await _context.Carts.FindAsync(id);
            if (cart == null)
            {
                return NotFound();
            }

            _context.Carts.Remove(cart);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CartExists(int id)
        {
            return (_context.Carts?.Any(e => e.CartId == id)).GetValueOrDefault();
        }
[HttpPost("add")]
public async Task<ActionResult<object>> AddBookToCart(string registrationCode, int userId)
{
    var book = await _context.Books.FirstOrDefaultAsync(b => b.RegistrationCode == registrationCode);
    if (book == null || !book.IsAvailableForLoan.GetValueOrDefault())
    {
        return NotFound("The book is not available for loan or does not exist.");
    }

    var maxCartId = await _context.Carts.MaxAsync(c => (int?)c.CartId);
    int newCartId = (maxCartId ?? 0) + 1;

    var cart = new Cart
    {
        CartId = newCartId,
        RegistrationCode = registrationCode,
        UserId = userId,
        IsBorrowed = false,
        IsReturned = false,
        BorrowDate = null,
        ReturnDate = null
    };

    _context.Carts.Add(cart);
    await _context.SaveChangesAsync();

    return CreatedAtAction("GetCart", new { id = cart.CartId }, new 
    {
        Message = "Book successfully added to cart.",
        CartDetails = cart,
        BookDetails = new
        {
            book.BookId,
            book.Title,
            book.ImageUrl,
            book.RegistrationCode,
            book.Author,
            book.TotalCopies,
            book.CurrentlyBorrowed,
            book.IsAvailableForLoan
        }
    });
}



        [HttpPut("borrow")]
        public async Task<IActionResult> BorrowBook(string registrationCode, int userId)
        {
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.RegistrationCode == registrationCode && c.UserId == userId && c.IsBorrowed == false);
            if (cart == null)
            {
                return NotFound("Cart entry not found or book already borrowed.");
            }

            cart.IsBorrowed = true;
            cart.BorrowDate = DateTime.UtcNow;

            var book = await _context.Books.FirstOrDefaultAsync(b => b.RegistrationCode == registrationCode);
            if (book != null)
            {
                if (book.TotalCopies > 0)
                {
                    book.TotalCopies -= 1;
                }

                book.CurrentlyBorrowed = (book.CurrentlyBorrowed ?? 0) + 1;

                if (book.CurrentlyBorrowed >= book.TotalCopies)
                {
                    book.IsAvailableForLoan = false;
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Book successfully borrowed." });
        }

        [HttpPut("return")]
        public async Task<IActionResult> ReturnBook(string registrationCode, int userId)
        {
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.RegistrationCode == registrationCode && c.UserId == userId && c.IsBorrowed == true && c.IsReturned == false);
            if (cart == null)
            {
                return NotFound("Cart entry not found or book not borrowed.");
            }

            cart.IsReturned = true;
            cart.ReturnDate = DateTime.UtcNow;

            var book = await _context.Books.FirstOrDefaultAsync(b => b.RegistrationCode == registrationCode);
            if (book != null)
            {
                book.TotalCopies += 1;

                book.CurrentlyBorrowed = (book.CurrentlyBorrowed ?? 1) - 1;

                if (book.CurrentlyBorrowed < book.TotalCopies)
                {
                    book.IsAvailableForLoan = true;
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Book successfully returned." });
        }
    }
}
