using LMS.Domain;
using LMS.Repositories.IRepositories;
using LMS.Services.IServices;

namespace LMS.Services.Services
{
    public class QuizService : IQuizService
    {
        private readonly IQuizRepository _repo;
        public QuizService(IQuizRepository repo) => _repo = repo;
        public Task<IEnumerable<Quiz>> GetAllAsync() => _repo.GetAllAsync();
        public Task<Quiz?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task<Quiz> AddAsync(Quiz quiz) => _repo.AddAsync(quiz);
        public Task<Quiz?> UpdateAsync(Quiz quiz) => _repo.UpdateAsync(quiz);
        public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}
