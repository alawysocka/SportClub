namespace SportClub.Models
{
    public class Presence
    {
        public int ID { get; set; }
        public bool Present { get; set; }
        public int AthleteID { get; set; }
        public int PracticeID { get; set; }


        public Athlete Athlete { get; set; }
        public Practice Practice { get; set; }
    }
}
