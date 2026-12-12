
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoenixFly.Api.Authorization;
using PhoenixFly.Api.Data;
using PhoenixFly.Api.Models.Identity;
using PhoenixFly.Api.Models.Staff;
using PhoenixFly.Api.Services.Security;

namespace PhoenixFly.Api.Controllers.Staff
{
    [ApiController]
    [Route("api/[controller]")]
    public class StaffController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public StaffController(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        [HttpPost]
        [Authorize(Policy = "Permission.User.Create")]
        [Authorize(Policy = "Permission.User.AssignRole")]
        public async Task<IActionResult> CreateStaff(CreateStaffRequest request)
        {
            // Check whether the requested role exists.
            var role = await _roleManager.FindByNameAsync(request.RoleName);

            if (role == null)
            {
                return BadRequest(new
                {
                    message = "The specified role does not exist."
                });
            }

            // Check whether the email is already registered.
            var existingUser = await _userManager.FindByEmailAsync(request.Email);

            if (existingUser != null)
            {
                return Conflict(new
                {
                    message = "An account with this email already exists."
                });
            }

            // Generate a temporary password.
            string temporaryPassword = TemporaryPasswordGenerator.Generate();

            // Create the Identity account.
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                MustChangePassword = true
            };

            // Use a transaction to keep account creation consistent.
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var createResult = await _userManager.CreateAsync(
                    user,
                    temporaryPassword
                );

                if (!createResult.Succeeded)
                {
                    await transaction.RollbackAsync();

                    return BadRequest(new
                    {
                        message = "Staff account creation failed.",
                        errors = createResult.Errors.Select(e => e.Description)
                    });
                }

                // Assign the selected role.
                var roleResult = await _userManager.AddToRoleAsync(
                    user,
                    request.RoleName
                );

                if (!roleResult.Succeeded)
                {
                    await transaction.RollbackAsync();

                    return BadRequest(new
                    {
                        message = "Role assignment failed.",
                        errors = roleResult.Errors.Select(e => e.Description)
                    });
                }

                // Create the staff profile.
                var staffProfile = new StaffProfile
                {
                    UserId = user.Id,
                    FirstName = request.FirstName,
                    LastName = request.LastName
                };

                _context.StaffProfiles.Add(staffProfile);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                var response = new CreateStaffResponse
                {
                    UserId = user.Id,
                    FirstName = staffProfile.FirstName,
                    LastName = staffProfile.LastName,
                    Email = user.Email!,
                    PhoneNumber = user.PhoneNumber!,
                    Role = request.RoleName,
                    TemporaryPassword = temporaryPassword
                };

                return StatusCode(
                    StatusCodes.Status201Created,
                    response
                );
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
