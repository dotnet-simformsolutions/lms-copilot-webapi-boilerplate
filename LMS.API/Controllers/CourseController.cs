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
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _service;
        public CourseController(ICourseService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<Course>>>> GetAll()
        {
            var data = await _service.GetAllAsync();
            return Ok(new ApiResponse<IEnumerable<Course>>(true, data));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<Course>>> Get(int id)
        {
            var data = await _service.GetByIdAsync(id);
            if (data == null) return NotFound(new ApiResponse<Course>(false, null, "Not found"));
            return Ok(new ApiResponse<Course>(true, data));
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<Course>>> Post(Course course)
        {
            var created = await _service.AddAsync(course);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, new ApiResponse<Course>(true, created));
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<Course>>> Put(int id, Course course)
        {
            if (id != course.Id) return BadRequest(new ApiResponse<Course>(false, null, "ID mismatch"));
            var updated = await _service.UpdateAsync(course);
            return Ok(new ApiResponse<Course>(true, updated));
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
