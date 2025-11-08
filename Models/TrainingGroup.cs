using System.ComponentModel.DataAnnotations;

namespace SportClub.Models
{
    public class TrainingGroup
    {
        public int ID { get; set; }

        [Display(Name = "Grupa treningowa")]
        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string Name { get; set; }

        [Display(Name = "Trener")]
        public int CoachID { get; set; }

        [Display(Name = "Trener")]
        public Coach? Coach { get; set; }
        public ICollection<Athlete>? Athletes { get; set; }
    }
}
