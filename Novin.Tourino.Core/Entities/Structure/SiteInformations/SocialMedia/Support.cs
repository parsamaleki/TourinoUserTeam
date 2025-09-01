using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Novin.Common.Core.Entities;

namespace Novin.Tourino.Core.Entities.Structure.SiteInformations.SocialMedia
{
    public class Support : SQLThing
    {
        public string? SupportName { get; set; }
        public string? SupportDescription { get; set; }
        public decimal SupportPhone { get; set; }
    }
}