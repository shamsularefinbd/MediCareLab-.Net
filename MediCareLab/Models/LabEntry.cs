using System.ComponentModel.DataAnnotations.Schema;

namespace MediCareLab.Models
{
    public class LabEntry
    {
        public int LabEntryId { get; set; }
        [ForeignKey("Test")]
        public int TestId { get; set; }
        [ForeignKey("Patient")]
        public int PatientId { get; set; }
        public virtual Test? Test { get; set; }
        public virtual Patient? Patient { get; set; }
    }
}
