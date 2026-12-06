using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ef2
{
    public class EventHubDbContext :DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=Eventhub;Trusted_Connection=true;TrustServerCertificate=true");

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Organizer & Attendee => Data Annotations only (nothing here for them)

            #region OrganizerProfile => Fluent API inside OnModelCreating
            modelBuilder.Entity<OrganizerProfile>()
                .ToTable("OrganizerProfiles");

            modelBuilder.Entity<OrganizerProfile>()
                .HasKey(P => P.Id);

            modelBuilder.Entity<OrganizerProfile>()
                .Property(P => P.Bio)
                .IsRequired()
                .HasMaxLength(500);

            modelBuilder.Entity<OrganizerProfile>()
                .Property(P => P.WebsiteUrl)
                .HasMaxLength(300);

            modelBuilder.Entity<OrganizerProfile>()
                .Property(P => P.LogoUrl)
                .HasMaxLength(300);

            // One To One : Organizer (Principal) <-> OrganizerProfile (Dependent)
            modelBuilder.Entity<OrganizerProfile>()
                .HasOne(P => P.Organizer)
                .WithOne(O => O.Profile)
                .HasForeignKey<OrganizerProfile>(P => P.OrganizerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
            #endregion

            // Event & Badge => Fluent API in Configuration Classes
            modelBuilder.ApplyConfiguration(new EventConfiguration());
            modelBuilder.ApplyConfiguration(new BadgeConfiguration());

            
        }
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Badge> Badges { get; set; }



    }
}
