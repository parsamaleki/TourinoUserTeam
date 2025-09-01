using Novin.Common.Core.Entities;
using Novin.Tourino.Core.Entities.Base.BaseCommon;
using Novin.Tourino.Core.Entities.Base.Payment.TransactionCore.TransactionSub;
using Novin.Tourino.Core.Entities.Base.TourCore;
using Novin.Tourino.Core.Entities.Base.Users;


namespace Novin.Tourino.Core.Entities.Base.Payment.TransactionCore
{
    public class Transaction : SQLThing
    {


        public int ReservationId { get; set; }   
        public Reservation Reservation { get; set; }
        

        public Money Amount { get; set; } = new Money();

        public PaymentMethod Method { get; set; }
        public TransactionStatus Status { get; set; } = TransactionStatus.Pending;

        public string Note { get; set; }
    }
}
