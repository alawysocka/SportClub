using System.ComponentModel.DataAnnotations;

namespace SportClub.Models.Identity
{
    public class RegisterViewModel
    {
            [Required]
            [EmailAddress]
            [Display(Name = "E-mail")]
            public string Email { get; set; }

            [Required]
            [DataType(DataType.Password)]
            [Display(Name = "Hasło")]
            public string Password { get; set; }

            [Required]
            [DataType(DataType.Password)]
            [Compare("Password", ErrorMessage = "Hasła muszą być takie same.")]
            [Display(Name = "Potwierdź hasło")]
            public string ConfirmPassword { get; set; }
        }
    }
