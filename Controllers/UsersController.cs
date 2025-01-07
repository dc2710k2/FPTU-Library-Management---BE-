using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OfficeOpenXml;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CRUD.Models;
using AutoMapper;
using CRUD.DTO;
using Microsoft.AspNetCore.Authorization;
using Emgu.CV.Ocl;

namespace CRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    

    public class UsersController : ControllerBase
    {
        private readonly FPTULibContext _context;
        private readonly IMapper _mapper;

        public UsersController(FPTULibContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        //// GET: api/Users
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        //{
        //    if (_context.Users == null)
        //    {
        //        return NotFound();
        //    }
        //    return await _context.Users.ToListAsync();
        //}

        // POST: api/Users/ban/5
        [HttpPost("ban/{id}")]
        public async Task<IActionResult> BanUser(int id)
        {
           

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound("User not found.");
            }

            // Set the user's status to "banned"
            user.Status = "banned";
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return Ok($"User with ID {id} has been banned.");
        }

        // POST: api/Users/unban/
        [HttpPost("unban/{id}")]
        public async Task<IActionResult> UnbanUser(int id)
        {
           

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound("User not found.");
            }

            // Set the user's status to "active"
            user.Status = "active";
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return Ok($"User with ID {id} has been unbanned.");
        }

        // GET: api/Users
        [HttpGet]
        
        public async Task<ActionResult<IEnumerable<UserDTO>>> GetUsers()
        {
            if (_context.Users == null)
            {
                return NotFound("Entity set 'FPTULibContext.Users' is null.");
            }

            // Lấy danh sách Users từ database, bao gồm thông tin Role
            var users = await _context.Users
                .Include(u => u.Role) // Bao gồm thông tin Role
                .ToListAsync();

            // Ánh xạ sang danh sách UserDTO
            var userDtos = _mapper.Map<List<UserDTO>>(users);

            return Ok(userDtos);
        }

        //// GET: api/Users/5
        //[HttpGet("{id}")]
        //public async Task<ActionResult<User>> GetUser(int id)
        //{
        //    if (_context.Users == null)
        //    {
        //        return NotFound();
        //    }
        //    var user = await _context.Users.FindAsync(id);

        //    if (user == null)
        //    {
        //        return NotFound();
        //    }

        //    return user;
        //}
        // GET: api/Users/5
        [HttpGet("{id}")]
      
        public async Task<ActionResult<UserDTO>> GetUser(int id)
        {
            if (_context.Users == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .Include(u => u.Role) // Bao gồm thông tin Role
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null)
            {
                return NotFound();
            }

            // Ánh xạ từ User sang UserDTO
            var userDto = _mapper.Map<UserDTO>(user);

            return Ok(userDto);
        }
        // GET: api/Users/username/{username}
        [HttpGet("username/{username}")]
       
        public async Task<ActionResult<UserDTO>> GetUserByUsername(string username)
        {
            if (_context.Users == null)
            {
                return NotFound("Không tìm thấy người dùng.");
            }

            // Tìm người dùng theo username
            var user = await _context.Users
                .Include(u => u.Role)  // Đảm bảo bao gồm thông tin Role nếu cần
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                return NotFound($"Không tìm thấy người dùng với username: {username}");
            }

            // Ánh xạ User sang UserDTO
            var userDto = _mapper.Map<UserDTO>(user);

            // Trả về UserDTO
            return Ok(userDto);
        }



        //// PUT: api/Users/5
        //// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        //[HttpPut("{id}")]
        //public async Task<IActionResult> PutUser(int id, User user)
        //{
        //    if (id != user.UserId)
        //    {
        //        return BadRequest();
        //    }

        //    _context.Entry(user).State = EntityState.Modified;

        //    try
        //    {
        //        await _context.SaveChangesAsync();
        //    }
        //    catch (DbUpdateConcurrencyException)
        //    {
        //        if (!UserExists(id))
        //        {
        //            return NotFound();
        //        }
        //        else
        //        {
        //            throw;
        //        }
        //    }

        //    return NoContent();
        //}
        // PUT: api/Users/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUser(int id, UserDTO userDto)
        {
            if (id != userDto.UserId)
            {
                return BadRequest();
            }

            // Map UserDTO to User
            var user = _mapper.Map<User>(userDto);

            // Fetch the existing role if RoleName is provided
            if (!string.IsNullOrEmpty(userDto.RoleName))
            {
                var role = await _context.Roles
                    .FirstOrDefaultAsync(r => r.RoleName == userDto.RoleName);

                if (role != null)
                {
                    user.Role = role; // Assign the fetched role to the user
                    user.RoleId = role.RoleId; // Optionally set the RoleId
                }
                else
                {
                    return BadRequest("Invalid RoleName");
                }
            }

            _context.Entry(user).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(id))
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


        // POST: api/Users
        [HttpPost]
        public async Task<ActionResult<UserDTO>> PostUser(UserDTO userDto)
        {
            if (_context.Users == null)
            {
                return Problem("Entity set 'FPTULibContext.Users' is null.");
            }

            // Kiểm tra xem RoleName có hợp lệ không
            var role = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == userDto.RoleName);
            if (role == null)
            {
                return BadRequest("RoleName không hợp lệ. Vui lòng chọn một RoleName hợp lệ.");
            }

            // Ánh xạ từ UserDTO sang User
            var user = _mapper.Map<User>(userDto);

            // Tìm UserId lớn nhất hiện tại và tự tăng
            var maxUserId = await _context.Users.MaxAsync(u => (int?)u.UserId) ?? 0;
            user.UserId = maxUserId + 1;

            // Gán RoleId vào User (dựa trên RoleName)
            user.RoleId = role.RoleId;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Trả về UserDTO sau khi thêm mới
            userDto.UserId = user.UserId; // Đảm bảo trả về UserId vừa tạo
            return CreatedAtAction("GetUser", new { id = user.UserId }, userDto);
        }




        //// DELETE: api/Users/5
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteUser(int id)
        //{
        //    if (_context.Users == null)
        //    {
        //        return NotFound();
        //    }
        //    var user = await _context.Users.FindAsync(id);
        //    if (user == null)
        //    {
        //        return NotFound();
        //    }

        //    _context.Users.Remove(user);
        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}
        // DELETE: api/Users/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            if (_context.Users == null)
            {
                return NotFound();
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }


