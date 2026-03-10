using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProgrammeTracker.Data;
using ProgrammeTracker.Models;
using ProgrammeTracker.ViewModels.Lookups;

namespace ProgrammeTracker.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StaffRolesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StaffRolesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _context.StaffRoles
                .AsNoTracking()
                .OrderBy(r => r.Name)
                .Select(r => new LookupItemVM { Id = r.Id, Name = r.Name })
                .ToListAsync();

            return View(list);
        }

        public IActionResult Create() => View(new LookupItemVM());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LookupItemVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var name = vm.Name.Trim();

            var exists = await _context.StaffRoles.AnyAsync(r => r.Name == name);
            if (exists)
            {
                ModelState.AddModelError(nameof(vm.Name), "Role already exists.");
                return View(vm);
            }

            _context.StaffRoles.Add(new StaffRole { Name = name });
            await _context.SaveChangesAsync();

            TempData["Success"] = "Role created.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var role = await _context.StaffRoles.FindAsync(id);
            if (role == null) return NotFound();

            return View(new LookupItemVM { Id = role.Id, Name = role.Name });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LookupItemVM vm)
        {
            if (id != vm.Id) return NotFound();
            if (!ModelState.IsValid) return View(vm);

            var role = await _context.StaffRoles.FindAsync(id);
            if (role == null) return NotFound();

            var name = vm.Name.Trim();

            var exists = await _context.StaffRoles.AnyAsync(r => r.Name == name && r.Id != id);
            if (exists)
            {
                ModelState.AddModelError(nameof(vm.Name), "Role name already in use.");
                return View(vm);
            }

            role.Name = name;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Role updated.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var role = await _context.StaffRoles
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);

            if (role == null) return NotFound();

            var vm = new LookupItemVM { Id = role.Id, Name = role.Name };
            return View(vm);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var role = await _context.StaffRoles.FindAsync(id);
            if (role == null) return RedirectToAction(nameof(Index));

            // Prevent deletion if linked
            var linked = await _context.StaffRoleLinks.AnyAsync(x => x.StaffRoleId == id);
            if (linked)
            {
                TempData["Error"] = "Cannot delete role because it is assigned to one or more staff members.";
                return RedirectToAction(nameof(Index));
            }

            _context.StaffRoles.Remove(role);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Role deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}