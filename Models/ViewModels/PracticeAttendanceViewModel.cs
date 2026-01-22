using System;
using System.Collections.Generic;

namespace SportClub.Models.ViewModels
{


    
    public class PracticeAttendanceViewModel
    {
        public int PracticeID { get; set; }
        public string PracticeTitle { get; set; }
        public DateTime PracticeDate { get; set; }

        
        public List<AthletePresenceViewModel> Attendees { get; set; } = new List<AthletePresenceViewModel>();
    }
}