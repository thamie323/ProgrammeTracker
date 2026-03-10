using System.ComponentModel.DataAnnotations;

namespace ProgrammeTracker.ViewModels
{
    public class ProjectFormVM
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Project Type")]
        public int ProjectTypeId { get; set; }

        [Required, StringLength(20)]
        public string Client { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Programme")]
        public int ProgrammeId { get; set; }

        [Required]
        [Display(Name = "Programme Type")]
        public int ProgrammeTypeId { get; set; }

        [Display(Name = "Learners")]
        public int? Learners { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime? EndDate { get; set; }

        [Display(Name = "Funding")]
        public int? FundingId { get; set; }

        [StringLength(10)]
        [Display(Name = "Workplace Period")]
        public string? WorkplacePeriod { get; set; }

        [Required]
        [Display(Name = "Status")]
        public int StatusId { get; set; }

        [Display(Name = "Period (Months)")]
        public int? Period { get; set; }

        [StringLength(500)]
        public string? Comment { get; set; }

        [Display(Name = "Coordinator")]
        public int? CoordinatorId { get; set; }

        [Display(Name = "Facilitator")]
        public int? FacilitatorId { get; set; }
    }
}