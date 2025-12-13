using kpi_icr_project.Models;
using System.Data.Entity;

namespace kpi_icr_project.Repositories
{
    public class UserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<User?> GetByUsernameAsync(string username) =>
            _context.Users.SingleOrDefaultAsync(u => u.Username == username);

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public Task<bool> ExistsAsync(string username) =>
            _context.Users.AnyAsync(u => u.Username == username);
    }
}
