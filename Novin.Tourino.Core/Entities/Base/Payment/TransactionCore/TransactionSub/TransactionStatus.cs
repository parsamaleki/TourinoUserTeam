using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Novin.Tourino.Core.Entities.Base.Payment.TransactionCore.TransactionSub
{
    public enum TransactionStatus
    {
        Pending,
        Succeeded,
        Failed,
        Cancelled
    }
}
