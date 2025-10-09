using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SportClub.Models.ViewModels
{
    public class AthleteReassignment
    {
        public int AthleteID { get; set; }
        public string FullName { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Wybierz nową grupę treningową.")]
        public int NewTrainingGroupID { get; set; }
    }

    public class ConfirmGroupChangesViewModel
    {
        public int OriginalGroupID { get; set; }
        public string? OriginalGroupName { get; set; }
        public List<Athlete> AddedAthletes { get; set; } = new List<Athlete>();
        public List<AthleteReassignment> ReassignedAthletes { get; set; } = new List<AthleteReassignment>();
        public SelectList? AvailableGroups { get; set; }
    }
}