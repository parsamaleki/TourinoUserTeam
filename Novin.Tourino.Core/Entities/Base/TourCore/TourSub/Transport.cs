using Novin.Common.Core.Entities;
using System;

namespace Novin.Tourino.Core.Entities.Base.TourCore;

public class Transport : SQLThing
{

    public Vehicles VehiclesType { get; set; } 

    public string Provider { get; set; }

    public string Details { get; set; }

    public Guid TourId { get; set; }
    public Tour Tour { get; set; }

}
