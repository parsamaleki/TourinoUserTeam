using System;
using Novin.Common.Core.Entities;
using Novin.Common.Core.Interfaces;
namespace Novin.Tourino.Core.Entities.Base.TourCore;

public class TourCategory : SQLThing 
{

    public string Name { get; set; }
       
    public Guid TourId { get; set; }
    public Tour Tour { get; set; }

    public List<TourSubCategory> SubCategories { get; set; } = new();


}