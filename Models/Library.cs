using System;
using System.Collections.Generic;

namespace CRUD.Models
{
    public partial class Library
    {
        public Library()
        {
            Books = new HashSet<Book>();
            Storages = new HashSet<Storage>();
        }

        public int LibraryId { get; set; }
        public string? LibraryCode { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }

        public virtual ICollection<Book> Books { get; set; }
        public virtual ICollection<Storage> Storages { get; set; }
    }
}
