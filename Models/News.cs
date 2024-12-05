using System;
using System.Collections.Generic;

namespace CRUD.Models
{
    public partial class News
    {
        public int NewsId { get; set; }
        public string? NewsName { get; set; }
        public byte[]? NewsImg { get; set; }
        public string? NewsDescription { get; set; }
    }
}
