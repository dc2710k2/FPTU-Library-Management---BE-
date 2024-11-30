using System;

namespace CRUD.DTO
{
    public class BookDTO
    {
        public int BookId { get; set; }
        public string? ImageUrl { get; set; }
        public string? Title { get; set; }
        public string? Edition { get; set; }
        public string? Isbn { get; set; }
        public string RegistrationCode { get; set; }
        public string? Author { get; set; }
        public string? Publisher { get; set; }
        public int? PublicationYear { get; set; }
        public string? PhysicalDescription { get; set; }
        public string? Specialization { get; set; }
        public int? TotalCopies { get; set; }
        public bool? IsAvailableForLoan { get; set; }
        public int? CurrentlyBorrowed { get; set; }
        public string? Status { get; set; }
        public string? CategoryName { get; set; }  // Category Name
        public string? SubjectName { get; set; }  // Subject Name
        public string? Ddc { get; set; }
        public string? LibraryName { get; set; }  // Library Name
        public string? StorageName { get; set; }  // Storage Name
    }
}
