using System;
using System.Collections.Generic;

namespace CRUD.Models
{
    public partial class Book
    {
        public int BookId { get; set; }
        public string? ImageUrl { get; set; }
        public string Title { get; set; } = null!;
        public string? Edition { get; set; }
        public string? Isbn { get; set; }
        public string? RegistrationCode { get; set; }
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
    }
}
