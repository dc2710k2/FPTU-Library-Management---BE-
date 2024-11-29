using System;
using System.Collections.Generic;

namespace CRUD.Models
{
    public partial class Subject
    {
        public Subject()
        {
            Books = new HashSet<Book>();
        }

        public int SubjectId { get; set; }
        public string? SubjectCode { get; set; }
        public string? SubjectName { get; set; }

        public virtual ICollection<Book> Books { get; set; }
    }
}
