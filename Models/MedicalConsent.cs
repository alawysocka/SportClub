namespace SportClub.Models
{
    public class MedicalConsent
    {
        public int ID { get; set; }
        public DateTime ValidityDate { get; set; }
        public DateTime EntryDate { get; set; }
        public byte[] Scan { get; set; }
        public int AthleteID { get; set; }


        public Athlete Athelete { get; set; }
    }
}
