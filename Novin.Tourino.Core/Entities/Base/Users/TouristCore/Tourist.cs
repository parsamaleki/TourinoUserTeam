using System;
using Novin.Tourino.Core.Entities.Base.BaseCommon;
using Novin.Tourino.Core.Entities.Base.Payment.TransactionCore;
using Novin.Tourino.Core.Entities.Base.TourCore;
using Novin.Tourino.Core.Entities.Base.Users.TourLeaderCore;
namespace Novin.Tourino.Core.Entities.Base.Users.TouristCore;

public class Tourist : User
{
    public List<Reservation> TouristReservations { get; set; } = new List<Reservation>();
    public List<Transaction> Transactions { get; set; } = new List<Transaction>();
    public List<UserFollow<Tourist, TourLeader>>? FollowingLeaders { get; set; }
    public List<Achievement<Tourist>>? TouristAchievements { get; set; } 
}
