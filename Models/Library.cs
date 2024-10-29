using System;
using System.Collections.Generic;

namespace CRUD.Models
{
    public partial class Library
    {
        public int LibraryId { get; set; }
        public string? LibraryCode { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
    }
}
