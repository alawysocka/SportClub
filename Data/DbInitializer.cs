using Microsoft.CodeAnalysis.Elfie.Diagnostics;
using Microsoft.EntityFrameworkCore;
using SportClub.Models;
using System;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using SportClub.Models.Identity;


namespace SportClub.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles = { "Coach", "Manager" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // dodanie domyślnego managera
            var userManager = serviceProvider.GetRequiredService<UserManager<User>>();
            string managerEmail = "admin@sportclub.com";
            string managerPassword = "Test123!";

            var existingUser = await userManager.FindByEmailAsync(managerEmail);
            if (existingUser == null)
            {
                var newUser = new User { UserName = managerEmail, Email = managerEmail, EmailConfirmed = true };
                var result = await userManager.CreateAsync(newUser, managerPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(newUser, "Manager");
                }
            }

            using (var context = new SportClubContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<SportClubContext>>()))
            {

                if (await context.Athletes.IgnoreQueryFilters().AnyAsync())
                {
                    return; 
                }


                var coaches = new Coach[]
                                {
                    new Coach{FirstName = "Michał", LastName = "Nowak", PhoneNumber = "+48 375 268 157", Email = "michal.nowak@sportclub.com", IsActive = true},
                    new Coach{FirstName = "Dominik", LastName = "Mazur", PhoneNumber = "+48 735 123 275", Email = "dominik.mazur@sportclub.com", IsActive = true},
                    new Coach{FirstName = "Renata", LastName = "Kuchczyńska", PhoneNumber = "+48 234 643 452", Email = "renata.kuchczynska@sportclub.com", IsActive = true}
                };

                foreach (Coach c in coaches)
                {

                    if (!context.Coaches.Any(x => x.Email == c.Email))
                    {
                        context.Coaches.Add(c);
                    }
                }
                context.SaveChanges();

                var trainingGroups = new TrainingGroup[]
                                {
                    new TrainingGroup{Name = "Sprinty", CoachID = coaches[1].ID, IsActive = true}, 
                    new TrainingGroup{Name = "Skoki", CoachID = coaches[0].ID, IsActive = true}, 
                    new TrainingGroup{Name = "Biegi długie", CoachID = coaches[2].ID, IsActive = true} 
                };
                foreach (TrainingGroup t in trainingGroups)
                {

                    if (!context.TrainingGroups.Any(x => x.Name == t.Name && x.CoachID == t.CoachID))
                        context.TrainingGroups.Add(t);
                }
                context.SaveChanges();


                var athletes = new Athlete[]
                 {
                    new Athlete{FirstName = "Anna", LastName = "Kowalska", DateOfBirth = new DateTime(2005, 3, 15), LicenseNumber = "Z/3508/17",
                        Email = "anna.kowalska@example.com", Gender = "Kobieta", TrainingGroupID = trainingGroups[0].ID, IsActive = true, FeeAmount = 50.00m},
                    new Athlete{FirstName = "Zuzanna", LastName = "Nowakowska", DateOfBirth = new DateTime(2003, 5, 11), LicenseNumber = "Z/3092/15",
                        Email = "zuzanna.nowakowska@example.com", Gender = "Kobieta", TrainingGroupID = trainingGroups[0].ID, IsActive = true, FeeAmount = 50.00m},
                    new Athlete{FirstName = "Karol", LastName = "Niski", DateOfBirth = new DateTime(2002, 12, 4), LicenseNumber = "Z/7463/17",
                        Email = "karol.niski@example.com", Gender = "Mężczyzna", TrainingGroupID = trainingGroups[0].ID, IsActive = true}, 
                    new Athlete{FirstName = "Piotr", LastName = "Piotrowski", DateOfBirth = new DateTime(2007, 11, 23), LicenseNumber = "Z/3685/12",
                        Email = "piotr.piotrowski@example.com", Gender = "Mężczyzna", TrainingGroupID = trainingGroups[1].ID, IsActive = true},
                    new Athlete{FirstName = "Zofia", LastName = "Olszewska", DateOfBirth = new DateTime(2006, 10, 17), LicenseNumber = "Z/1479/20",
                        Email = "zofia.olszewska@example.com", Gender = "Kobieta", TrainingGroupID = trainingGroups[1].ID, IsActive = true, FeeAmount = 50.00m},
                    new Athlete{FirstName = "Tomasz", LastName = "Koszyński", DateOfBirth = new DateTime(2005, 6, 24), LicenseNumber = "Z/1367/21",
                        Email = "tomasz.koszyński@example.com", Gender = "Mężczyzna", TrainingGroupID = trainingGroups[1].ID, IsActive = true},
                    new Athlete{FirstName = "Anna", LastName = "Koczewska", DateOfBirth = new DateTime(2006, 1, 11), LicenseNumber = "Z/3578/18",
                        Email = "anna.koczewska@example.com", Gender = "Kobieta", TrainingGroupID = trainingGroups[1].ID, IsActive = true, FeeAmount = 50.00m},
                    new Athlete{FirstName = "Mateusz", LastName = "Potop", DateOfBirth = new DateTime(2005, 9, 18), LicenseNumber = "Z/2547/19",
                        Email = "mateusz.potop@example.com", Gender = "Mężczyzna", TrainingGroupID = trainingGroups[1].ID, IsActive = true, FeeAmount = 50.00m},
                    new Athlete{FirstName = "Katarzyna", LastName = "Stokowska", DateOfBirth = new DateTime(2007, 7, 15), LicenseNumber = "Z/3685/16",
                        Email = "katarzyna.stokowska@example.com", Gender = "Kobieta", TrainingGroupID = trainingGroups[2].ID, IsActive = true, FeeAmount = 50.00m},
                    new Athlete{FirstName = "Mariusz", LastName = "Dobry", DateOfBirth = new DateTime(2005, 3, 4), LicenseNumber = "Z/1478/19",
                        Email = "mariusz.dobry@example.com", Gender = "Mężczyzna", TrainingGroupID = trainingGroups[2].ID, IsActive = true},
                    new Athlete{FirstName = "Adrianna", LastName = "Zapała", DateOfBirth = new DateTime(2003, 9, 22), LicenseNumber = "Z/2646/17",
                        Email = "adrianna.zapała@example.com", Gender = "Kobieta", TrainingGroupID = trainingGroups[2].ID, IsActive = true, FeeAmount = 40.00m},
                    new Athlete{FirstName = "Aleksandra", LastName = "Kowal", DateOfBirth = new DateTime(2005, 7, 8), LicenseNumber = "Z/9658/20",
                        Email = "aleksandra.kowal@example.com", Gender = "Kobieta", TrainingGroupID = trainingGroups[2].ID, IsActive = true, FeeAmount = 50.00m},
                 };

                foreach (Athlete a in athletes)
                {
                    if (!context.Athletes.Any(x => x.LicenseNumber == a.LicenseNumber))
                        context.Athletes.Add(a);
                }
                context.SaveChanges();


                var practices = new Practice[]
                {
                new Practice{Title = "Trening szybkości", PracticeDate = new DateTime(2025, 6, 21),
                    CoachID = coaches.Single(c => c.LastName == "Mazur").ID},
                new Practice{Title = "Trening skoczności", PracticeDate = new DateTime(2025, 6, 21),
                    CoachID = coaches.Single(c => c.LastName == "Nowak").ID},
                new Practice{Title = "Trening wytrzymałości", PracticeDate = new DateTime(2025, 6, 21),
                    CoachID = coaches.Single(c => c.LastName == "Kuchczyńska").ID},
                new Practice{Title = "Trening szybkości", PracticeDate = new DateTime(2025, 6, 23),
                    CoachID = coaches.Single(c => c.LastName == "Kuchczyńska").ID},
                new Practice{Title = "Siła biegowa", PracticeDate = new DateTime(2025, 6, 23),
                    CoachID = coaches.Single(c => c.LastName == "Mazur").ID},
                new Practice{Title = "Siła", PracticeDate = new DateTime(2025, 6, 25),
                    CoachID = coaches.Single(c => c.LastName == "Mazur").ID},
                new Practice{Title = "Technika biegu", PracticeDate = new DateTime(2025, 6, 28),
                    CoachID = coaches.Single(c => c.LastName == "Mazur").ID},
                new Practice{Title = "Technika", PracticeDate = new DateTime(2025, 6, 23),
                    CoachID = coaches.Single(c => c.LastName == "Nowak").ID},
                new Practice{Title = "Wybieganie", PracticeDate = new DateTime(2025, 6, 25),
                    CoachID = coaches.Single(c => c.LastName == "Kuchczyńska").ID},
                new Practice{Title = "Siła", PracticeDate = new DateTime(2025, 6, 25),
                    CoachID = coaches.Single(c => c.LastName == "Nowak").ID},
                new Practice{Title = "Trening szybkości", PracticeDate = new DateTime(2025, 6, 30),
                    CoachID = coaches.Single(c => c.LastName == "Mazur").ID},
                new Practice{Title = "Trening skoczności", PracticeDate = new DateTime(2025, 6, 28),
                    CoachID = coaches.Single(c => c.LastName == "Nowak").ID},
                new Practice{Title = "Trening wytrzymałości", PracticeDate = new DateTime(2025, 6, 28),
                    CoachID = coaches.Single(c => c.LastName == "Kuchczyńska").ID},
                new Practice{Title = "Trening szybkości", PracticeDate = new DateTime(2025, 6, 29),
                    CoachID = coaches.Single(c => c.LastName == "Kuchczyńska").ID},
                new Practice{Title = "Siła biegowa", PracticeDate = new DateTime(2025, 7, 1),
                    CoachID = coaches.Single(c => c.LastName == "Mazur").ID},
                new Practice{Title = "Siła", PracticeDate = new DateTime(2025, 7, 3),
                    CoachID = coaches.Single(c => c.LastName == "Mazur").ID},
                new Practice{Title = "Technika biegu", PracticeDate = new DateTime(2025, 7, 6),
                    CoachID = coaches.Single(c => c.LastName == "Mazur").ID},
                new Practice{Title = "Technika", PracticeDate = new DateTime(2025, 7, 1),
                    CoachID = coaches.Single(c => c.LastName == "Nowak").ID},
                new Practice{Title = "Wybieganie", PracticeDate = new DateTime(2025, 6, 30),
                    CoachID = coaches.Single(c => c.LastName == "Kuchczyńska").ID},
                new Practice{Title = "Siła", PracticeDate = new DateTime(2025, 7, 3),
                    CoachID = coaches.Single(c => c.LastName == "Nowak").ID},
                };
                foreach (Practice p in practices)
                {

                    if (!context.Practices.Any(x =>
                    x.Title == p.Title &&
                    x.PracticeDate == p.PracticeDate &&
                    x.CoachID == p.CoachID))
                    {
                        context.Practices.Add(p);
                    }
                }
                context.SaveChanges();



                var presences = new Presence[]
                {
                new Presence{Present = true, AthleteID = athletes.Single(a => a.LastName == "Kowalska").ID,
                    PracticeID = practices.Single(p => (p.PracticeDate == new DateTime(2025, 6, 21) && p.CoachID == coaches.Single(c => c.LastName == "Mazur").ID)).ID },
                };
                foreach (Presence p in presences)
                {
                    var presenceInDataBase = context.Presences.Where(
                        s =>
                                s.Athlete.ID == p.AthleteID &&
                                s.Practice.ID == p.PracticeID).SingleOrDefault();
                    if (presenceInDataBase == null)
                    {
                        context.Presences.Add(p);
                    }
                }
                context.SaveChanges();

                var fees = new Fee[]
{
                    new Fee{AthleteID = 1, Month = new DateTime(2025, 4, 1), Status = true, DateOfPayment = new DateTime(2025, 4, 12), Amount = 50},
                    new Fee{AthleteID = 1, Month = new DateTime(2025, 5, 1), Status = true, DateOfPayment = new DateTime(2025, 5, 12), Amount = 50},
                    new Fee{AthleteID = 1, Month = new DateTime(2025, 6, 1), Status = false},
                    new Fee{AthleteID = 1, Month = new DateTime(2025, 7, 1), Status = true, DateOfPayment = new DateTime(2025, 7, 12), Amount = 50},
                    new Fee{AthleteID = 2, Month = new DateTime(2025, 4, 1), Status = true, DateOfPayment = new DateTime(2025, 4, 12), Amount = 50},
                    new Fee{AthleteID = 2, Month = new DateTime(2025, 5, 1), Status = true, DateOfPayment = new DateTime(2025, 5, 12), Amount = 50},
                    new Fee{AthleteID = 2, Month = new DateTime(2025, 6, 1), Status = true, DateOfPayment = new DateTime(2025, 6, 12), Amount = 50},
                    new Fee{AthleteID = 2, Month = new DateTime(2025, 7, 1), Status = true, DateOfPayment = new DateTime(2025, 7, 12), Amount = 50},
                    new Fee{AthleteID = 3, Month = new DateTime(2025, 4, 1), Status = true, DateOfPayment = new DateTime(2025, 4, 12), Amount = 50},
                    new Fee{AthleteID = 3, Month = new DateTime(2025, 5, 1), Status = false },
                    new Fee{AthleteID = 3, Month = new DateTime(2025, 6, 1), Status = true, DateOfPayment = new DateTime(2025, 6, 12), Amount = 50},
                    new Fee{AthleteID = 3, Month = new DateTime(2025, 7, 1), Status = true, DateOfPayment = new DateTime(2025, 7, 12), Amount = 50},
                    new Fee{AthleteID = 4, Month = new DateTime(2025, 4, 1), Status = true, DateOfPayment = new DateTime(2025, 4, 12), Amount = 50},
                    new Fee{AthleteID = 4, Month = new DateTime(2025, 5, 1), Status = true, DateOfPayment = new DateTime(2025, 5, 12), Amount = 50},
                    new Fee{AthleteID = 4, Month = new DateTime(2025, 6, 1), Status = true, DateOfPayment = new DateTime(2025, 6, 12), Amount = 50},
                    new Fee{AthleteID = 4, Month = new DateTime(2025, 7, 1), Status = true, DateOfPayment = new DateTime(2025, 7, 12), Amount = 50},
                    new Fee{AthleteID = 5, Month = new DateTime(2025, 4, 1), Status = true, DateOfPayment = new DateTime(2025, 4, 12), Amount = 50},
                    new Fee{AthleteID = 5, Month = new DateTime(2025, 5, 1), Status = true, DateOfPayment = new DateTime(2025, 5, 12), Amount = 50},
                    new Fee{AthleteID = 5, Month = new DateTime(2025, 6, 1), Status = true, DateOfPayment = new DateTime(2025, 6, 12), Amount = 50},
                    new Fee{AthleteID = 5, Month = new DateTime(2025, 7, 1), Status = true, DateOfPayment = new DateTime(2025, 7, 12), Amount = 50},
                    new Fee{AthleteID = 6, Month = new DateTime(2025, 4, 1), Status = false},
                    new Fee{AthleteID = 6, Month = new DateTime(2025, 5, 1), Status = true, DateOfPayment = new DateTime(2025, 5, 12), Amount = 50},
                    new Fee{AthleteID = 6, Month = new DateTime(2025, 6, 1), Status = true, DateOfPayment = new DateTime(2025, 6, 12), Amount = 50},
                    new Fee{AthleteID = 6, Month = new DateTime(2025, 7, 1), Status = true, DateOfPayment = new DateTime(2025, 7, 12), Amount = 50},
                    new Fee{AthleteID = 7, Month = new DateTime(2025, 4, 1), Status = true, DateOfPayment = new DateTime(2025, 4, 12), Amount = 50},
                    new Fee{AthleteID = 7, Month = new DateTime(2025, 5, 1), Status = true, DateOfPayment = new DateTime(2025, 5, 12), Amount = 50},
                    new Fee{AthleteID = 7, Month = new DateTime(2025, 6, 1), Status = true, DateOfPayment = new DateTime(2025, 6, 12), Amount = 50},
                    new Fee{AthleteID = 7, Month = new DateTime(2025, 7, 1), Status = true, DateOfPayment = new DateTime(2025, 7, 12), Amount = 50},
                    new Fee{AthleteID = 8, Month = new DateTime(2025, 4, 1), Status = false},
                    new Fee{AthleteID = 8, Month = new DateTime(2025, 5, 1), Status = true, DateOfPayment = new DateTime(2025, 5, 12), Amount = 50},
                    new Fee{AthleteID = 8, Month = new DateTime(2025, 6, 1), Status = true, DateOfPayment = new DateTime(2025, 6, 12), Amount = 50},
                    new Fee{AthleteID = 8, Month = new DateTime(2025, 7, 1), Status = true, DateOfPayment = new DateTime(2025, 7, 12), Amount = 50},
                    new Fee{AthleteID = 9, Month = new DateTime(2025, 4, 1), Status = true, DateOfPayment = new DateTime(2025, 4, 12), Amount = 50},
                    new Fee{AthleteID = 9, Month = new DateTime(2025, 5, 1), Status = true, DateOfPayment = new DateTime(2025, 5, 12), Amount = 50},
                    new Fee{AthleteID = 9, Month = new DateTime(2025, 6, 1), Status = true, DateOfPayment = new DateTime(2025, 6, 12), Amount = 50},
                    new Fee{AthleteID = 9, Month = new DateTime(2025, 7, 1), Status = false},
                    new Fee{AthleteID = 10, Month = new DateTime(2025, 4, 1), Status = true, DateOfPayment = new DateTime(2025, 4, 12), Amount = 50},
                    new Fee{AthleteID = 10, Month = new DateTime(2025, 5, 1), Status = true, DateOfPayment = new DateTime(2025, 5, 12), Amount = 50},
                    new Fee{AthleteID = 10, Month = new DateTime(2025, 6, 1), Status = true, DateOfPayment = new DateTime(2025, 6, 12), Amount = 50},
                    new Fee{AthleteID = 10, Month = new DateTime(2025, 7, 1), Status = true, DateOfPayment = new DateTime(2025, 7, 12), Amount = 50},
                    new Fee{AthleteID = 11, Month = new DateTime(2025, 4, 1), Status = true, DateOfPayment = new DateTime(2025, 4, 12), Amount = 50},
                    new Fee{AthleteID = 11, Month = new DateTime(2025, 5, 1), Status = true, DateOfPayment = new DateTime(2025, 5, 12), Amount = 50},
                    new Fee{AthleteID = 11, Month = new DateTime(2025, 6, 1), Status = true, DateOfPayment = new DateTime(2025, 6, 12), Amount = 50},
                    new Fee{AthleteID = 11, Month = new DateTime(2025, 7, 1), Status = true, DateOfPayment = new DateTime(2025, 7, 12), Amount = 50},
                    new Fee{AthleteID = 12, Month = new DateTime(2025, 4, 1), Status = false},
                    new Fee{AthleteID = 12, Month = new DateTime(2025, 5, 1), Status = true, DateOfPayment = new DateTime(2025, 5, 12), Amount = 50},
                    new Fee{AthleteID = 12, Month = new DateTime(2025, 6, 1), Status = true, DateOfPayment = new DateTime(2025, 6, 12), Amount = 50},
                    new Fee{AthleteID = 12, Month = new DateTime(2025, 7, 1), Status = true, DateOfPayment = new DateTime(2025, 7, 12), Amount = 50},
};
                foreach (Fee f in fees)
                {
                    if (!context.Athletes.Any(a => a.ID == f.AthleteID))
                        continue;

                    bool exists = context.Fees.Any(x =>
                        x.AthleteID == f.AthleteID &&
                        x.Month.Year == f.Month.Year &&
                        x.Month.Month == f.Month.Month);
                    if (!exists)
                    {
                        context.Fees.Add(f);
                    }
                }
                context.SaveChanges();


            }


        }
    }
}
