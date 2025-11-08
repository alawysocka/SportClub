using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportClub.Models
{
    public class MedicalConsent
    {
        public int ID { get; set; }

        [Display(Name = "Data ważności")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Proszę podać datę ważności.")]
        public DateTime? ValidityDate { get; set; }

        [Display(Name = "Data wpisu")]
        [DataType(DataType.Date)]
        public DateTime EntryDate { get; set; } = DateTime.Now;

        [Display(Name = "Zawodnik")]
        [Required(ErrorMessage = "Proszę wybrać zawodnika.")]
        public int AthleteID { get; set; }
        [Display(Name = "Zawodnik")]
        public Athlete? Athlete { get; set; }

        [Display(Name = "Skan")]
        public string? ScanFilePath { get; set; } 
    }
}