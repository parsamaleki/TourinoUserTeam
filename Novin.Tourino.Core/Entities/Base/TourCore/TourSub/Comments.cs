using System;
using Novin.Common.Core.Entities;
using Novin.Tourino.Core.Entities.Base.Users.TouristCore;
namespace Novin.Tourino.Core.Entities.Base.TourCore;

public class Comments : SQLThing
{


    public string Content { get; set; }


    public DateTime CreatedAt { get; set; } = DateTime.Now;


    //public Rate CommentRating { get; set; }

    public bool IsApproved { get; set; } = false;

    public int TourId { get; set; }
    public Tour Tour { get; set; }

    public int TouristId { get; set; }
    public Tourist Tourist { get; set; }
}
