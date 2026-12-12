
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PhoenixFly.Api.Authorization;
using PhoenixFly.Api.Models.Authorization;
using PhoenixFly.Api.Models.Identity;

namespace PhoenixFly.Api.Data
{
    public class DbInitializer
    {
        public static async Task InitializeAsync(
            ApplicationDbContext context,
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration)
        {
            // 1. Create roles
            string[] roles =
            {
                RoleNames.Administrator,
                RoleNames.CEO,
                RoleNames.OperationsManager
            };

            foreach (string role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var roleResult = await roleManager.CreateAsync(
                        new ApplicationRole
                        {
                            Name = role
                        });

                    if (!roleResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            "Role creation failed: " +
                            string.Join(", ", roleResult.Errors.Select(e => e.Description))
                        );
                    }
                }
            }

            // 2. Create initial Administrator account
            string? adminEmail = configuration["AdminBootstrap:Email"];
            string? adminPassword = configuration["AdminBootstrap:Password"];

            if (!string.IsNullOrWhiteSpace(adminEmail) &&
                !string.IsNullOrWhiteSpace(adminPassword))
            {
                var adminUser = await userManager.FindByEmailAsync(adminEmail);

                if (adminUser == null)
                {
                    adminUser = new ApplicationUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        EmailConfirmed = true
                    };

                    var createResult = await userManager.CreateAsync(
                        adminUser,
                        adminPassword
                    );

                    if (!createResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            "Administrator creation failed: " +
                            string.Join(", ", createResult.Errors.Select(e => e.Description))
                        );
                    }
                }

                // 3. Ensure Administrator role is assigned
                if (!await userManager.IsInRoleAsync(
                    adminUser,
                    RoleNames.Administrator))
                {
                    var roleResult = await userManager.AddToRoleAsync(
                        adminUser,
                        RoleNames.Administrator
                    );

                    if (!roleResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            "Administrator role assignment failed: " +
                            string.Join(", ", roleResult.Errors.Select(e => e.Description))
                        );
                    }
                }
            }

            // 4. Create test accounts for authorization testing

            string? ceoEmail = configuration["TestAccounts:CEO:Email"];
            string? ceoPassword = configuration["TestAccounts:CEO:Password"];

            if (!string.IsNullOrWhiteSpace(ceoEmail) &&
                !string.IsNullOrWhiteSpace(ceoPassword))
            {
                await CreateTestAccountAsync(
                    userManager,
                    ceoEmail,
                    ceoPassword,
                    RoleNames.CEO
                );
            }

            string? managerEmail = configuration["TestAccounts:OperationsManager:Email"];
            string? managerPassword = configuration["TestAccounts:OperationsManager:Password"];

            if (!string.IsNullOrWhiteSpace(managerEmail) &&
                !string.IsNullOrWhiteSpace(managerPassword))
            {
                await CreateTestAccountAsync(
                    userManager,
                    managerEmail,
                    managerPassword,
                    RoleNames.OperationsManager
                );
            }

            // 5. Define permissions
            var permissions = new List<Permission>
            {
                new() { Code = PermissionCodes.UserCreate, Description = "Create staff user accounts" },
                new() { Code = PermissionCodes.UserUpdate, Description = "Update staff account details" },
                new() { Code = PermissionCodes.UserDeactivate, Description = "Deactivate staff accounts" },
                new() { Code = PermissionCodes.UserAssignRole, Description = "Assign roles to users" },
                new() { Code = PermissionCodes.RoleAssignPermission, Description = "Assign permissions to roles" },

                new() { Code = PermissionCodes.CustomerReportGenerate, Description = "Generate customer reports" },
                new() { Code = PermissionCodes.ReservationReportGenerate, Description = "Generate reservation reports by date range" },
                new() { Code = PermissionCodes.ReservationStatusReportGenerate, Description = "Generate reservation status reports" },
                new() { Code = PermissionCodes.ServiceTypeReportGenerate, Description = "Generate reports by travel service type" },
                new() { Code = PermissionCodes.CancelledReservationReportGenerate, Description = "Generate cancelled reservation reports" },
                new() { Code = PermissionCodes.EnquiryStatusReportView, Description = "View enquiry status summaries" },
                new() { Code = PermissionCodes.ReportExport, Description = "Export management reports" },

                new() { Code = PermissionCodes.EnquiryAssign, Description = "Assign enquiries to staff" },
                new() { Code = PermissionCodes.EnquiryUpdateStatus, Description = "Update enquiry statuses" },
                new() { Code = PermissionCodes.ReservationUpdateStatus, Description = "Update reservation statuses" }
            };

            // 6. Insert missing permissions
            foreach (var permission in permissions)
            {
                bool exists = await context.Permissions
                    .AnyAsync(p => p.Code == permission.Code);

                if (!exists)
                {
                    context.Permissions.Add(permission);
                }
            }

            await context.SaveChangesAsync();

            // 7. Assign permissions to roles
            var rolePermissions = new Dictionary<string, string[]>
            {
                [RoleNames.Administrator] =
                [
                    PermissionCodes.UserCreate,
                    PermissionCodes.UserUpdate,
                    PermissionCodes.UserDeactivate,
                    PermissionCodes.UserAssignRole,
                    PermissionCodes.RoleAssignPermission
                ],

                [RoleNames.CEO] =
                [
                    PermissionCodes.CustomerReportGenerate,
                    PermissionCodes.ReservationReportGenerate,
                    PermissionCodes.ReservationStatusReportGenerate,
                    PermissionCodes.ServiceTypeReportGenerate,
                    PermissionCodes.CancelledReservationReportGenerate,
                    PermissionCodes.EnquiryStatusReportView,
                    PermissionCodes.ReportExport
                ],

                [RoleNames.OperationsManager] =
                [
                    PermissionCodes.EnquiryAssign,
                    PermissionCodes.EnquiryUpdateStatus,
                    PermissionCodes.ReservationUpdateStatus
                ]
            };

            foreach (var roleEntry in rolePermissions)
            {
                var role = await roleManager.FindByNameAsync(roleEntry.Key);

                if (role == null)
                {
                    continue;
                }

                foreach (string permissionCode in roleEntry.Value)
                {
                    var permission = await context.Permissions
                        .FirstAsync(p => p.Code == permissionCode);

                    bool alreadyAssigned = await context.RolePermissions
                        .AnyAsync(rp =>
                            rp.RoleId == role.Id &&
                            rp.PermissionId == permission.Id);

                    if (!alreadyAssigned)
                    {
                        context.RolePermissions.Add(new RolePermission
                        {
                            RoleId = role.Id,
                            PermissionId = permission.Id
                        });
                    }
                }
            }

            await context.SaveChangesAsync();
        }

        // 8. Reusable test account creation method
        private static async Task CreateTestAccountAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string role)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(
                    user,
                    password
                );

                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Test account creation failed: " +
                        string.Join(", ", createResult.Errors.Select(e => e.Description))
                    );
                }
            }

            if (!await userManager.IsInRoleAsync(user, role))
            {
                var roleResult = await userManager.AddToRoleAsync(user, role);

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Test account role assignment failed: " +
                        string.Join(", ", roleResult.Errors.Select(e => e.Description))
                    );
                }
            }
        }
    }
}
