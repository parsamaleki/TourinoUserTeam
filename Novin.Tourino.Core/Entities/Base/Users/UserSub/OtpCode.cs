using Novin.Common.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Novin.Tourino.Core.Entities.Base.Users.UserSub
{
    public class OtpCode : SQLThing
    {
        public int UserId { get; set; }
        public User User { get; set; }

        public string Code { get; set; }
        public DateTime ExpiryTime { get; set; }
        public bool IsUsed { get; set; } = false;

        public string DeviceInfo { get; set; } 
    }
}