using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SportClub.Models.ViewModels
{
    // Model reprezentujący jeden wiersz w tabeli składek
    public class AthleteFeeRowViewModel
    {
        public string AthleteFullName { get; set; }

        // Klucz: Data (1. dzień miesiąca), Wartość: Status płatności (true=Opłacona, false=Nieopłacona)
        public Dictionary<DateTime, bool> FeeStatuses { get; set; } = new Dictionary<DateTime, bool>();
    }

    // Główny model dla widoku
    public class CoachFeesViewModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Lista dat dla nagłówków kolumn (np. [2025-01-01, 2025-02-01, ...])
        public List<DateTime> DateRange { get; set; } = new List<DateTime>();

        // Dane do wypełnienia tabeli
        public List<AthleteFeeRowViewModel> AthleteData { get; set; } = new List<AthleteFeeRowViewModel>();
    }
}