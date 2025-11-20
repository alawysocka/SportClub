using SportClub.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportClub.Models
{
    public class Coach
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

        [Display(Name = "Numer telefonu")]
        [RegularExpression(@"^\+\d{2}\s\d{3}\s\d{3}\s\d{3}$",
            ErrorMessage = "Numer telefonu musi być w formacie +00 000 000 000.")]
        [Required]
        public string PhoneNumber { get; set; }

        [Display(Name = "E-mail")]
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string? UserId { get; set; }
        [Display(Name =" Imię i nazwisko")]
        public string FullName
        {
            get
            {
                return LastName + " " + FirstName;
            }
        }

        [Display(Name = "Aktywny")]
        public bool IsActive { get; set; } = true;

        public ICollection<TrainingGroup>? TrainingGroups { get; set; }
        public ICollection<Practice>? Practices { get; set; }
        public User? User { get; set; }
    }
}
