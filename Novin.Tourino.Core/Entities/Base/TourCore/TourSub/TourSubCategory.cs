using Novin.Common.Core.Entities;
using System;

namespace Novin.Tourino.Core.Entities.Base.TourCore;

public class TourSubCategory : SQLThing
{
    
    public string Name { get; set; }

    public int TourCategoryId { get; set; }
    public TourCategory TourCategory { get; set; }
}