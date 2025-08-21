using LMS.Domain;
using LMS.Repositories.IRepositories;
using LMS.Services.IServices;

namespace LMS.Services.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo) => _repo = repo;
        public Task<IEnumerable<User>> GetAllAsync() => _repo.GetAllAsync();
        public Task<User?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task<User> AddAsync(User user) => _repo.AddAsync(user);
        public Task<User?> UpdateAsync(User user) => _repo.UpdateAsync(user);
        public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}
