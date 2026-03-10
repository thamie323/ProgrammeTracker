using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProgrammeTracker.Data;
using ProgrammeTracker.Models;
using ProgrammeTracker.ViewModels.Staff;

namespace ProgrammeTracker.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StaffController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<Staff> _hasher = new();

        public StaffController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var q = _context.Staff
                .AsNoTracking()
                .Include(s => s.StaffRoleLinks).ThenInclude(l => l.StaffRole)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                q = q.Where(s => s.Name.Contains(search) || s.Email.Contains(search));
            }

            var list = await q
                .OrderBy(s => s.Name)
                .Select(s => new StaffListItemVM
                {
                    Id = s.Id,
                    Name = s.Name,
                    Email = s.Email,
                    IsActive = s.IsActive,
                    MustChangePassword = s.MustChangePassword,
                    CreatedAt = s.CreatedAt,
                    Roles = string.Join(", ",
                        s.StaffRoleLinks
                         .Where(x => x.StaffRole != null)
                         .Select(x => x.StaffRole!.Name)
                         .Distinct()
                         .OrderBy(x => x))
                })
                .ToListAsync();

            ViewBag.Search = search;
            return View(list);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateRolesAsync();
            return View(new StaffCreateVM());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StaffCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateRolesAsync(vm.RoleIds);
                return View(vm);
            }

            var email = vm.Email.Trim().ToLower();
            var exists = await _context.Staff.AnyAsync(s => s.Email.ToLower() == email);
            if (exists)
            {
                ModelState.AddModelError(nameof(vm.Email), "A staff member with this email already exists.");
                await PopulateRolesAsync(vm.RoleIds);
                return View(vm);
            }

            var tempPassword = string.IsNullOrWhiteSpace(vm.TempPassword)
                ? $"Temp@{Guid.NewGuid():N}".Substring(0, 13)  // e.g. Temp@a1b2c3d4e5f6
                : vm.TempPassword.Trim();

            var staff = new Staff
            {
                Name = vm.Name.Trim(),
                Email = email,
                IsActive = vm.IsActive,
                MustChangePassword = true,
                CreatedAt = DateTime.UtcNow
            };

            // Hash password using the staff instance (best practice)
            staff.PasswordHash = _hasher.HashPassword(staff, tempPassword);

            _context.Staff.Add(staff);
            await _context.SaveChangesAsync();

            // roles
            foreach (var roleId in vm.RoleIds.Distinct())
            {
                _context.StaffRoleLinks.Add(new StaffRoleLink
                {
                    StaffId = staff.Id,
                    StaffRoleId = roleId
                });
            }
            await _context.SaveChangesAsync();

            // For now: show temp password once to admin (later: email it)
            TempData["Success"] = $"Staff created. Temporary password: {tempPassword}";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var staff = await _context.Staff
                .Include(s => s.StaffRoleLinks)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (staff == null) return NotFound();

            var vm = new StaffEditVM
            {
                Id = staff.Id,
                Name = staff.Name,
                Email = staff.Email,
                IsActive = staff.IsActive,
                MustChangePassword = staff.MustChangePassword,
                RoleIds = staff.StaffRoleLinks.Select(x => x.StaffRoleId).ToList()
            };

            await PopulateRolesAsync(vm.RoleIds);
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, StaffEditVM vm)
        {
            if (id != vm.Id) return NotFound();

            var staff = await _context.Staff
                .Include(s => s.StaffRoleLinks)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (staff == null) return NotFound();

            if (!ModelState.IsValid)
            {
                await PopulateRolesAsync(vm.RoleIds);
                return View(vm);
            }

            var email = vm.Email.Trim().ToLower();
            var emailInUse = await _context.Staff.AnyAsync(s => s.Email.ToLower() == email && s.Id != id);
            if (emailInUse)
            {
                ModelState.AddModelError(nameof(vm.Email), "This email is already in use.");
                await PopulateRolesAsync(vm.RoleIds);
                return View(vm);
            }

            staff.Name = vm.Name.Trim();
            staff.Email = email;
            staff.IsActive = vm.IsActive;
            staff.MustChangePassword = vm.MustChangePassword;

            // Optional reset password
            if (!string.IsNullOrWhiteSpace(vm.NewTempPassword))
            {
                var temp = vm.NewTempPassword.Trim();
                staff.PasswordHash = _hasher.HashPassword(staff, temp);
                staff.MustChangePassword = true;
                TempData["Success"] = $"Staff updated. New temporary password: {temp}";
            }
            else
            {
                TempData["Success"] = "Staff updated.";
            }

            // Update roles (simple replace)
            _context.StaffRoleLinks.RemoveRange(staff.StaffRoleLinks);

            foreach (var roleId in vm.RoleIds.Distinct())
            {
                _context.StaffRoleLinks.Add(new StaffRoleLink
                {
                    StaffId = staff.Id,
                    StaffRoleId = roleId
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var staff = await _context.Staff
                .AsNoTracking()
                .Include(s => s.StaffRoleLinks).ThenInclude(l => l.StaffRole)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (staff == null) return NotFound();

            ViewBag.Roles = string.Join(", ",
                staff.StaffRoleLinks
                    .Where(x => x.StaffRole != null)
                    .Select(x => x.StaffRole!.Name)
                    .Distinct()
                    .OrderBy(x => x));

            return View(new StaffEditVM
            {
                Id = staff.Id,
                Name = staff.Name,
                Email = staff.Email,
                IsActive = staff.IsActive,
                MustChangePassword = staff.MustChangePassword
            });
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var staff = await _context.Staff
                .Include(s => s.StaffRoleLinks)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (staff == null) return RedirectToAction(nameof(Index));

            // You can hard-delete OR soft-disable. Here: soft-disable to preserve logs.
            staff.IsActive = false;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Staff disabled (not deleted).";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateRolesAsync(List<int>? selectedIds = null)
        {
            selectedIds ??= new List<int>();

            var roles = await _context.StaffRoles
                .AsNoTracking()
                .OrderBy(r => r.Name)
                .Select(r => new { r.Id, r.Name })
                .ToListAsync();

            ViewBag.RoleOptions = roles
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Name,
                    Selected = selectedIds.Contains(r.Id)
                })
                .ToList();
        }
    }
}