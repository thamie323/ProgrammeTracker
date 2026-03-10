using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProgrammeTracker.Data;
using ProgrammeTracker.Models;
using ProgrammeTracker.ViewModels;
using ProgrammeTracker.ViewModels.Deliverables;

namespace ProgrammeTracker.Controllers
{
    [Authorize]
    public class DeliverablesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DeliverablesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // /Deliverables?projectId=5
        public async Task<IActionResult> Index(int projectId)
        {
            var project = await _context.Projects
                .AsNoTracking()
                .Include(p => p.Programme)
                .FirstOrDefaultAsync(p => p.Id == projectId);

            if (project == null) return NotFound();

            ViewBag.ProjectId = projectId;
            ViewBag.ProjectClient = project.Client;
            ViewBag.ProjectProgramme = project.Programme?.Name ?? "";

            var list = await _context.Deliverables
                .AsNoTracking()
                .Where(d => d.ProjectId == projectId)
                .Include(d => d.AssignedTo)
                .OrderBy(d => d.DueDate)
                .Select(d => new DeliverableListItemVM
                {
                    Id = d.Id,
                    ProjectId = d.ProjectId,
                    Title = d.Title,
                    DueDate = d.DueDate,
                    Status = d.Status,
                    AssignedTo = d.AssignedTo != null ? d.AssignedTo.Name : null
                })
                .ToListAsync();

            return View(list);
        }

        public async Task<IActionResult> Create(int projectId)
        {
            await PopulateDropdowns();
            return View(new DeliverableFormVM
            {
                ProjectId = projectId,
                DueDate = DateTime.Today.AddDays(7)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DeliverableFormVM vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(vm);
                return View(vm);
            }

            var entity = new Deliverables
            {
                ProjectId = vm.ProjectId,
                Title = vm.Title,
                Description = vm.Description,
                DueDate = vm.DueDate,
                AssignedToId = vm.AssignedToId,
                Status = vm.Status,
                NotifyDaysBefore = vm.NotifyDaysBefore,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Deliverables.Add(entity);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Deliverable created.";
            return RedirectToAction(nameof(Index), new { projectId = vm.ProjectId });
        }

        public async Task<IActionResult> Edit(int id)
        {
            var d = await _context.Deliverables.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (d == null) return NotFound();

            var vm = new DeliverableFormVM
            {
                Id = d.Id,
                ProjectId = d.ProjectId,
                Title = d.Title,
                Description = d.Description,
                DueDate = d.DueDate,
                AssignedToId = d.AssignedToId,
                Status = d.Status,
                NotifyDaysBefore = d.NotifyDaysBefore
            };

            await PopulateDropdowns(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DeliverableFormVM vm)
        {
            if (id != vm.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(vm);
                return View(vm);
            }

            var entity = await _context.Deliverables.FindAsync(id);
            if (entity == null) return NotFound();

            entity.Title = vm.Title;
            entity.Description = vm.Description;
            entity.DueDate = vm.DueDate;
            entity.AssignedToId = vm.AssignedToId;
            entity.Status = vm.Status;
            entity.NotifyDaysBefore = vm.NotifyDaysBefore;
            entity.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Deliverable updated.";
            return RedirectToAction(nameof(Index), new { projectId = vm.ProjectId });
        }

        public async Task<IActionResult> Delete(int id)
        {
            var d = await _context.Deliverables.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (d == null) return NotFound();

            ViewBag.ProjectId = d.ProjectId;
            return View(d); // small exception: you can make a VM later; this is fine for delete confirmation
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entity = await _context.Deliverables.FindAsync(id);
            if (entity == null) return RedirectToAction("Index", "Projects");

            var projectId = entity.ProjectId;
            _context.Deliverables.Remove(entity);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Deliverable deleted.";
            return RedirectToAction(nameof(Index), new { projectId });
        }

        // ✅ Key feature: copy programme default deliverables into this project
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyProgrammeDefaults(int projectId)
        {
            var project = await _context.Projects
                .Include(p => p.Programme)
                .FirstOrDefaultAsync(p => p.Id == projectId);

            if (project == null) return NotFound();

            var links = await _context.ProgrammeDeliverableLinks
                .Include(x => x.DeliverableTemplate)
                .Where(x => x.ProgrammeId == project.ProgrammeId)
                .OrderBy(x => x.SortOrder)
                .ToListAsync();

            if (!links.Any())
            {
                TempData["Success"] = "No default deliverables configured for this programme yet.";
                return RedirectToAction(nameof(Index), new { projectId });
            }

            var existingTitles = await _context.Deliverables
                .Where(d => d.ProjectId == projectId)
                .Select(d => d.Title)
                .ToListAsync();

            foreach (var link in links)
            {
                var t = link.DeliverableTemplate!;
                if (existingTitles.Contains(t.Title)) continue;

                var due = DateTime.Today.AddDays(14);
                if (project.StartDate.HasValue && link.DueAfterDays.HasValue)
                    due = project.StartDate.Value.Date.AddDays(link.DueAfterDays.Value);

                _context.Deliverables.Add(new Deliverables
                {
                    ProjectId = projectId,
                    Title = t.Title,
                    Description = t.Description,
                    DueDate = due,
                    NotifyDaysBefore = t.NotifyDaysBefore,
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Programme default deliverables applied to this project.";
            return RedirectToAction(nameof(Index), new { projectId });
        }

        private async Task PopulateDropdowns(DeliverableFormVM? vm = null)
        {
            ViewBag.AssignedToId = new SelectList(
                await _context.Staff.OrderBy(s => s.Name).ToListAsync(),
                "Id",
                "Name",
                vm?.AssignedToId
            );

            ViewBag.Statuses = new SelectList(new[]
            {
                "Pending", "In Progress", "Completed", "Blocked"
            }, vm?.Status);
        }
    }
}