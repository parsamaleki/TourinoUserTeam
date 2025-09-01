using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Novin.Common.Core.Entities;

namespace Novin.Tourino.Core.Entities.Structure.SiteInformations.CommonQuestions
{
    public class CommonQuestion : SQLThing
    {
        public required string Question { get; set; }
        public required string Answer { get; set; }
    }
}