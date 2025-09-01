using Novin.Common.Core.Entities;
using Novin.Tourino.Core.Entities.Base.BaseCommon;
using Novin.Tourino.Core.Entities.Base.Users;
using Novin.Tourino.Core.Entities.Base.Users.TouristCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Novin.Tourino.Core.Entities.Base.Payment.WalletCore
{
    public class Wallet : SQLThing
    {
        public int TouristId { get; set; } 
        public Tourist Tourist { get; set; }    

        public Money Balance { get; set; } = new Money(); 

        public List<WalletTransaction> Transactions { get; set; }
    }
}
