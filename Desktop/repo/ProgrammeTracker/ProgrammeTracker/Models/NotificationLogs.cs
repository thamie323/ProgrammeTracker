using System.ComponentModel.DataAnnotations;

namespace ProgrammeTracker.Models
{
    public class NotificationLogs
    {
        public int Id { get; set; }

        [Required]
        public int DeliverablesId { get; set; }
        public Deliverables? Deliverables { get; set; }

        public int? StaffId { get; set; }
        public Staff? Staff { get; set; }

        [Required]
        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        [Required, StringLength(20)]
        public string Status { get; set; } = "Sent";

        [StringLength(500)]
        public string? Message { get; set; }
    }
}