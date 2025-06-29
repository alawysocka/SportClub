using System.ComponentModel.DataAnnotations;

namespace SportClub.Models
{
    public class MedicalConsent
    {
        public int ID { get; set; }

        [Display(Name = "Data ważności")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ValidityDate { get; set; }

        [Display(Name = "Data wpisu")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime EntryDate { get; set; } = DateTime.Now;

        [Display(Name = "Skan")]
        public byte[] Scan { get; set; }

        [Display(Name = "Zawodnik")]
        public int AthleteID { get; set; }


        public Athlete Athelete { get; set; }
    }
}
