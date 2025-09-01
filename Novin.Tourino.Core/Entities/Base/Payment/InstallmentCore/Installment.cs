using Novin.Common.Core.Entities;
using Novin.Tourino.Core.Entities.Base.BaseCommon;
using Novin.Tourino.Core.Entities.Base.Payment.InstallmentCore.InstallmentSub;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Novin.Tourino.Core.Entities.Base.Payment.InstallmentCore
{
    public class Installment : SQLThing
    {
        public int InstallmentPlanId { get; set; }
        public InstallmentPlan InstallmentPlan { get; set; }

        public int InstallmentNumber { get; set; } 
        public Money Amount { get; set; } = new Money();

        public DateTime DueDate { get; set; }
        public InstallmentStatus Status { get; set; } = InstallmentStatus.Pending;

        public int? TransactionId { get; set; }
        public Transaction Transaction { get; set; }
    }
}
