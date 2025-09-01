using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Novin.Common.Core.Entities;

namespace Novin.Tourino.Core.Entities.Structure.SiteInformations.SocialMedia
{
    public class Media : SQLThing
    {
        public required string MediaName { get; set; }
        public required string MediaIconUrl { get; set; }
        public required string MediaUrl { get; set; }
    }
}