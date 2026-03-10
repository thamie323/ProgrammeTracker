using System.ComponentModel.DataAnnotations;

namespace ProgrammeTracker.ViewModels.Deliverables
{
    public class DeliverableFormVM
    {
        public int Id { get; set; }

        [Required]
        public int ProjectId { get; set; }

        [Required, StringLength(120)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        public int? AssignedToId { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = "Pending";

        [Range(0, 365)]
        public int NotifyDaysBefore { get; set; } = 7;
    }
}