namespace SportClub.Models
{
    public class TrainingGroup
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int CoachID { get; set; }


        public Coach Coach { get; set; }
        public ICollection<Athlete> Athletes { get; set; }
    }
}
