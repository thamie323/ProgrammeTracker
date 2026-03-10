using ProgrammeTracker.Models;

namespace ProgrammeTracker.Data
{
    public static class DbSeeder
    {
        public static void Seed(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            if (!db.StaffRoles.Any())
            {
                db.StaffRoles.AddRange(
                    new StaffRole { Name = "Admin" },
                    new StaffRole { Name = "Coordinator" },
                    new StaffRole { Name = "Facilitator" }
                );
                db.SaveChanges();
            }
        }
    }
}