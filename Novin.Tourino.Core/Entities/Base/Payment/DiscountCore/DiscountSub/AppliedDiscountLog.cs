using Novin.Common.Core.Entities;
using Novin.Tourino.Core.Entities.Base.TourCore;
using Novin.Tourino.Core.Entities.Base.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Novin.Tourino.Core.Entities.Base.Payment.DiscountCore.DiscountSub
{
    public class AppliedDiscount : SQLThing
    {
        public int DiscountId { get; set; }
        public Discount Discount { get; set; }

        public int? TransactionId { get; set; }
        public Transaction Transaction { get; set; }


        public int ReservationId { get; set; }
        public Reservation Reservation { get; set; }

        public int Quantity { get; set; } 
        public decimal DiscountAmount { get; set; }

        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    }
}
