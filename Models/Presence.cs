using System.ComponentModel.DataAnnotations;

namespace SportClub.Models
{
    public class Presence
    {
        public int ID { get; set; }

        [Display(Name = "Obecny")]
        public bool Present { get; set; } = false;

        [Display(Name = "Zawodnik")]
        public int AthleteID { get; set; }

        [Display(Name = "Trening")]
        public int PracticeID { get; set; }


        public Athlete Athlete { get; set; }
        public Practice Practice { get; set; }
    }
}
