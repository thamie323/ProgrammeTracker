using System.ComponentModel.DataAnnotations;

namespace ProgrammeTracker.ViewModels.Lookups
{
    public class LookupItemVM
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}