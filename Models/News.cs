using System;
using System.Collections.Generic;

namespace CRUD.Models
{
    public partial class News
    {
        public int NewId { get; set; }
        public string? NewName { get; set; }
        public string? NewImg { get; set; }
        public string? NewDescription { get; set; }
    }
}
