using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SportClub.Models;
using SportClub.Models.Identity;

namespace SportClub.Data
{
    public class SportClubContext : IdentityDbContext<User>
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
        public DbSet<SportClub.Models.TrainingGroup> TrainingGroups { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Athlete>().ToTable("Athlete");
            modelBuilder.Entity<Coach>().ToTable("Coach");
            modelBuilder.Entity<Practice>().ToTable("Practice");
            modelBuilder.Entity<Fee>().ToTable("Fee");
            modelBuilder.Entity<MedicalConsent>().ToTable("MedicalConsent");
            modelBuilder.Entity<Presence>().ToTable("Presence");
            modelBuilder.Entity<TrainingGroup>().ToTable("TrainingGroup");

            //  FILTRY GLOBALNE (SOFT DELETE)
            // Automatycznie filtrujemy wszystkie zapytania, aby pokazywały tylko aktywne rekordy.
            modelBuilder.Entity<Athlete>().HasQueryFilter(a => a.IsActive);
            modelBuilder.Entity<Coach>().HasQueryFilter(c => c.IsActive);
            modelBuilder.Entity<TrainingGroup>().HasQueryFilter(g => g.IsActive);


            //  KONFIGURACJA REGUŁ USUWANIA 

            // Practice -> Presence (Usuń obecności razem z treningiem)
            modelBuilder.Entity<Practice>()
                .HasMany(p => p.Presences)
                .WithOne(pr => pr.Practice)
                .OnDelete(DeleteBehavior.Cascade); 

            // Athlete -> Powiązane dane (ZABROŃ usuwania)
            // Zabezpieczenie przed twardym usunięciem. Nie można usunąć zawodnika, jeśli ma powiązane składki, badania lub obecności.
            modelBuilder.Entity<Athlete>().HasMany(a => a.Fees).WithOne(f => f.Athlete).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Athlete>().HasMany(a => a.MedicalConsents).WithOne(m => m.Athlete).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Athlete>().HasMany(a => a.Presences).WithOne(p => p.Athlete).OnDelete(DeleteBehavior.Restrict);

            // Coach -> Powiązane dane (ZABROŃ usuwania)
            // Nie można usunąć trenera, jeśli prowadzi grupy lub treningi.
            modelBuilder.Entity<Coach>().HasMany(c => c.TrainingGroups).WithOne(g => g.Coach).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Coach>().HasMany(c => c.Practices).WithOne(p => p.Coach).OnDelete(DeleteBehavior.Restrict);

            // TrainingGroup -> Zawodnicy (ZABROŃ usuwania)
            // Nie można usunąć grupy, jeśli są w niej zawodnicy 
            modelBuilder.Entity<TrainingGroup>().HasMany(g => g.Athletes).WithOne(a => a.TrainingGroup).OnDelete(DeleteBehavior.Restrict);
        }


    }
}
