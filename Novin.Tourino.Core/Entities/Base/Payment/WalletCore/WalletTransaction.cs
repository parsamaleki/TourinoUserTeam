using Novin.Common.Core.Entities;
using Novin.Tourino.Core.Entities.Base.BaseCommon;
using Novin.Tourino.Core.Entities.Base.Payment.WalletCore.WalletSub;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Novin.Tourino.Core.Entities.Base.Payment.WalletCore
{
    public class WalletTransaction : SQLThing
    {
        public int WalletId { get; set; }
        public Wallet Wallet { get; set; }

        public Money Amount { get; set; } = new Money();

        public WalletTransactionType Type { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow;


        public int? PaymentTransactionId { get; set; }
        public Transaction PaymentTransaction { get; set; }

        public string Description { get; set; }
    }
}
