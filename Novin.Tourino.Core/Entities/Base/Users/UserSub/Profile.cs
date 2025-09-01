using System;
using Novin.Common.Core.Entities;
namespace Novin.Tourino.Core.Entities.Base.Users;

public class Profile : SQLThing
{
    public Guid UserId { get; set; }
    public User User { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int? NationalNumber { get; set; }
    public string Avatar { get; set; } 
    public DateTime BirthDate { get; set; }
    public Gender Gender { get; set; }
    public string? Address { get; set; }
    public ExperienceLevel UserExperience { get; set; }
    public int Age
    {
        get { return DateTime.Now.Year - BirthDate.Year; }

    }
}
