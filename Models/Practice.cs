using System.ComponentModel.DataAnnotations;

namespace SportClub.Models
{
    public class Practice
    {
        public int ID { get; set; }

        [Display(Name = "Tytuł")]
        [StringLength(100)]
        public string Title { get; set; } = "Trening ogólny";

        [Display(Name = "Data treningu")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime PracticeDate { get; set; } = DateTime.Now;

        [Display(Name = "Trener")]
        public int CoachID { get; set; }


        public Coach Coach { get; set; }
        public ICollection<Presence> Presences { get; set; }
    }
}
