using System;
using System.Collections.Generic;

namespace CRUD.Models
{
    public partial class Book
    {
        public Book()
        {
            Carts = new HashSet<Cart>();
        }

        public int BookId { get; set; }
        public string? ImageUrl { get; set; }
        public string? Title { get; set; }
        public string? Edition { get; set; }
        public string? Isbn { get; set; }
        public string RegistrationCode { get; set; } = null!;
        public string? Author { get; set; }
        public string? Publisher { get; set; }
        public int? PublicationYear { get; set; }
        public string? PhysicalDescription { get; set; }
        public string? Specialization { get; set; }
        public int? TotalCopies { get; set; }
        public bool? IsAvailableForLoan { get; set; }
        public int? CurrentlyBorrowed { get; set; }
        public int? Library { get; set; }
        public int? Storage { get; set; }
        public string? Status { get; set; }
        public int? CategoryId { get; set; }
        public int? SubjectId { get; set; }
        public string? Ddc { get; set; }

        public virtual Category? Category { get; set; }
        public virtual Library? LibraryNavigation { get; set; }
        public virtual Storage? StorageNavigation { get; set; }
        public virtual Subject? Subject { get; set; }
        public virtual ICollection<Cart> Carts { get; set; }
    }
}
