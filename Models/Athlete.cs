
using System;
using System.Collections.Generic;
namespace SportClub.Models
{
    public class Athlete
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string LicenseNumber { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public int TrainingGroupID { get; set; }

        public TrainingGroup TrainingGroup { get; set; }
        public ICollection<Presence> Presences { get; set; }
        public ICollection<Fee> Fees { get; set; }
        public ICollection<MedicalConsent> MedicalConsents { get; set; }


    }
}
