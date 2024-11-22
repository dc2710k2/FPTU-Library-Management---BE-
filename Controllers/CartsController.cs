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
        //[HttpPost("add")]
        //public async Task<ActionResult<object>> AddBookToCart(string registrationCode, int userId)
        //{
        //    var book = await _context.Books.FirstOrDefaultAsync(b => b.RegistrationCode == registrationCode);
        //    if (book == null || !book.IsAvailableForLoan.GetValueOrDefault())
        //    {
        //        return NotFound("The book is not available for loan or does not exist.");
        //    }

        //    var maxCartId = await _context.Carts.MaxAsync(c => (int?)c.CartId);
        //    int newCartId = (maxCartId ?? 0) + 1;

        //    var cart = new Cart
        //    {
        //        CartId = newCartId,
        //        RegistrationCode = reggjghjghistrationCode,
        //        UserId = userId,
        //        IsBorrowed = false,
        //        IsReturned = false,
        //        BorrowDate = null,
        //        ReturnDate = null
        //    };

        //    _context.Carts.Add(cart);
        //    await _context.SaveChangesAsync();

        //    return CreatedAtAction("GetCart", new { id = cart.CartId }, new 
        //    {
        //        Message = "Book successfully added to cart.",
        //        CartDetails = cart,
        //        BookDetails = new
        //        {
        //            book.BookId,
        //            book.Title,
        //            book.ImageUrl,
        //            book.RegistrationCode,
        //            book.Author,
        //            book.TotalCopies,
        //            book.CurrentlyBorrowed,
        //            book.IsAvailableForLoan
        //        }
        //    });
        //}


        [HttpPost("request-borrow")]
        public async Task<ActionResult> RequestBorrow(string registrationCode, int userId)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.RegistrationCode == registrationCode);

            if (book == null || !book.IsAvailableForLoan.GetValueOrDefault())
            {
                return NotFound("The book is not available for loan or does not exist.");
            }
            var lastCart = await _context.Carts.OrderByDescending(c => c.CartId).FirstOrDefaultAsync();
            int nextCartId = lastCart == null ? 1 : lastCart.CartId + 1;

            var cart = new Cart
            {
                CartId = nextCartId,
                RegistrationCode = registrationCode,
                UserId = userId,
                IsBorrowed = false,
                IsReturned = false,
                Status = "Pending",
                BorrowDate = null,
                ReturnDate = null
            };

            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Borrow request submitted.",
                Cart = cart,
                Book = new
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

        // Request to return a borrowed book
        [HttpPost("request-return")]
        public async Task<ActionResult> RequestReturn(int cartId)
        {
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.CartId == cartId && c.IsBorrowed == true);

            if (cart == null)
            {
                return NotFound("Borrow record not found or the book has not been borrowed.");
            }

            cart.Status = "PendingReturn";
            await _context.SaveChangesAsync();

            var book = await _context.Books.FirstOrDefaultAsync(b => b.RegistrationCode == cart.RegistrationCode);
            if (book == null)
            {
                return NotFound("Book not found.");
            }

            return Ok(new
            {
                message = "Return request submitted.",
                Cart = cart,
                Book = new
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

        // Approve borrow or return request
        [HttpPut("approve/{cartId}")]
        public async Task<IActionResult> ApproveRequest(int cartId)
        {
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.CartId == cartId);

            if (cart == null)
            {
                return NotFound("Cart not found.");
            }

            if (cart.Status == "Pending")
            {
                cart.Status = "Approved";
                cart.IsBorrowed = true;
                cart.BorrowDate = DateTime.UtcNow;

                var book = await _context.Books.FirstOrDefaultAsync(b => b.RegistrationCode == cart.RegistrationCode);
                if (book != null)
                {
                    book.TotalCopies -= 1;
                    book.CurrentlyBorrowed = (book.CurrentlyBorrowed ?? 0) + 1;
                    if (book.TotalCopies <= book.CurrentlyBorrowed)
                    {
                        book.IsAvailableForLoan = false;
                    }
                }

                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "Borrow request approved.",
                    Cart = cart,
                    Book = new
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
            else if (cart.Status == "PendingReturn")
            {
                cart.Status = "Returned";
                cart.IsReturned = true;
                cart.ReturnDate = DateTime.UtcNow;

                var book = await _context.Books.FirstOrDefaultAsync(b => b.RegistrationCode == cart.RegistrationCode);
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
                return Ok(new
                {
                    message = "Return request approved.",
                    Cart = cart,
                    Book = new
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

            return BadRequest("Invalid cart status.");
        }

        // Reject borrow or return request
        [HttpPut("reject/{cartId}")]
        public async Task<IActionResult> RejectRequest(int cartId)
        {
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.CartId == cartId);

            if (cart == null)
            {
                return NotFound("Cart not found.");
            }

            if (cart.Status == "Pending" || cart.Status == "PendingReturn")
            {
                cart.Status = "Rejected";
                await _context.SaveChangesAsync();

                var book = await _context.Books.FirstOrDefaultAsync(b => b.RegistrationCode == cart.RegistrationCode);
                if (book == null)
                {
                    return NotFound("Book not found.");
                }

                return Ok(new
                {
                    message = "Request rejected.",
                    Cart = cart,
                    Book = new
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

            return BadRequest("Invalid cart status.");
        }
    }

}