[HttpGet("export-users")]
    public async Task<IActionResult> ExportUsers()
    {
        // Fetch users from the database
        var users = await _context.Users.ToListAsync();

        if (users == null || !users.Any())
        {
            return NotFound("No users found to export.");
        }

        // Configure EPPlus License
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        using (var package = new ExcelPackage())
        {
            // Create a worksheet
            var worksheet = package.Workbook.Worksheets.Add("Users");

            // Add headers
            worksheet.Cells[1, 1].Value = "User ID";
            worksheet.Cells[1, 2].Value = "Username";
            worksheet.Cells[1, 3].Value = "PasswordHash";
            worksheet.Cells[1, 4].Value = "Full Name";
            worksheet.Cells[1, 5].Value = "Email";
            worksheet.Cells[1, 6].Value = "Phone Number";
            worksheet.Cells[1, 7].Value = "Role ID";
            worksheet.Cells[1, 8].Value = "Issue Date";
            worksheet.Cells[1, 9].Value = "Expiry Date";
            worksheet.Cells[1, 10].Value = "Status";

            // Add user data
            for (int i = 0; i < users.Count; i++)
            {
                var user = users[i];
                worksheet.Cells[i + 2, 1].Value = user.UserId;
                worksheet.Cells[i + 2, 2].Value = user.Username;
                worksheet.Cells[i + 2,3].Value= user.PasswordHash;
                worksheet.Cells[i + 2, 4].Value = user.FullName;
                worksheet.Cells[i + 2, 5].Value = user.Email;
                worksheet.Cells[i + 2, 6].Value = user.PhoneNumber;
                worksheet.Cells[i + 2, 7].Value = user.Role?.RoleId;
                worksheet.Cells[i + 2, 8].Value = user.IssueDate?.ToString("yyyy-MM-dd");
                worksheet.Cells[i + 2, 9].Value = user.ExpiryDate?.ToString("yyyy-MM-dd");
                worksheet.Cells[i + 2, 10].Value = user.Status;
            }

            // AutoFit columns
            worksheet.Cells.AutoFitColumns();

            // Generate the Excel file in memory
            var stream = new MemoryStream();
            package.SaveAs(stream);
            stream.Position = 0;

            // Return the file as a downloadable response
            string fileName = "UserList.xlsx";
            string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            return File(stream, contentType, fileName);
        }
    }

        [HttpPost("import-users")]
        public async Task<IActionResult> ImportUsers(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file was uploaded.");
            }

            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);

                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets[0];
                        var rowCount = worksheet.Dimension.Rows;

                        var userDtos = new List<UserDTO>();

                        for (int row = 2; row <= rowCount; row++) // Skip header row
                        {
                            var userDto = new UserDTO
                            {
                                UserId = int.Parse(worksheet.Cells[row, 1].Text.Trim()),
                                Username = worksheet.Cells[row, 2].Text.Trim(),
                                PasswordHash = worksheet.Cells[row, 3].Text.Trim(),
                                FullName = worksheet.Cells[row, 4].Text.Trim(),
                                Email = worksheet.Cells[row, 5].Text.Trim(),
                                PhoneNumber = worksheet.Cells[row, 6].Text.Trim(),
                                RoleId = int.TryParse(worksheet.Cells[row, 7].Text.Trim(), out var roleId) ? roleId : null,
                                IssueDate = DateTime.TryParse(worksheet.Cells[row, 8].Text.Trim(), out var issueDate) ? issueDate : null,
                                ExpiryDate = DateTime.TryParse(worksheet.Cells[row, 9].Text.Trim(), out var expiryDate) ? expiryDate : null,
                                Status = worksheet.Cells[row, 10].Text.Trim()
                            };

                            userDtos.Add(userDto);
                        }

                        // Map DTOs to Entities
                        var users = _mapper.Map<List<User>>(userDtos);

                        // Populate Role navigation property
                        foreach (var user in users)
                        {
                            if (user.RoleId.HasValue)
                            {
                                user.Role = await _context.Roles.FindAsync(user.RoleId.Value);
                            }
                        }

                        _context.Users.AddRange(users);
                        await _context.SaveChangesAsync();

                        return Ok($"Successfully imported {users.Count} users.");
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }





        private bool UserExists(int id)
        {
            return (_context.Users?.Any(e => e.UserId == id)).GetValueOrDefault();
        }
    }
}
