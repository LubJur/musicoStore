using Application.Services.Interfaces;
using Application.Abstractions;
using Application.DTOs.User;
using Domain.Enums;
using Domain.Models;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TestUtilities.MockedUtilities;

namespace Application.Tests.Services
{
    public class UserServiceTests
    {
        private readonly MockedDependencyInjectionBuilder _serviceProviderBuilder;

        public UserServiceTests()
        {
            _serviceProviderBuilder = new MockedDependencyInjectionBuilder()
                .AddRepositories()
                .AddServices()
                .AddMockdDBContext();
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsDto_WhenUserExists()
        {
            var repo = Substitute.For<IRepository<User>>();
            var existing = new User
            {
                Id = 42,
                IdentityId = "FakeID",
                Email = "jane@example.com",
                Name = "Jane",
                Surname = "Doe",
                Role = UserRole.Admin
            };

            repo.GetById(42).Returns(existing);

            var sp = _serviceProviderBuilder
                .AddScoped(repo)
                .Create();

            using var scope = sp.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IUserService>();
            var dto = await service.GetByIdAsync(42);

            Assert.NotNull(dto);
            Assert.Equal("jane@example.com", dto.Data!.Email);
            Assert.Equal("Jane", dto.Data!.Name);
            Assert.Equal("Doe", dto.Data!.Surname);
            Assert.Equal(UserRole.Admin, dto.Data!.Role);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNull_WhenUserNotFound()
        {
            var repo = Substitute.For<IRepository<User>>();
            repo.GetById(999).Returns((User?) null);

            var sp = _serviceProviderBuilder
                .AddScoped(repo)
                .Create();

            using var scope = sp.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IUserService>();
            var dto = await service.GetByIdAsync(999);

            Assert.Null(dto.Data);
        }

        [Fact]
        public async Task UpdateUserAsync_ReturnsFalse_WhenUserNotFound()
        {
            var repo = Substitute.For<IRepository<User>>();
            repo.GetById(1).Returns((User?) null);

            var sp = _serviceProviderBuilder
                .AddScoped(repo)
                .Create();

            var payload = new UserCreateUpdateDto
            {
                Email = "new@example.com",
                IdentityId = "FakeID",
                Name = "New",
                Surname = "Name",
                Role = UserRole.User
            };

            using var scope = sp.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IUserService>();
            var ok = await service.UpdateUserAsync(1, payload);

            Assert.False(ok.Success);
            await repo.DidNotReceive().SaveAsync();
        }

        [Fact]
        public async Task UpdateUserAsync_MapsAndSaves_WhenUserExists()
        {
            var repo = Substitute.For<IRepository<User>>();
            var found = new User
            {
                Id = 5,
                IdentityId = "FakeID",
                Email = "old@example.com",
                Name = "Old",
                Surname = "Name",
                Role = UserRole.User
            };
            repo.GetById(5).Returns(found);

            var sp = _serviceProviderBuilder
                .AddScoped(repo)
                .Create();

            var update = new UserCreateUpdateDto
            {
                Email = "new@example.com",
                IdentityId = "FakeID",
                Name = "New",
                Surname = "Surname",
                Role = UserRole.Admin
            };

            using var scope = sp.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IUserService>();
            var ok = await service.UpdateUserAsync(5, update);

            Assert.True(ok.Success);
            Assert.Equal("new@example.com", found.Email);
            Assert.Equal("New", found.Name);
            Assert.Equal("Surname", found.Surname);
            Assert.Equal(UserRole.Admin, found.Role);
            await repo.Received(1).SaveAsync();
        }
    }
}
