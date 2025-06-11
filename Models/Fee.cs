namespace SportClub.Models
{
    public class Fee
    {
        public int ID { get; set; }
        public DateTime Month { get; set; }
        public bool Status { get; set; }
        public DateTime DateOfPayment { get; set; }
        public int Amount { get; set; }
        public int AthleteID { get; set; }

        public Athlete Athlete { get; set; }

    }
}
