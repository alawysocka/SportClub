
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace SportClub.Models
{
    public class Athlete
    {
        public int ID { get; set; }

        [Display(Name = "Imię")]
        [Required]
        [StringLength(50, MinimumLength = 2)]
        [RegularExpression(@"^[A-Z]+[a-zA-Z]*$")] //First letter in upper case and the rest alphabetical
        public string FirstName { get; set; }

        [Display(Name = "Nazwisko")]
        [Required]
        [StringLength(50, MinimumLength = 2)]
        [RegularExpression(@"^[A-Z]+[a-zA-Z]*$")]
        public string LastName { get; set; }

        [Display(Name = "Data urodzenia")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = false)]
        public DateTime DateOfBirth { get; set; }

        [Display(Name = "Licencja")]
        public string LicenseNumber { get; set; }

        [Display(Name = "E-mail")]
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Display(Name = "Płeć")]
        [Required]
        public string Gender { get; set; }

        [Display(Name = "Grupa treningowa")]
        [Required(ErrorMessage = "Wybierz grupę treningową.")]
        public int TrainingGroupID { get; set; }
        [Display(Name = " Imię i nazwisko")]
        public string FullName
        {
            get
            {
                return LastName + " " + FirstName;
            }
        }



        public TrainingGroup? TrainingGroup { get; set; }
        public ICollection<Presence>? Presences { get; set; }
        public ICollection<Fee>? Fees { get; set; }
        public ICollection<MedicalConsent>? MedicalConsents { get; set; }


    }
}
