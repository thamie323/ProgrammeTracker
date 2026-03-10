namespace ProgrammeTracker.ViewModels.Staff
{
    public class StaffListItemVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public bool IsActive { get; set; }
        public bool MustChangePassword { get; set; }
        public string Roles { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}