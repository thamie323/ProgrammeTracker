using System.ComponentModel.DataAnnotations;

namespace ProgrammeTracker.ViewModels.Staff
{
    public class StaffCreateVM
    {
        [Required, StringLength(50)]
        public string Name { get; set; } = "";

        [Required, EmailAddress, StringLength(50)]
        public string Email { get; set; } = "";
        public bool IsActive { get; set; }
        // optional: Admin can type one, or we generate one
        [StringLength(50)]
        public string? TempPassword { get; set; }

        // multi-select roles
        public List<int> RoleIds { get; set; } = new();
    }
}