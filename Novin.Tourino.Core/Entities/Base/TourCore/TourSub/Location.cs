using Novin.Common.Core.Entities;
using System;

namespace Novin.Tourino.Core.Entities.Base.TourCore;

public class Location : SQLThing
{
    public string Country { get; set; }
    public string City { get; set; }
    public string Address { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}