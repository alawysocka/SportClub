using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SportClub.Models;

namespace SportClub.Data
{
    public class SportClubContext : DbContext
    {
        public SportClubContext (DbContextOptions<SportClubContext> options)
            : base(options)
        {
        }

        public DbSet<SportClub.Models.Athlete> Athletes { get; set; } = default!;
        public DbSet<SportClub.Models.Coach> Coaches { get; set; } = default!;
        public DbSet<SportClub.Models.Practice> Practices { get; set; } = default!;
        public DbSet<SportClub.Models.Fee> Fees { get; set; } = default!;
        public DbSet<SportClub.Models.MedicalConsent> MedicalConsents { get; set; } = default!;
        public DbSet<SportClub.Models.Presence> Presences { get; set; } = default!;
        public DbSet<SportClub.Models.User> Users { get; set; } = default!;
        public DbSet<SportClub.Models.TrainingGroup> TrainingGroups { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Athlete>().ToTable("Athlete");
            modelBuilder.Entity<Coach>().ToTable("Coach");
            modelBuilder.Entity<Practice>().ToTable("Practice");
            modelBuilder.Entity<Fee>().ToTable("Fee");
            modelBuilder.Entity<MedicalConsent>().ToTable("MedicalConsent");
            modelBuilder.Entity<Presence>().ToTable("Presence");
            modelBuilder.Entity<User>().ToTable("User");
            modelBuilder.Entity<TrainingGroup>().ToTable("TrainingGroup");

            // Relacja Presence → Athlete (wiele Presence do jednego Athlete)
            modelBuilder.Entity<Presence>()
                .HasOne(p => p.Athlete)
                .WithMany(a => a.Presences)
                .HasForeignKey(p => p.AthleteID)
                .OnDelete(DeleteBehavior.NoAction); 

            // Relacja Presence → Practice (wiele Presence do jednego Practice)
            modelBuilder.Entity<Presence>()
                .HasOne(p => p.Practice)
                .WithMany(pr => pr.Presences)
                .HasForeignKey(p => p.PracticeID)
                .OnDelete(DeleteBehavior.NoAction); 
        }


    }
}
