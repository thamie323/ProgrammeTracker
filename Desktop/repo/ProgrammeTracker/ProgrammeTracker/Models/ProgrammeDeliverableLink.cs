namespace ProgrammeTracker.Models
{
    public class ProgrammeDeliverableLink
    {
        public int ProgrammeId { get; set; }
        public Programme? Programme { get; set; }

        public int DeliverableTemplateId { get; set; }
        public DeliverableTemplate? DeliverableTemplate { get; set; }

        public int SortOrder { get; set; } = 0;

        // Optional: auto due-date offset when applying to a project (days from StartDate)
        public int? DueAfterDays { get; set; }
    }
}