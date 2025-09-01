using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Novin.Common.Core.Entities;

namespace Novin.Tourino.Core.Entities.Structure.SiteInformations.AboutSite
{
    public class OtherLink : SQLThing
    {
        public string? Name { get; set; }
        public string? IconUrl { get; set; }
        public required string Url { get; set; }
    }
}