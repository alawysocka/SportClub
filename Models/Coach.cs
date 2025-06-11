using System.ComponentModel.DataAnnotations.Schema;

namespace SportClub.Models
{
    public class Coach
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        [ForeignKey("User")]
        public int UserID { get; set; }


        public User User { get; set; }
        public ICollection<TrainingGroup> TrainingGroups { get; set; }
        public ICollection<Practice> Practices { get; set; }
    }
}
