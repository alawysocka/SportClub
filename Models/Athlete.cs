
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SportClub.Models
{
    public class Athlete
    {
        public int ID { get; set; }

        [Display(Name = "Imię")]
        [Required]
        [StringLength(50, MinimumLength = 2)]
        [RegularExpression(@"^[A-ZĄĆĘŁŃÓŚŹŻ][a-zA-Ząćęłńóśźż\s-]*$", ErrorMessage = "Imię musi zaczynać się wielką literą i może zawierać tylko litery, spacje i myślniki.")]
        public string FirstName { get; set; }

        [Display(Name = "Nazwisko")]
        [Required]
        [StringLength(50, MinimumLength = 2)]
        [RegularExpression(@"^[A-ZĄĆĘŁŃÓŚŹŻ][a-zA-Ząćęłńóśźż\s-]*$", ErrorMessage = "Nazwisko musi zaczynać się wielką literą i może zawierać tylko litery, spacje i myślniki.")]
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

        [Display(Name = "Kwota składki")]
        [Column(TypeName = "decimal(18, 2)")] 
        [DisplayFormat(DataFormatString = "{0:C0}", ApplyFormatInEditMode = true)]
        public decimal? FeeAmount { get; set; } 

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

        [Display(Name = "Aktywny")]
        public bool IsActive { get; set; } = true;



        public TrainingGroup? TrainingGroup { get; set; }
        public ICollection<Presence>? Presences { get; set; }
        public ICollection<Fee>? Fees { get; set; }
        public ICollection<MedicalConsent>? MedicalConsents { get; set; }


    }
}
