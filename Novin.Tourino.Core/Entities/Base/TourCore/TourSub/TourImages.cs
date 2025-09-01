using Novin.Common.Core.Entities;
using System;

namespace Novin.Tourino.Core.Entities.Base.TourCore;

public class TourImages : SQLThing
{

    public string ImageUrl { get; set; }

    public string? Description { get; set; }

    public int TourId { get; set; }
    public Tour Tour { get; set; }
}