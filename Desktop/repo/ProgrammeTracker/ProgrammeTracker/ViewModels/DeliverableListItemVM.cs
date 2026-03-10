namespace ProgrammeTracker.ViewModels.Deliverables
{
    public class DeliverableListItemVM
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }

        public string Title { get; set; } = "";
        public DateTime DueDate { get; set; }
        public string Status { get; set; } = "";
        public string? AssignedTo { get; set; }
    }
}