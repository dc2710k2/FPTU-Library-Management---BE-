using System;
using System.Collections.Generic;

namespace CRUD.Models
{
    public partial class Cart
    {
        public int CartId { get; set; }
        public string? RegistrationCode { get; set; }
        public int? UserId { get; set; }
        public bool? IsBorrowed { get; set; }
        public bool? IsReturned { get; set; }
        public bool? IsOverdue { get; set; }
        public DateTime? BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string? Status { get; set; } = "Pending";
    

    public virtual Book? RegistrationCodeNavigation { get; set; }
        public virtual User? User { get; set; }
        public Book book { get; set; }
    }
}
