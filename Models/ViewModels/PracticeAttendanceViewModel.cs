using System;
using System.Collections.Generic;

namespace SportClub.Models.ViewModels
{


    // To jest główny model dla widoku
    public class PracticeAttendanceViewModel
    {
        public int PracticeID { get; set; }
        public string PracticeTitle { get; set; }
        public DateTime PracticeDate { get; set; }

        // Lista wszystkich zawodników na tym treningu
        public List<AthletePresenceViewModel> Attendees { get; set; } = new List<AthletePresenceViewModel>();
    }
}