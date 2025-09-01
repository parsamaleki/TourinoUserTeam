using System;
using Novin.Common.Core.Entities;
using Novin.Tourino.Core.Entities.Base.Users.TouristCore;
using Novin.Tourino.Core.Entities.Base.Users.TourLeaderCore;
using Novin.Tourino.Core.Entities.Base.Users.UserSub;
namespace Novin.Tourino.Core.Entities.Base.Users;

public class Achievement<TUser> : SQLThing
    where TUser : User
{
    public string Title { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public AchievementType Type { get; set; }
    public int UserId { get; set; }
    public TUser User { get; set; }
}
