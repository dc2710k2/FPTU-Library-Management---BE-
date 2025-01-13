using CRUD.Models;

namespace CRUD.DTO
{
    public class UserDTO
    {


        public int UserId { get; set; }
        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public int? RoleId { get; set; }
        public string? RoleName { get; set; }  // Chỉ có RoleName
        public DateTime? IssueDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Status { get; set; }

        // Forgot Password Fields
       // public string? PasswordResetToken { get; set; }
      //  public DateTime? TokenExpiry { get; set; }


    }
}
