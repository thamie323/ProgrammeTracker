namespace ProgrammeTracker.Models
{
    public class StaffRoleLink
    {
        public int StaffId { get; set; }
        public Staff? Staff { get; set; }

        public int StaffRoleId { get; set; }
        public StaffRole? StaffRole { get; set; }
    }
}