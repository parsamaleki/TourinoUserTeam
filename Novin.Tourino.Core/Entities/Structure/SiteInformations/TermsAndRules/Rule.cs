using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Novin.Common.Core.Entities;

namespace Novin.Tourino.Core.Entities.Structure.SiteInformations.TermsAndRules
{
    public class Rule : SQLThing
    {
        public required string RuleTitle { get; set; }
        public required string RuleBody { get; set; }
    }
}