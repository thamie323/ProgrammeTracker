namespace ProgrammeTracker.ViewModels
{
    public class ProjectDetailsVM
    {
        public int Id { get; set; }

        public string Client { get; set; } = "";
        public string Programme { get; set; } = "";
        public string ProjectType { get; set; } = "";
        public string Status { get; set; } = "";

        public string ProgrammeType { get; set; } = "";

        public int? Learners { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public string? Funding { get; set; }
        public string? WorkplacePeriod { get; set; }
        public int? Period { get; set; }
        public string? Comment { get; set; }

        public string? Coordinator { get; set; }
        public string? Facilitator { get; set; }
    }
}