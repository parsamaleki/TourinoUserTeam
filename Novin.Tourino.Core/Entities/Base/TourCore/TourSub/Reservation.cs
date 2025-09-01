using System;
using System.Transactions;
using Novin.Common.Core.Entities;
using Novin.Tourino.Core.Entities.Base.TourCore.TourSub;
using Novin.Tourino.Core.Entities.Base.Users.TouristCore;
namespace Novin.Tourino.Core.Entities.Base.TourCore;

public class Reservation : SQLThing
{
    public int TourId { get; set; }
    public Tour Tour { get; set; }

    public int TouristId { get; set; }
    public Tourist Tourist { get; set; }

    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
    public DateTime ReservationDate { get; set; } = DateTime.Now;

    public int? TransactionId { get; set; }
    public Transaction Transaction { get; set; }

    public int? InstallmentPaymentId { get; set; }
    public InstallmentPayment InstallmentPayment { get; set; }

    public Ticket? Ticket { get; set; }

    public bool TicketIssued => Ticket != null && Ticket.Status == TicketStatus.Valid;


}