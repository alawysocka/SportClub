using System.ComponentModel.DataAnnotations;

namespace SportClub.Models
{
    public class Fee
    {
        public int ID { get; set; }

        [Display(Name = "Miesiąc")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:MMMM yyyy}", ApplyFormatInEditMode = true)]
        public DateTime Month { get; set; }

        [Display(Name = "Status")]
        public bool Status { get; set; }

        [Display(Name = "Data wpłaty")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        [DataType(DataType.Date)]
        public DateTime? DateOfPayment { get; set; }

        [Display(Name = "Kwota")]
        [DisplayFormat(DataFormatString = "{0:C0}")]
        public decimal? Amount { get; set; }

        [Display(Name = "Zawodnik")]
        public int AthleteID { get; set; }
        [Display(Name = "Zawodnik")]
        public Athlete? Athlete { get; set; }

    }
}
