using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SportClub.Models.ViewModels
{
    // Ten model reprezentuje pojedynczy wiersz na GŁÓWNEJ liście obecności
    public class AthletePresenceViewModel
    {
        public int PresenceID { get; set; }
        public int AthleteID { get; set; }
        public string AthleteFullName { get; set; }
        public bool IsPresent { get; set; }
    }

    // NOWA KLASA: Reprezentuje zawodnika na liście do dodania
    public class AddableAthleteViewModel
    {
        public int AthleteID { get; set; }
        public string FullName { get; set; }
        public bool AddToPractice { get; set; } // Checkbox do dodania
    }

    // NOWA KLASA: Reprezentuje grupę zawodników do dodania
    public class AddableGroupViewModel
    {
        public int GroupID { get; set; }
        public string GroupName { get; set; }
        public List<AddableAthleteViewModel> AthletesInGroup { get; set; } = new List<AddableAthleteViewModel>();
    }

    // ZAKTUALIZOWANY GŁÓWNY MODEL: Teraz przechowuje dwie listy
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

        // Lista zawodników JUŻ zapisanych na ten trening
        public List<AthletePresenceViewModel> Attendees { get; set; } = new List<AthletePresenceViewModel>();

        // Lista wszystkich POZOSTAŁYCH zawodników, pogrupowanych
        public List<AddableGroupViewModel> AvailableGroups { get; set; } = new List<AddableGroupViewModel>();
    }
}