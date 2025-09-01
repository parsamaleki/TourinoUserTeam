using Novin.Common.Core.Entities;
using Novin.Tourino.Core.Entities.Base.BaseCommon;
using Novin.Tourino.Core.Entities.Base.Payment.InstallmentCore.InstallmentSub;
using Novin.Tourino.Core.Entities.Base.TourCore;
using Novin.Tourino.Core.Entities.Base.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Novin.Tourino.Core.Entities.Base.Payment.InstallmentCore
{
    public class InstallmentPlan : SQLThing
    {

        public int ReservationId { get; set; }
        public Reservation Reservation { get; set; }

        public Money TotalAmount { get; set; } = new Money();
        public int InstallmentCount { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public InstallmentPlanStatus Status { get; set; } = InstallmentPlanStatus.Pending;

        public Money PaidAmount { get; set; } = new Money();

        public DateTime? NextDueDate { get; set; }

        public List<Installment> Installments { get; set; } = new();
    }
}
