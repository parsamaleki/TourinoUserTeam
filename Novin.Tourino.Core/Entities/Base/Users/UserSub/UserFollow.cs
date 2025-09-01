using Novin.Common.Core.Entities;
using System;

namespace Novin.Tourino.Core.Entities.Base.Users;

public class UserFollow<TFollower, TFollowee> : SQLThing
    where TFollower : User
{
    public int FollowerId { get; set; }
    public TFollower Follower { get; set; }
    public int FolloweeId { get; set; }
    public TFollowee Followee { get; set; }
    public DateTime FollowedAt { get; set; } = DateTime.UtcNow;
}