using System;
using System.Collections.Generic;

namespace CRUD.Models
{
    public partial class Storage
    {
        public Storage()
        {
            Books = new HashSet<Book>();
        }

        public int StorageId { get; set; }
        public int? LibraryId { get; set; }
        public string? StorageCode { get; set; }
        public string? Name { get; set; }
        public string? Location { get; set; }
        public string? Description { get; set; }

        public virtual Library? Library { get; set; }
        public virtual ICollection<Book> Books { get; set; }
    }
}
