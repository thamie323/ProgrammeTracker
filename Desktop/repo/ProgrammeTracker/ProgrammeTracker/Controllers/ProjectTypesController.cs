using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProgrammeTracker.Data;
using ProgrammeTracker.Models;
using ProgrammeTracker.ViewModels.Lookups;

namespace ProgrammeTracker.Controllers
{
    public class ProjectTypesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ProjectTypesController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var list = await _context.ProjectTypes
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(x => new LookupItemVM { Id = x.Id, Name = x.Name })
                .ToListAsync();

            return View(list);
        }

        public IActionResult Create() => View(new LookupItemVM());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LookupItemVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            _context.ProjectTypes.Add(new ProjectType { Name = vm.Name.Trim() });
            await _context.SaveChangesAsync();

            TempData["Success"] = "Project Type added.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var vm = await _context.ProjectTypes
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new LookupItemVM { Id = x.Id, Name = x.Name })
                .FirstOrDefaultAsync();

            if (vm == null) return NotFound();
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LookupItemVM vm)
        {
            if (id != vm.Id) return NotFound();
            if (!ModelState.IsValid) return View(vm);

            var entity = await _context.ProjectTypes.FindAsync(id);
            if (entity == null) return NotFound();

            entity.Name = vm.Name.Trim();
            await _context.SaveChangesAsync();

            TempData["Success"] = "Project Type updated.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var vm = await _context.ProjectTypes
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new LookupItemVM { Id = x.Id, Name = x.Name })
                .FirstOrDefaultAsync();

            if (vm == null) return NotFound();
            return View(vm);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entity = await _context.ProjectTypes.FindAsync(id);
            if (entity == null) return NotFound();

            _context.ProjectTypes.Remove(entity);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Project Type deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}