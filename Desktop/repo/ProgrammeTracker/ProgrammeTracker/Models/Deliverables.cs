using System.ComponentModel.DataAnnotations;

namespace ProgrammeTracker.Models
{
    public class Deliverables
    {
        public int Id { get; set; }

        [Required]
        public int ProjectId { get; set; }
        public Project? Project { get; set; }

        [Required, StringLength(20)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        public int? AssignedToId { get; set; }
        public Staff? AssignedTo { get; set; }

        [Required, StringLength(50)]
        public string Status { get; set; } = "Pending";

        [Required]
        public int NotifyDaysBefore { get; set; } = 7;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<NotificationLogs> NotificationLogs { get; set; } = new List<NotificationLogs>();
    }
}