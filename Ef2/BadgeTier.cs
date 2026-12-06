using System;
using System.Collections.Generic;
using System.Text;

namespace Ef2
{
    public enum BadgeTier
    {
        Standard = 0,
        VIP = 1
    }
    public class Badge
    {
        public int Id { get; set; }
        public int BadgeNumber { get; set; }
        public DateTime IssuedAt { get; set; }
        public BadgeTier Tier { get; set; }

        public int AttendeeId { get; set; }
        public Attendee ? Attendee { get; set; } 
    }
}
