using System.ComponentModel.DataAnnotations;

namespace ProgrammeTracker.ViewModels.Lookups
{
    public class ProgrammeVM
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Period { get; set; } = string.Empty; // e.g. 12 months / Varies
    }
}