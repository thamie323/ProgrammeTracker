using Microsoft.EntityFrameworkCore;
using ProgrammeTracker.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ProgrammeTracker.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Core tables
        public DbSet<Project> Projects { get; set; }
        public DbSet<Programme> Programmes { get; set; }
        public DbSet<Deliverables> Deliverables { get; set; } = default!;
        public DbSet<Staff> Staff { get; set; } = default!;
        public DbSet<NotificationLogs> NotificationLogs { get; set; } = default!;
        //public DbSet<Status> Status { get; set; } = default!;
        public DbSet<DeliverableTemplate> DeliverableTemplates { get; set; } = default!;
        public DbSet<ProgrammeDeliverableLink> ProgrammeDeliverableLinks { get; set; } = default!;
        public DbSet<StaffRole> StaffRoles { get; set; } = default!;
        public DbSet<StaffRoleLink> StaffRoleLinks { get; set; } = default!;
        // Lookups
        public DbSet<ProjectType> ProjectTypes { get; set; } = default!;
        public DbSet<ProgrammeType> ProgrammeTypes { get; set; } = default!;
        public DbSet<Status> Statuses { get; set; } = default!;
        public DbSet<Funding> Fundings { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- STAFF ---
            modelBuilder.Entity<Staff>()
                .HasIndex(s => s.Email)
                .IsUnique(); // BRD: Email must be unique :contentReference[oaicite:1]{index=1}
                             // --- STAFF ROLES ---
            modelBuilder.Entity<StaffRole>()
                .HasIndex(r => r.Name)
                .IsUnique();

            modelBuilder.Entity<StaffRoleLink>()
                .HasKey(x => new { x.StaffId, x.StaffRoleId });

            modelBuilder.Entity<StaffRoleLink>()
                .HasOne(x => x.Staff)
                .WithMany(s => s.StaffRoleLinks)
                .HasForeignKey(x => x.StaffId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StaffRoleLink>()
                .HasOne(x => x.StaffRole)
                .WithMany(r => r.StaffRoleLinks)
                .HasForeignKey(x => x.StaffRoleId)
                .OnDelete(DeleteBehavior.Cascade);

            // --- PROGRAMMES -> DELIVERABLES (Cascade) ---
            modelBuilder.Entity<Deliverables>()
                .HasOne(d => d.Project)
                .WithMany(p => p.Deliverables)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.Cascade); // BRD: Cascade delete :contentReference[oaicite:2]{index=2}

            // --- STAFF -> DELIVERABLES (Set Null) ---
            modelBuilder.Entity<Deliverables>()
                .HasOne(d => d.AssignedTo)
                .WithMany(s => s.Deliverables)
                .HasForeignKey(d => d.AssignedToId)
                .OnDelete(DeleteBehavior.SetNull); // BRD: Set null :contentReference[oaicite:3]{index=3}

            // --- DELIVERABLES -> NOTIFICATION LOGS (Cascade) ---
            modelBuilder.Entity<NotificationLogs>()
                .HasOne(n => n.Deliverables)
                .WithMany(d => d.NotificationLogs)
                .HasForeignKey(n => n.DeliverablesId)
                .OnDelete(DeleteBehavior.Cascade); // BRD: Cascade :contentReference[oaicite:4]{index=4}

            // --- STAFF -> NOTIFICATION LOGS (Set Null) ---
            modelBuilder.Entity<NotificationLogs>()
                .HasOne(n => n.Staff)
                .WithMany(s => s.NotificationLogs)
                .HasForeignKey(n => n.StaffId)
                .OnDelete(DeleteBehavior.SetNull); // BRD: Keep logs even if staff removed :contentReference[oaicite:5]{index=5}

            modelBuilder.Entity<ProgrammeDeliverableLink>()
                .HasKey(x => new { x.ProgrammeId, x.DeliverableTemplateId });

            modelBuilder.Entity<ProgrammeDeliverableLink>()
                .HasOne(x => x.Programme)
                .WithMany(p => p.ProgrammeDeliverableLinks)
                .HasForeignKey(x => x.ProgrammeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProgrammeDeliverableLink>()
                .HasOne(x => x.DeliverableTemplate)
                .WithMany(d => d.ProgrammeLinks)
                .HasForeignKey(x => x.DeliverableTemplateId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<NotificationLogs>()
                .Property<DateTime>("SentDate")
                .HasComputedColumnSql("CONVERT(date, [SentAt])", stored: true);

            modelBuilder.Entity<NotificationLogs>()
                .HasIndex("DeliverablesId", "SentDate")
                .IsUnique();
        }
    }
}