using System.ComponentModel.DataAnnotations;

namespace ProgrammeTracker.Models
{
    public class Programme
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [StringLength(50)]
        public string Period { get; set; }
        public ICollection<ProgrammeDeliverableLink> ProgrammeDeliverableLinks { get; set; } = new List<ProgrammeDeliverableLink>();
        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}