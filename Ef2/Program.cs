namespace Ef2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new EventHubDbContext();
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();

            var organizer = new Organizer
            {
                Name = "Eng. Ahmedshaker",
                CompanyName = "Nile Events",
                IsVerified = true,
                Profile = new OrganizerProfile
                {
                    Bio = "We organize tech meetups.",
                    WebsiteUrl = "route",
                },
                Events =
    {
        new Event
        {
            Title = "EF Core Workshop",
            Description = "Hands-on EF Core relationships.",
            StartDate = DateTime.Today.AddDays(10),
            MaxAttendees = 50
        }
    }
            };

            var attendee = new Attendee
            {
                FullName = "Abdallah atef",
                Email = "abdallah@example.com",
                Street = "12 nile St",
                City = "Suez",
                Country = "Egypt",
                PostalCode = "43511",
                Badge = new Badge { BadgeNumber = 1001, IssuedAt = DateTime.UtcNow, Tier = BadgeTier.VIP }
            };

            db.AddRange(organizer, attendee);
            db.SaveChanges();


        }
    }
}
