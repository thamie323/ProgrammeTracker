using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProgrammeTracker.Data;
using ProgrammeTracker.Models;
using ProgrammeTracker.ViewModels.Auth;
using System.Security.Claims;

namespace ProgrammeTracker.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<Staff> _hasher = new();

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Setup()
        {
            // If any staff exist, setup is disabled
            var anyStaff = await _context.Staff.AnyAsync();
            if (anyStaff)
                return RedirectToAction(nameof(Login));

            return View(new SetupAdminVM());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Setup(SetupAdminVM vm)
        {
            var anyStaff = await _context.Staff.AnyAsync();
            if (anyStaff)
                return RedirectToAction(nameof(Login));

            if (!ModelState.IsValid)
                return View(vm);

            var email = vm.Email.Trim().ToLower();
            var exists = await _context.Staff.AnyAsync(s => s.Email.ToLower() == email);
            if (exists)
            {
                ModelState.AddModelError(nameof(vm.Email), "Email already exists.");
                return View(vm);
            }

            // Create staff
            var staff = new Staff
            {
                Name = vm.Name.Trim(),
                Email = email,
                IsActive = true,
                MustChangePassword = false,
                CreatedAt = DateTime.UtcNow
            };

            staff.PasswordHash = _hasher.HashPassword(staff, vm.Password);

            _context.Staff.Add(staff);
            await _context.SaveChangesAsync();

            // Ensure Admin role exists
            var adminRole = await _context.StaffRoles.FirstOrDefaultAsync(r => r.Name == "Admin");
            if (adminRole == null)
            {
                adminRole = new StaffRole { Name = "Admin" };
                _context.StaffRoles.Add(adminRole);
                await _context.SaveChangesAsync();
            }

            _context.StaffRoleLinks.Add(new StaffRoleLink
            {
                StaffId = staff.Id,
                StaffRoleId = adminRole.Id
            });

            await _context.SaveChangesAsync();

            TempData["Success"] = "Admin created. Please log in.";
            return RedirectToAction(nameof(Login));
        }
        [HttpGet]
        public async Task<IActionResult> Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home"); 

            ViewBag.AllowSetup = !await _context.Staff.AnyAsync();
            return View(new LoginVM());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var email = vm.Email.Trim().ToLower();
            var staff = await _context.Staff
                .Include(s => s.StaffRoleLinks)
                    .ThenInclude(l => l.StaffRole)
                .FirstOrDefaultAsync(s => s.Email.ToLower() == email);

            if (staff == null || !staff.IsActive)
            {
                ModelState.AddModelError("", "Invalid login.");
                return View(vm);
            }

            var verify = _hasher.VerifyHashedPassword(staff, staff.PasswordHash, vm.Password);
            if (verify == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Invalid login.");
                return View(vm);
            }

            // build claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, staff.Id.ToString()),
                new Claim(ClaimTypes.Name, staff.Email),
                new Claim("FullName", staff.Name)
            };

            // Add role claims
            var roles = staff.StaffRoleLinks
                .Where(x => x.StaffRole != null)
                .Select(x => x.StaffRole!.Name)
                .Distinct()
                .ToList();

            foreach (var r in roles)
                claims.Add(new Claim(ClaimTypes.Role, r));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = vm.RememberMe,
                    ExpiresUtc = vm.RememberMe ? DateTimeOffset.UtcNow.AddDays(30) : null
                }
            );

            // force change password on first login
            if (staff.MustChangePassword)
                return RedirectToAction(nameof(ChangePassword));

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult ChangePassword() => View(new ChangePasswordVM());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var staffIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(staffIdStr, out var staffId)) return RedirectToAction(nameof(Login));

            var staff = await _context.Staff.FindAsync(staffId);
            if (staff == null) return RedirectToAction(nameof(Login));

            var verify = _hasher.VerifyHashedPassword(staff, staff.PasswordHash, vm.CurrentPassword);
            if (verify == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(nameof(vm.CurrentPassword), "Current password is incorrect.");
                return View(vm);
            }

            staff.PasswordHash = _hasher.HashPassword(staff, vm.NewPassword);
            staff.MustChangePassword = false;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Password updated successfully.";
            return RedirectToAction("Index", "Projects");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }
    }
}