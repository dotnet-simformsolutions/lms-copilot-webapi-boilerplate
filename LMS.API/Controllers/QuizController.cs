using LMS.Domain;
using LMS.Services.IServices;
using LMS.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class QuizController : ControllerBase
    {
        private readonly IQuizService _service;
        public QuizController(IQuizService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<Quiz>>>> GetAll()
        {
            var data = await _service.GetAllAsync();
            return Ok(new ApiResponse<IEnumerable<Quiz>>(true, data));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<Quiz>>> Get(int id)
        {
            var data = await _service.GetByIdAsync(id);
            if (data == null) return NotFound(new ApiResponse<Quiz>(false, null, "Not found"));
            return Ok(new ApiResponse<Quiz>(true, data));
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<Quiz>>> Post(Quiz quiz)
        {
            var created = await _service.AddAsync(quiz);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, new ApiResponse<Quiz>(true, created));
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<Quiz>>> Put(int id, Quiz quiz)
        {
            if (id != quiz.Id) return BadRequest(new ApiResponse<Quiz>(false, null, "ID mismatch"));
            var updated = await _service.UpdateAsync(quiz);
            return Ok(new ApiResponse<Quiz>(true, updated));
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            return Ok(new ApiResponse<bool>(result, result));
        }
    }
}
