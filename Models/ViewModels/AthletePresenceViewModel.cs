using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SportClub.Models.ViewModels
{
    // Ten model już mamy z `EditAttendance`
    public class AthletePresenceViewModel
    {
        public int PresenceID { get; set; }
        public int AthleteID { get; set; }
        public string AthleteFullName { get; set; }
        public bool IsPresent { get; set; }
    }

    // To jest NOWY, główny ViewModel dla połączonego widoku edycji
    public class PracticeEditViewModel
    {
        public int PracticeID { get; set; }

        [Display(Name = "Tytuł")]
        [StringLength(100)]
        [Required]
        public string Title { get; set; }

        [Display(Name = "Data treningu")]
        [DataType(DataType.Date)]
        public DateTime PracticeDate { get; set; }

        // Lista zawodników do sprawdzenia obecności
        public List<AthletePresenceViewModel> Attendees { get; set; } = new List<AthletePresenceViewModel>();
    }
}