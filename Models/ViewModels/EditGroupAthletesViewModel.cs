
namespace SportClub.Models.ViewModels
{
    public class EditGroupAthletesViewModel
    {
        public int GroupID { get; set; }
        public string GroupName { get; set; }
        public List<AthleteSelection> Athletes { get; set; }
    }

    public class AthleteSelection
    {
        public int AthleteID { get; set; }
        public string FullName { get; set; }
        public bool IsSelected { get; set; }
    }
}
