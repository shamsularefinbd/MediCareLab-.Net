using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.NetworkInformation;

namespace MediCareLab.Models
{
    public class Patient
    {
        public int PatientId { get; set; }
        [Required, StringLength(50), Display(Name = "Employee Name")]
        public string PatientName { get; set; } = default!;
        [Required, Display(Name = "Date Of Birth"), Column(TypeName = "date"), DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime DateOfBirth { get; set; }
        public int Age { get; set; }
        public string Phone { get; set; } = default!;
        public string Image { get; set; } = default!;
        [Required, Display(Name = "Booking Date"), Column(TypeName = "date"), DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime BookingDate { get; set; }
        [Display(Name = "Marital Status")]
        public bool MaritalStatus { get; set; }
        public virtual ICollection<LabEntry> LabEntries { get; set; } = new List<LabEntry>();
    }
}
