using System;
using Novin.Common.Core.Entities;
namespace Novin.Tourino.Core.Entities.Base.TourCore;

public class TravelPlan : SQLThing
{


    public string Title { get; set; }


    public string? Description { get; set; }


    public DateTime CreatedAt { get; set; } = DateTime.Now;


    public int TourId { get; set; }
    public Tour Tour { get; set; }

    public List<DailyPlan> DailyPlans { get; set; } 

}
