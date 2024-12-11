using System;
using System.Collections.Generic;

namespace CRUD.Models
{
    public partial class Event
    {
        public int EventId { get; set; }
        public string? EventName { get; set; }
        public string? EventImg { get; set; }
        public string? EventDescription { get; set; }
    }
}
