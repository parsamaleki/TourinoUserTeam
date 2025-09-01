using Novin.Common.Core.Entities;
using System;

namespace Novin.Tourino.Core.Entities.Base.TourCore;

public class DailyPlan : SQLThing
{


    public int DayNumber { get; set; }


    public string Title { get; set; }


    public string Activities { get; set; }


    public DateTime? Date { get; set; }

    public int TravePlanlId { get; set; }
    public TravelPlan TravelPlan { get; set; }

}
