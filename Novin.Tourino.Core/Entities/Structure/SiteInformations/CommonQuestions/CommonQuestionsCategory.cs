using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Novin.Common.Core.Entities;

namespace Novin.Tourino.Core.Entities.Structure.SiteInformations.CommonQuestions
{
    public class CommonQuestionsCategory : SQLThing
    {
        public required string CategoryName { get; set; }
        public List<CommonQuestion>? CommonQuestions { get; set; }
    }
}