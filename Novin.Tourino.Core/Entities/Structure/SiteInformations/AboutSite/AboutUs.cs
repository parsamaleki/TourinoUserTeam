using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Novin.Common.Core.Entities;

namespace Novin.Tourino.Core.Entities.Structure.SiteInformations.AboutSite
{
    public class AboutUs : SQLThing
    {
        public required string Title { get; set; }
        public string? Body { get; set; }
        public int SiteInformationId { get; set; }
        public required SiteInformation SiteInformation { get; set; }
    }
}