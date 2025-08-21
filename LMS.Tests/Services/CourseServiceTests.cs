using LMS.Domain;
using LMS.Repositories.IRepositories;
using LMS.Services.Services;
using Moq;
using Xunit;
using FluentAssertions;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LMS.Tests.Services
{
    public class CourseServiceTests
    {
        private readonly Mock<ICourseRepository> _courseRepoMock;
        private readonly CourseService _courseService;

        public CourseServiceTests()
        {
            _courseRepoMock = new Mock<ICourseRepository>();
            _courseService = new CourseService(_courseRepoMock.Object);
        }

        [Fact]
        public async Task GetAllCourses_ShouldReturnCourses()
        {
            // Arrange
            var courses = new List<Course> { new Course { Id = 1, Name = "Test", Description = "Desc" } };
            _courseRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(courses);

            // Act
            var result = await _courseService.GetAllAsync();

            // Assert
            result.Should().BeEquivalentTo(courses);
        }
    }
}
