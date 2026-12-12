
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using PhoenixFly.Api.Data;
using PhoenixFly.Api.Models.Authorization;

namespace PhoenixFly.Api.Authorization
{
    public class PermissionAuthorizationHandler
        : AuthorizationHandler<PermissionRequirement>
    {
        private readonly ApplicationDbContext _context;

        public PermissionAuthorizationHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            var userId = context.User.FindFirst(
                ClaimTypes.NameIdentifier
            )?.Value;

            if (!Guid.TryParse(userId, out var parsedUserId))
            {
                return;
            }

            var hasPermission = await (
                from userRole in _context.UserRoles
                join rolePermission in _context.RolePermissions
                    on userRole.RoleId equals rolePermission.RoleId
                join permission in _context.Permissions
                    on rolePermission.PermissionId equals permission.Id
                where userRole.UserId == parsedUserId
                      && permission.Code == requirement.PermissionCode
                select permission.Id
            ).AnyAsync();

            if (hasPermission)
            {
                context.Succeed(requirement);
            }
        }
    }
}
