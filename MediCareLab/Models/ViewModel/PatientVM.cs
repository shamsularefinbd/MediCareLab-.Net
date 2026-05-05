using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace MediCareLab.Models.ViewModel
{
    public class PatientVM
    {
        public int PatientId { get; set; }
        [Required, StringLength(50), Display(Name = "Patient Name")]
        public string PatientName { get; set; } = default!;
        [Required, Display(Name = "Date Of Birth"), Column(TypeName = "date"), DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime DateOfBirth { get; set; }
        public int Age { get; set; }
        public string Phone { get; set; } = default!;
        public string? Image { get; set; } = default!;
        [Display(Name = "Image")]
        public IFormFile? ImageFile { get; set; }
        [Required, Display(Name = "Booking Date"), Column(TypeName = "date"), DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime BookingDate { get; set; }
        [Display(Name = "Marital Status")]
        public bool MaritalStatus { get; set; }
        public List<int> TestList { get; set; } = new List<int>();
    }
}
