using Novin.Common.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Novin.Tourino.Core.Entities.Base.TourCore.TourSub
{
    public class Ticket : SQLThing
    {
        public int ReservationId { get; set; }
        public Reservation Reservation { get; set; }

        public string TicketNumber { get; set; } // کد بلیط یا QR Code
        public DateTime IssueDate { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public TicketStatus Status { get; set; } = TicketStatus.Valid;

        public string Notes { get; set; }

    }
}