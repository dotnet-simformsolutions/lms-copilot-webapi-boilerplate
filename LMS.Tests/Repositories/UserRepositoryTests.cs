
using LMS.Domain;
using LMS.Repositories.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;
using Xunit;
using FluentAssertions;
using System.Threading.Tasks;

namespace LMS.Tests.Repositories
{
    public class UserRepositoryTests
    {
        [Fact]
        public async Task GetAllUsers_ShouldReturnUsers()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<LMS.Infrastructure.LmsDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;

            using var context = new LMS.Infrastructure.LmsDbContext(options);
            context.Users.Add(new User { Id = 1, Username = "test", PasswordHash = "hash", Role = "admin" });
            context.SaveChanges();

            var userRepository = new UserRepository(context);

            // Act
            var result = await userRepository.GetAllAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().ContainSingle(u => u.Username == "test");
        }
    }
}
