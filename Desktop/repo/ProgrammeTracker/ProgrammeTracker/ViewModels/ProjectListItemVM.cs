namespace ProgrammeTracker.ViewModels
{
    public class ProjectListItemVM
    {
        public int Id { get; set; }

        public string Client { get; set; } = "";
        public string Programme { get; set; } = "";
        public string ProjectType { get; set; } = "";
        public string Status { get; set; } = "";
        public string ProgrammeType { get; set; } = "";
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public int? Learners { get; set; }
    }
}