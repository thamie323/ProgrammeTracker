using System.ComponentModel.DataAnnotations;

namespace ProgrammeTracker.Models
{
    public class DeliverableTemplate
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        public int NotifyDaysBefore { get; set; } = 7;

        public ICollection<ProgrammeDeliverableLink> ProgrammeLinks { get; set; } = new List<ProgrammeDeliverableLink>();
    }
}