using Novin.Tourino.Core.Entities.Base.BaseCommon;
using Novin.Tourino.Core.Entities.Base.TourCore;
using Novin.Tourino.Core.Entities.Base.Users.TouristCore;
using System;

namespace Novin.Tourino.Core.Entities.Base.Users.TourLeaderCore;

public class TourLeader : User
{

    public List<Tour> Tours { get; set; }

    public List<UserFollow<Tourist, TourLeader>> Followers { get; set; } = new List<UserFollow<Tourist, TourLeader>>();

    public List<Achievement<TourLeader>>? TourLeaderAchievements { get; set; } 

}
