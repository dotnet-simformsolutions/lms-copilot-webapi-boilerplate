using LMS.Domain;
using LMS.Infrastructure;
using LMS.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace LMS.Repositories.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly LmsDbContext _context;
        public CourseRepository(LmsDbContext context) => _context = context;

        public async Task<IEnumerable<Course>> GetAllAsync() => await _context.Courses.Include(c => c.Quizzes).ToListAsync();
        public async Task<Course?> GetByIdAsync(int id) => await _context.Courses.Include(c => c.Quizzes).FirstOrDefaultAsync(c => c.Id == id);
        public async Task<Course> AddAsync(Course course) { _context.Courses.Add(course); await _context.SaveChangesAsync(); return course; }
        public async Task<Course?> UpdateAsync(Course course) { _context.Courses.Update(course); await _context.SaveChangesAsync(); return course; }
        public async Task<bool> DeleteAsync(int id) { var entity = await _context.Courses.FindAsync(id); if (entity == null) return false; _context.Courses.Remove(entity); await _context.SaveChangesAsync(); return true; }
    }
}
