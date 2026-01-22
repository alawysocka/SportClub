using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SportClub.Models.ViewModels
{
    
    public class AthleteFeeRowViewModel
    {
        public string AthleteFullName { get; set; }

        
        public Dictionary<DateTime, bool> FeeStatuses { get; set; } = new Dictionary<DateTime, bool>();
    }

    
    public class CoachFeesViewModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        
        public List<DateTime> DateRange { get; set; } = new List<DateTime>();

        
        public List<AthleteFeeRowViewModel> AthleteData { get; set; } = new List<AthleteFeeRowViewModel>();
    }
}