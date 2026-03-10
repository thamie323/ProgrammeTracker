using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProgrammeTracker.Data;
using ProgrammeTracker.Models;
using ProgrammeTracker.ViewModels;

namespace ProgrammeTracker.Controllers
{
    [Authorize]
    public class ProjectsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProjectsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Projects
        public async Task<IActionResult> Index()
        {
            var list = await _context.Projects
                .AsNoTracking()
                .Include(p => p.Programme)
                .Include(p => p.ProjectType)
                .Include(p => p.ProgrammeType)
                .Include(p => p.Status)
                .OrderBy(p => p.Client)
                .Select(p => new ProjectListItemVM
                {
                    Id = p.Id,
                    Client = p.Client,
                    Programme = p.Programme != null ? p.Programme.Name : "",
                    ProjectType = p.ProjectType != null ? p.ProjectType.Name : "",
                    ProgrammeType = p.ProgrammeType != null ? p.ProgrammeType.Name : "",
                    Status = p.Status != null ? p.Status.Name : "",
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    Learners = p.Learners
                })
                .ToListAsync();

            return View(list);
        }

        // GET: Projects/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var vm = await _context.Projects
                .AsNoTracking()
                .Include(p => p.Programme)
                .Include(p => p.ProjectType)
                .Include(p => p.Status)
                .Include(p => p.Funding)
                .Include(p => p.Coordinator)
                .Include(p => p.Facilitator)
                .Include(p => p.ProgrammeType)
                .Where(p => p.Id == id)
                .Select(p => new ProjectDetailsVM
                {
                    Id = p.Id,
                    Client = p.Client,
                    Programme = p.Programme != null ? p.Programme.Name : "",
                    ProjectType = p.ProjectType != null ? p.ProjectType.Name : "",
                    Status = p.Status != null ? p.Status.Name : "",
                    ProgrammeType = p.ProgrammeType != null ? p.ProgrammeType.Name : "",
                    Learners = p.Learners,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    Funding = p.Funding != null ? p.Funding.Name : null,
                    WorkplacePeriod = p.WorkplacePeriod,
                    Period = p.Period,
                    Comment = p.Comment,
                    Coordinator = p.Coordinator != null ? p.Coordinator.Name : null,
                    Facilitator = p.Facilitator != null ? p.Facilitator.Name : null,
                })
                .FirstOrDefaultAsync();

            if (vm == null) return NotFound();
            return View(vm);
        }

        // GET: Projects/Create
        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View(new ProjectFormVM());
        }

        // POST: Projects/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProjectFormVM vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(vm);
                return View(vm);
            }

            var entity = new Project
            {
                ProjectTypeId = vm.ProjectTypeId,
                Client = vm.Client,
                ProgrammeId = vm.ProgrammeId,
                ProgrammeTypeId = vm.ProgrammeTypeId,
                Learners = vm.Learners,
                StartDate = vm.StartDate,
                EndDate = vm.EndDate,
                FundingId = vm.FundingId,
                WorkplacePeriod = vm.WorkplacePeriod,
                StatusId = vm.StatusId,
                Period = vm.Period,
                Comment = vm.Comment,
                CoordinatorId = vm.CoordinatorId,
                FacilitatorId = vm.FacilitatorId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Projects.Add(entity);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Project created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Projects/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var vm = await _context.Projects
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new ProjectFormVM
                {
                    Id = p.Id,
                    ProjectTypeId = p.ProjectTypeId,
                    Client = p.Client,
                    ProgrammeId = p.ProgrammeId,
                    ProgrammeTypeId = p.ProgrammeTypeId,
                    Learners = p.Learners,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    FundingId = p.FundingId,
                    WorkplacePeriod = p.WorkplacePeriod,
                    StatusId = p.StatusId,
                    Period = p.Period,
                    Comment = p.Comment,
                    CoordinatorId = p.CoordinatorId,
                    FacilitatorId = p.FacilitatorId
                })
                .FirstOrDefaultAsync();

            if (vm == null) return NotFound();

            await PopulateDropdowns(vm);
            return View(vm);
        }

        // POST: Projects/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProjectFormVM vm)
        {
            if (id != vm.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(vm);
                return View(vm);
            }

            var entity = await _context.Projects.FindAsync(id);
            if (entity == null) return NotFound();

            entity.ProjectTypeId = vm.ProjectTypeId;
            entity.Client = vm.Client;
            entity.ProgrammeId = vm.ProgrammeId;
            entity.ProgrammeTypeId = vm.ProgrammeTypeId;
            entity.Learners = vm.Learners;
            entity.StartDate = vm.StartDate;
            entity.EndDate = vm.EndDate;
            entity.FundingId = vm.FundingId;
            entity.WorkplacePeriod = vm.WorkplacePeriod;
            entity.StatusId = vm.StatusId;
            entity.Period = vm.Period;
            entity.Comment = vm.Comment;
            entity.CoordinatorId = vm.CoordinatorId;
            entity.FacilitatorId = vm.FacilitatorId;
            entity.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Project updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Projects/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var vm = await _context.Projects
                .AsNoTracking()
                .Include(p => p.Programme)
                .Include(p => p.ProjectType)
                .Include(p => p.Status)
                .Where(p => p.Id == id)
                .Select(p => new ProjectDetailsVM
                {
                    Id = p.Id,
                    Client = p.Client,
                    Programme = p.Programme != null ? p.Programme.Name : "",
                    ProjectType = p.ProjectType != null ? p.ProjectType.Name : "",
                    Status = p.Status != null ? p.Status.Name : ""
                })
                .FirstOrDefaultAsync();

            if (vm == null) return NotFound();
            return View(vm);
        }

        // POST: Projects/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entity = await _context.Projects.FindAsync(id);
            if (entity != null)
            {
                _context.Projects.Remove(entity);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Project deleted.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdowns(ProjectFormVM? vm = null)
        {
            ViewBag.ProjectTypeId = new SelectList(await _context.ProjectTypes.OrderBy(x => x.Name).ToListAsync(), "Id", "Name", vm?.ProjectTypeId);
            ViewBag.ProgrammeId = new SelectList(await _context.Programmes.OrderBy(x => x.Name).ToListAsync(), "Id", "Name", vm?.ProgrammeId);
            ViewBag.FundingId = new SelectList(await _context.Fundings.OrderBy(x => x.Name).ToListAsync(), "Id", "Name", vm?.FundingId);
            ViewBag.StatusId = new SelectList(await _context.Statuses.OrderBy(x => x.Name).ToListAsync(), "Id", "Name", vm?.StatusId);
            ViewBag.CoordinatorId = new SelectList(await _context.Staff.OrderBy(x => x.Name).ToListAsync(), "Id", "Name", vm?.CoordinatorId);
            ViewBag.ProgrammeTypeId = new SelectList(
                await _context.ProgrammeTypes.OrderBy(x => x.Name).ToListAsync(),
                "Id",
                "Name",
                vm?.ProgrammeTypeId
            );
            ViewBag.FacilitatorId = new SelectList(await _context.Staff.OrderBy(x => x.Name).ToListAsync(), "Id", "Name", vm?.FacilitatorId);
        }
    }
}