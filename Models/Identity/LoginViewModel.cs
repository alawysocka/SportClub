using System.ComponentModel.DataAnnotations;

namespace SportClub.Models.Identity

{
    public class LoginViewModel
    {
    [Required]
    [EmailAddress]
    [Display(Name = "E-mail")]
    public string Email { get; set; }

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Hasło")]
    public string Password { get; set; }


}
}
