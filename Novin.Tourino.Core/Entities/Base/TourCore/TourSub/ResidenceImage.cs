using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Novin.Common.Core.Entities;

namespace Novin.Tourino.Core.Entities.Base.TourCore.TourSub
{
    public class ResidenceImage : SQLThing
    {
        public string ImageUrl { get; set; }

        public string? Description { get; set; }

        public Guid ResdenceId { get; set; }
        public Residence Residence { get; set; }
    }
}
