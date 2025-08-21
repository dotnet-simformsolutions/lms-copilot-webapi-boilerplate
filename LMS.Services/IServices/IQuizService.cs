using LMS.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LMS.Services.IServices
{
    public interface IQuizService
    {
        Task<IEnumerable<Quiz>> GetAllAsync();
        Task<Quiz?> GetByIdAsync(int id);
        Task<Quiz> AddAsync(Quiz quiz);
        Task<Quiz?> UpdateAsync(Quiz quiz);
        Task<bool> DeleteAsync(int id);
    }
}
