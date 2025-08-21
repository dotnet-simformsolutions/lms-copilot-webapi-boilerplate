using LMS.Domain;
using LMS.Repositories.IRepositories;
using LMS.Services.IServices;

namespace LMS.Services.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repo;
        public CourseService(ICourseRepository repo) => _repo = repo;
        public Task<IEnumerable<Course>> GetAllAsync() => _repo.GetAllAsync();
        public Task<Course?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task<Course> AddAsync(Course course) => _repo.AddAsync(course);
        public Task<Course?> UpdateAsync(Course course) => _repo.UpdateAsync(course);
        public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}
