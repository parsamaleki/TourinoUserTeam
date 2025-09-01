using Novin.Common.Core.Entities;
using System;

namespace Novin.Tourino.Core.Entities.Base.TourCore;

public class TourService : SQLThing
{

    public string Title { get; set; }

    public string Description { get; set; }

    public decimal Cost { get; set; }

    public Guid TourId { get; set; }
    public Tour Tour { get; set; }

}
