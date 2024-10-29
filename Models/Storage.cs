using System;
using System.Collections.Generic;

namespace CRUD.Models
{
    public partial class Storage
    {
        public int StorageId { get; set; }
        public int? LibraryId { get; set; }
        public string? StorageCode { get; set; }
        public string? Name { get; set; }
        public string? Location { get; set; }
        public string? Description { get; set; }
    }
}
