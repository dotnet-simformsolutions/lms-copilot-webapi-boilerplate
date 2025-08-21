using LMS.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LMS.Repositories.IRepositories
{
    public interface IQuizRepository
    {
        Task<IEnumerable<Quiz>> GetAllAsync();
        Task<Quiz?> GetByIdAsync(int id);
        Task<Quiz> AddAsync(Quiz quiz);
        Task<Quiz?> UpdateAsync(Quiz quiz);
        Task<bool> DeleteAsync(int id);
    }
}
