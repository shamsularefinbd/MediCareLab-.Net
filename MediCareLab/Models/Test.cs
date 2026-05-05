using System.ComponentModel.DataAnnotations;

namespace MediCareLab.Models
{
    public class Test
    {
        public int TestId { get; set; }
        [Required, StringLength(100), Display(Name = "Test Name")]
        public string? TestName { get; set; }
        public virtual ICollection<LabEntry> LabEntries { get; set; } = new List<LabEntry>();
    }
}
