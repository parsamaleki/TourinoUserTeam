using System;
using Novin.Common.Core.Entities;
using Novin.Tourino.Core.Entities.Base.BaseCommon;

using Novin.Tourino.Core.Entities.Base.Users.TouristCore;
using Novin.Tourino.Core.Entities.Base.Users.TourLeaderCore;


namespace Novin.Tourino.Core.Entities.Base.TourCore;

public class Tour : SQLThing, IRateble
{


    public string TourName { get; set; }

    public List<Reservation> TourReservations { get; set; } = new List<Reservation>();

    public TourLeader TourOwner { get; set; }


    public List<TourService> Services { get; set; } = new List<TourService>();


    public Money TourPrice { get; set; }


    public ExperienceLevel TourExperienceLevel { get; set; }


    public DateTime StartDate { get; set; }
    public DateTime ReturnDate { get; set; }

    public int TourResidenceId { get; set; }
    public Residence TourResidence { get; set; }


    public int TransportationId { get; set; }
    public Transport Transportation { get; set; }


    public string TermsAndConditions { get; set; }

    public List<Comments> TourComments { get; set; } = new List<Comments>();

    //public List<Rate> Rate { get; set; }
    public double AverageRate { get ; set; }
    public int TotalRates { get ; set ; }

    public int TravelPlanId { get; set; }
    public TravelPlan TravelPlan { get; set; }


    public string RequiredItems { get; set; }


    public Location origin { get; set; }
    public Location destination { get; set; }


    public Guid SubCategoryId { get; set; }
    public TourSubCategory SubCategory { get; set; }


    public int MinAge { get; set; }
    public int MaxAge { get; set; }


    public string DurationInDays { get; set; }

    public int MinTourists { get; set; }
    public int MaxTourists { get; set; }


    public List<TourImages> Images { get; set; }= new List<TourImages>();

}
