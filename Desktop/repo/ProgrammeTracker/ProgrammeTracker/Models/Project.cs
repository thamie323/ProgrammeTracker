using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProgrammeTracker.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required]
        public int ProjectTypeId { get; set; }
        public ProjectType? ProjectType { get; set; }

        [Required]
        [StringLength(20)]
        public string Client { get; set; } = string.Empty;

        // 🔹 Programme is now a lookup FK
        [Required]
        public int ProgrammeId { get; set; }
        public Programme? Programme { get; set; }

        [Required]
        public int ProgrammeTypeId { get; set; }

        public ProgrammeType? ProgrammeType { get; set; }

        public int? Learners { get; set; }

        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        public int? FundingId { get; set; }
        public Funding? Funding { get; set; }

        [StringLength(10)]
        public string? WorkplacePeriod { get; set; }

        [Required]
        public int StatusId { get; set; }
        public Status? Status { get; set; }

        public int? Period { get; set; }

        [StringLength(500)]
        public string? Comment { get; set; }

        public int? CoordinatorId { get; set; }
        [ForeignKey("CoordinatorId")]
        public Staff? Coordinator { get; set; }

        public int? FacilitatorId { get; set; }
        [ForeignKey("FacilitatorId")]
        public Staff? Facilitator { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Deliverables> Deliverables { get; set; } = new List<Deliverables>();
    }
}