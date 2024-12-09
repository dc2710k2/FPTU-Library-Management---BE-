using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CRUD.Models;
using CRUD.Service;
using Microsoft.AspNetCore.Authorization;

namespace CRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class CartsController : ControllerBase
    {
        private readonly FPTULibContext _context;
        private readonly IEmailService _emailService;

        public CartsController(FPTULibContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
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
            // Check if the book exists and is available for loan
            var book = await _context.Books.FirstOrDefaultAsync(b => b.RegistrationCode == registrationCode);
            if (book == null || !book.IsAvailableForLoan.GetValueOrDefault())
            {
                return NotFound("The book is not available for loan or does not exist.");
            }

            // Check if the cart already exists with the same registrationCode and userId
            // Check if the cart already exists with the same registrationCode and userId
            var existingCart = await _context.Carts
                .FirstOrDefaultAsync(c => c.RegistrationCode == registrationCode
                                           && c.UserId == userId
                                           && (c.IsReturned == null || !c.IsReturned.Value)); // Handle nullable bool manually

            if (existingCart != null)
            {
                // If a cart already exists and the book has not been returned yet, prevent adding it again
                return Conflict("You already have this book in your cart or it is currently borrowed.");
            }


            // Generate a new CartId
            var maxCartId = await _context.Carts.MaxAsync(c => (int?)c.CartId);
            int newCartId = (maxCartId ?? 0) + 1;

            // Create a new cart for the user
            var cart = new Cart
            {
                CartId = newCartId,
                RegistrationCode = registrationCode,
                UserId = userId,
                IsBorrowed = false,
                IsReturned = false,
                Status = null,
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



        [HttpPost("request-borrow")]

        public async Task<ActionResult> RequestBorrow(string registrationCode, int userId, int cartID)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.RegistrationCode == registrationCode);

            if (book == null || !book.IsAvailableForLoan.GetValueOrDefault())
            {
                return NotFound("The book is not available for loan or does not exist.");
            }

            var cart = new Cart
            {
                CartId = cartID,
                RegistrationCode = registrationCode,
                UserId = userId,
                IsBorrowed = false,
                IsReturned = false,
                Status = "Pending",
                BorrowDate = DateTime.Now,
                ReturnDate = null,
            };

            _context.Carts.Update(cart);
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
                cart.Status = "Approved";
                cart.IsReturned = true;
                cart.ReturnDate = DateTime.UtcNow;

                var book = await _context.Books.FirstOrDefaultAsync(b => b.RegistrationCode == cart.RegistrationCode);
               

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
        // Check for overdue borrowed books
        [HttpGet("check-overdue")]

        public async Task<ActionResult<IEnumerable<object>>> CheckOverdueBooks()
        {
            // Ensure the Carts DbSet is not null
            if (_context.Carts == null)
            {
                return NotFound(new { message = "Carts entity set is not available." });
            }

            try
            {
                // Find all borrowed carts where the return date is overdue
                var overdueCarts = await _context.Carts
                    .Where(c => c.IsBorrowed.HasValue && c.IsBorrowed.Value // Ensure IsBorrowed is true
                                && c.IsReturned.HasValue && !c.IsReturned.Value // Ensure IsReturned is false
                                    ) // Ensure BorrowDate is not null
                    .Select(c => new
                    {
                        c.CartId,
                        c.RegistrationCode,
                        c.UserId,
                        BorrowDate = c.BorrowDate.Value, // Safe to use Value because of HasValue check
                        DaysBorrowed = EF.Functions.DateDiffDay(c.BorrowDate.Value, DateTime.UtcNow),
                        IsOverdue = EF.Functions.DateDiffDay(c.BorrowDate.Value, DateTime.UtcNow) > 14
                    })
                    .Where(cart => cart.IsOverdue) // Filter carts that are overdue
                    .ToListAsync();

                // Check if there are overdue carts
                if (overdueCarts == null || !overdueCarts.Any())
                {
                    return Ok(new { message = "No overdue books found." });
                }

                return Ok(new
                {
                    message = "Overdue books found.",
                    OverdueCarts = overdueCarts
                });
            }
            catch (Exception ex)
            {
                // Log the error (optional)
                return StatusCode(500, new { message = "An error occurred while checking overdue books.", error = ex.Message });
            }
        }
        [HttpPost("notify-overdue")]

        public async Task<IActionResult> NotifyOverdueUsers()
        {
            if (_context.Carts == null)
            {
                return NotFound("Carts entity set is not available.");
            }

            try
            {
                // Fetch overdue carts
                var overdueCarts = await _context.Carts
                    .Where(c => c.IsBorrowed.HasValue && c.IsBorrowed.Value
                                && c.IsReturned.HasValue && !c.IsReturned.Value
                                && c.BorrowDate.HasValue && c.IsOverdue.Value == true)
                    .Include(c => c.User)

                    .ToListAsync();

                if (overdueCarts == null || !overdueCarts.Any())
                {
                    return Ok(new { message = "No overdue books found." });
                }

                foreach (var cart in overdueCarts)
                {
                    var user = cart.User;
                    if (user != null && !string.IsNullOrEmpty(user.Email))
                    {
                        var overdueMessage = $"Dear {cart.User.Email},\n\n" +
                                             $"The book with registration code {cart.RegistrationCode} you borrowed is overdue. Please return it as soon as possible.\n\n" +
                                             "Thank you.";

                        await _emailService.SendEmailAsync(user.Email, "Overdue Book Notification", overdueMessage);
                    }
                }

                return Ok(new { message = "Overdue book notifications sent." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while notifying overdue users.", error = ex.Message });
            }
        }
        [HttpPost("confirm")]
        public async Task<IActionResult> ConfirmBorrowReturn([FromForm] string registrationCode, int userId)
        {
            if (_context.Carts == null)
            {
                return NotFound("Cart table is not initialized.");
            }

            // Get the cart item using the registration code and userId
            var cartItem = await _context.Carts.FirstOrDefaultAsync(c => c.RegistrationCode == registrationCode && c.UserId == userId);

            if (cartItem == null)
            {
                return NotFound("No cart entry found for the provided Registration Code.");
            }

            // Fetch the user information
            var user = await _context.Users.FindAsync(userId);

            // Fetch the book information using the registration code
            var book = await _context.Books.FirstOrDefaultAsync(b => b.RegistrationCode == registrationCode);

            if (book == null)
            {
                return NotFound("No book found for the provided Registration Code.");
            }

            // Check conditions for borrowing and returning
            if (cartItem.Status == "Approved")
            {
                // If the status is "Approved", mark it as "Taken"
                cartItem.Status = "Taken";
                cartItem.IsBorrowed = true;

                // Update the BorrowDate up to minutes (without seconds and milliseconds)
                cartItem.BorrowDate = DateTime.Now.AddSeconds(-DateTime.Now.Second).AddMilliseconds(-DateTime.Now.Millisecond);  // Remove seconds and milliseconds

                if (book != null)
                {
                    // Check if total copies are greater than currently borrowed
                    book.TotalCopies -= 1;
                    book.CurrentlyBorrowed = (book.CurrentlyBorrowed ?? 0) + 1;
                    if (book.TotalCopies <= book.CurrentlyBorrowed)
                    {
                        book.IsAvailableForLoan = false;
                    }
                }

                // Save changes to the database
                await _context.SaveChangesAsync();

                // Return success message for borrowing
                return Ok(new
                {
                    Message = "Mượn thành công.",
                    UserName = user.Username,
                    BookName = book.Title,
                    RegistrationCode = cartItem.RegistrationCode,
                    IsBorrowed = cartItem.IsBorrowed,
                    IsReturned = cartItem.IsReturned,
                    Date = cartItem.BorrowDate,  // This now contains date up to the minute
                    Status = cartItem.Status
                });
            }
            else if (cartItem.Status == "Taken")
            {
                // If the status is "Taken", mark it as "Returned"
                cartItem.Status = "Returned";
                cartItem.IsReturned = true;
                cartItem.ReturnDate = DateTime.Now.AddSeconds(-DateTime.Now.Second).AddMilliseconds(-DateTime.Now.Millisecond);

                if (book != null)
                {
                    book.TotalCopies += 1;
                    book.CurrentlyBorrowed = (book.CurrentlyBorrowed ?? 1) - 1;
                    if (book.CurrentlyBorrowed < book.TotalCopies)
                    {
                        book.IsAvailableForLoan = true;
                    }
                }

                // Save changes to the database
                await _context.SaveChangesAsync();

                // Return success message for returning the book
                return Ok(new
                {
                    Message = "Trả thành công.",
                    UserName = user.Username,
                    BookName = book.Title,
                    RegistrationCode = cartItem.RegistrationCode,
                    IsBorrowed = cartItem.IsBorrowed,
                    IsReturned = cartItem.IsReturned,
                    Date = cartItem.ReturnDate,  // This now contains date up to the minute
                    Status = cartItem.Status
                });
            }
            else
            {
                // Handle case when the status is neither "Approved" nor "Taken"
                return BadRequest("Invalid status. Status should be 'Approved' or 'Taken' for further processing.");
            }

            // Save the changes to the database
            await _context.SaveChangesAsync();
        }



    }
}

