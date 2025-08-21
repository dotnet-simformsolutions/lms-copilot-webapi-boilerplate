using LMS.Domain;
using LMS.Infrastructure;
using LMS.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace LMS.Repositories.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly LmsDbContext _context;
        public UserRepository(LmsDbContext context) => _context = context;

        public async Task<IEnumerable<User>> GetAllAsync() => await _context.Users.ToListAsync();
        public async Task<User?> GetByIdAsync(int id) => await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        public async Task<User> AddAsync(User user) { _context.Users.Add(user); await _context.SaveChangesAsync(); return user; }
        public async Task<User?> UpdateAsync(User user) { _context.Users.Update(user); await _context.SaveChangesAsync(); return user; }
        public async Task<bool> DeleteAsync(int id) { var entity = await _context.Users.FindAsync(id); if (entity == null) return false; _context.Users.Remove(entity); await _context.SaveChangesAsync(); return true; }
    }
}
