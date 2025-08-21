using LMS.Domain;
using LMS.Infrastructure;
using LMS.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace LMS.Repositories.Repositories
{
    public class QuizRepository : IQuizRepository
    {
        private readonly LmsDbContext _context;
        public QuizRepository(LmsDbContext context) => _context = context;

        public async Task<IEnumerable<Quiz>> GetAllAsync() => await _context.Quizzes.Include(q => q.Course).ToListAsync();
        public async Task<Quiz?> GetByIdAsync(int id) => await _context.Quizzes.Include(q => q.Course).FirstOrDefaultAsync(q => q.Id == id);
        public async Task<Quiz> AddAsync(Quiz quiz) { _context.Quizzes.Add(quiz); await _context.SaveChangesAsync(); return quiz; }
        public async Task<Quiz?> UpdateAsync(Quiz quiz) { _context.Quizzes.Update(quiz); await _context.SaveChangesAsync(); return quiz; }
        public async Task<bool> DeleteAsync(int id) { var entity = await _context.Quizzes.FindAsync(id); if (entity == null) return false; _context.Quizzes.Remove(entity); await _context.SaveChangesAsync(); return true; }
    }
}
