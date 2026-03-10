using System.ComponentModel.DataAnnotations;

namespace ProgrammeTracker.ViewModels.Staff
{
    public class StaffEditVM
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = "";

        [Required, EmailAddress, StringLength(50)]
        public string Email { get; set; } = "";

        public bool IsActive { get; set; }
        public bool MustChangePassword { get; set; }

        // Multi-role selection
        public List<int> RoleIds { get; set; } = new();

        // Optional: reset password
        [StringLength(50)]
        public string? NewTempPassword { get; set; }
    }
}