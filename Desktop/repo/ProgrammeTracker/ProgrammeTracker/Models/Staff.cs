using System.ComponentModel.DataAnnotations;

namespace ProgrammeTracker.Models
{
    public class Staff
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Email { get; set; } = string.Empty;

        // Keep if you want, but role should come from StaffRoleLink going forward
        [StringLength(20)]
        public string? Role { get; set; }

        // Auth fields
        [Required, StringLength(200)]
        public string PasswordHash { get; set; } = string.Empty;

        // If true -> force change password after first login
        public bool MustChangePassword { get; set; } = true;

        public bool IsActive { get; set; } = true;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Deliverables> Deliverables { get; set; } = new List<Deliverables>();

        public ICollection<NotificationLogs> NotificationLogs { get; set; } = new List<NotificationLogs>();

        public ICollection<StaffRoleLink> StaffRoleLinks { get; set; } = new List<StaffRoleLink>();
    }
}