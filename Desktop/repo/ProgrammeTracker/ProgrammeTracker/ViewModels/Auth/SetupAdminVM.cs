using System.ComponentModel.DataAnnotations;

namespace ProgrammeTracker.ViewModels.Auth
{
    public class SetupAdminVM
    {
        [Required, StringLength(50)]
        public string Name { get; set; } = "";

        [Required, EmailAddress, StringLength(50)]
        public string Email { get; set; } = "";

        [Required, DataType(DataType.Password), MinLength(6)]
        public string Password { get; set; } = "";

        [Required, DataType(DataType.Password), Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = "";
    }
}