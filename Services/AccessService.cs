using kpi_icr_project.Enums;
using kpi_icr_project.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace kpi_icr_project.Services
{
    public class AccessService
    {
        private readonly AppDbContext _db;
        private readonly IHttpContextAccessor _http;

        public AccessService(AppDbContext db, IHttpContextAccessor http)
        {
            _db = db;
            _http = http;
        }

        private int GetUserId()
        {
            var idStr = _http.HttpContext?.User
                .FindFirst("Id")?.Value;

            if (string.IsNullOrWhiteSpace(idStr))
                throw new UnauthorizedAccessException("Token does not contain user id.");

            return int.Parse(idStr);
        }

        public async Task<UserRole> GetCurrentUserRoleAsync()
        {
            var userId = GetUserId();

            var user = await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                throw new UnauthorizedAccessException("User not found in database.");

            return user.Role;
        }

        public async Task EnsureRoleAsync(params UserRole[] allowed)
        {
            var role = await GetCurrentUserRoleAsync();

            if (!allowed.Contains(role))
                throw new UnauthorizedAccessException("Access denied.");
        }
    }


}
