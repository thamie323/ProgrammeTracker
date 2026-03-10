namespace ProgrammeTracker.ViewModels.NotificationLogs
{
    public class NotificationLogListItemVM
    {
        public int Id { get; set; }
        public int DeliverableId { get; set; }

        public string DeliverableTitle { get; set; } = "";
        public string? StaffName { get; set; }

        public DateTime SentAt { get; set; }
        public string Status { get; set; } = "";
        public string? Message { get; set; }
    }
}