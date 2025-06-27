namespace SportClub.Models
{
    public class Practice
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public DateTime PracticeDate { get; set; }
        public int CoachID { get; set; }


        public Coach Coach { get; set; }
        public ICollection<Presence> Presences { get; set; }
    }
}
