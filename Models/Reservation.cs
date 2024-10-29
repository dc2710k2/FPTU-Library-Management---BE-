using System;
using System.Collections.Generic;

namespace CRUD.Models
{
    public partial class Reservation
    {
        public int ReservedId { get; set; }
        public string? RegistrationCode { get; set; }
        public DateTime? ReservationDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int? UserId { get; set; }
    }
}
