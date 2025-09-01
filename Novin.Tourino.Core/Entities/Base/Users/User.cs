using System;
using Novin.Common.Core.Entities;
using Novin.Tourino.Core.Entities.Base.BaseCommon;
using Novin.Tourino.Core.Entities.Base.TourCore;
using Novin.Tourino.Core.Entities.Base.Users.UserSub;

namespace Novin.Tourino.Core.Entities.Base.Users;

public abstract class User : SQLThing , IRateble
{
    public string UserName { get; set; }
    public int Phone { get; set; }
    public string Email { get; set; }
    public int? ProfileId { get; set; }
    public Profile Profile { get; set; }
    public  double AverageRate { get; set; }
    public  int TotalRates { get; set; }
    public List<OtpCode> OtpCodes { get; set; } = new List<OtpCode>();
}
