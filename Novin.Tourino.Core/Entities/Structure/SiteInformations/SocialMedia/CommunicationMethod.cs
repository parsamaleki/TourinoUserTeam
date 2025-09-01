using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Novin.Common.Core.Entities;

namespace Novin.Tourino.Core.Entities.Structure.SiteInformations.SocialMedia
{
    public class CommunicationMethod : SQLThing
    {
        public required string Name { get; set; }
        public required string Value { get; set; }
    }
}