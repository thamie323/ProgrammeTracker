using System.ComponentModel.DataAnnotations;

namespace ProgrammeTracker.Models
{
    public class ProgrammeType
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}