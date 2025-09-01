using Novin.Tourino.Core.Entities.Base.BaseCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Novin.Tourino.Core.Entities.Base.TourCore.TourSub
{
    public class ExtraCost : SqlThing
    {
        public Money Cost { get; set; }
        public int ExtraPersonCount { get; set; }
        public Guid ResidenceId { get; set; }
        public Residence Residence { get; set; }
    }
}
