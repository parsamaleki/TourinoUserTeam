using Novin.Common.Core.Entities;
using Novin.Tourino.Core.Entities.Base.Payment.DiscountCore.DiscountSub;
using Novin.Tourino.Core.Entities.Base.TourCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Novin.Tourino.Core.Entities.Base.Payment.DiscountCore
{
    public class Discount : SQLThing
    {
        public DiscountType type { get; set; }        

        public int TourId { get; set; }
        public Tour Tour { get; set; }

        public string? Code { get; set; }

        public decimal? Percentage { get; set; }

        public decimal? FixedAmountPerTicket { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public bool IsStackable { get; set; } = false; 
        public int? MaxUses { get; set; }     
        public int UsesCount { get; set; } = 0;
        public int? MaxUsesPerUser { get; set; } = 1;
        public decimal? MinimumOrderAmount { get; set; } 


        public int Priority { get; set; } = 0;

        public string? Description { get; set; }
    }
}
