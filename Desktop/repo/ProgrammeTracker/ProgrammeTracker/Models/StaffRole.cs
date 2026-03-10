using System.ComponentModel.DataAnnotations;

namespace ProgrammeTracker.Models
{
    public class StaffRole
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty;

        public ICollection<StaffRoleLink> StaffRoleLinks { get; set; } = new List<StaffRoleLink>();
    }
}