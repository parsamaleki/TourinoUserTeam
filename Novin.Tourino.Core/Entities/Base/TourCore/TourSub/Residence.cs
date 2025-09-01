using Novin.Common.Core.Entities;
using Novin.Tourino.Core.Entities.Base.BaseCommon;
using Novin.Tourino.Core.Entities.Base.TourCore.TourSub;
using System;

namespace Novin.Tourino.Core.Entities.Base.TourCore;

public class Residence : SQLThing , IRateble
{

    public string Name { get; set; }

    public ResidenceType Type { get; set; } 

    public Location Address { get; set; }

    public string Description { get; set; }

    //public Rate ResidenceRate{ get; set; }
    public double AverageRate { get ; set ; }
    public int TotalRates { get; set; }

    public RoomType Room { get; set; }

    public List<ResidenceImage> ResidenceImages { get; set; }

    public Guid ResidenceExtraCostId { get; set; }
    public ExtraCost ResidenceExtraCost { get; set; }
}
