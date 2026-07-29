using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using UserManagementBackend.Data;
using UserManagementBackend.DTOs;
using UserManagementBackend.Models;
using UserManagementBackend.Services;

namespace UserManagementBackend.Tests
{
    public class UserServiceTests
    {
        /// <summary>
        /// Tests that the SearchUsersAsync method returns an empty list when the query is empty.
        /// </summary>
        /// <returns>A task representing the asynchronous operation.</returns>
        [Fact]
        public async Task SearchUsersAsync_ReturnsEmptyList_WhenQueryIsEmpty()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new AppDbContext(options);

            var logger = NullLogger<UserService>.Instance;

            var service = new UserService(context, logger);

            // Act
            var result = await service.SearchUsersAsync("");

            // Assert
            Assert.Empty(result);
        }

        /// <summary>
        /// Tests that the Update method correctly changes the user's name.
        /// </summary>
        /// <returns>Returns the updated User entity (the tracked instance) after changes have been saved to the database.</returns>
        [Fact]
        public void Update_ChangesName()
        {
            var user = new User
            {
                Name = "Old Name",
                Username = "user1",
                Email = "old@test.com",
                Phone = "0301110011",
                Address = new Address(),
                Company = new Company()
            };

            var dto = new UserUpdateDto
            {
                Name = "New Name"
            };

            user.Update(dto);

            Assert.Equal("New Name", user.Name);
        }

        /// <summary>
        /// Verifies that updating a user with a UserUpdateDto changes the company name.
        /// </summary>
        /// <returns>Returns the updated User entity (the tracked instance) after changes have been saved to the database.</returns>
        [Fact]
        public void Update_ChangesCompanyName()
        {
            var user = new User
            {
                Name = "Anna",
                Username = "anna",
                Email = "anna@test.com",
                Phone = "123",
                Address = new Address(),
                Company = new Company
                {
                    Name = "Old Company"
                }
            };

            var dto = new UserUpdateDto
            {
                Company = new CompanyDto
                {
                    Name = "New Company"
                }
            };

            user.Update(dto);

            Assert.Equal("New Company", user.Company.Name);
        }

        /// <summary>
        /// Verifies that the SearchUsersAsync method can find a user by their name.
        /// </summary>
        /// <returns>A task representing the asynchronous operation.</returns>
        [Fact]
        public async Task SearchUsersAsync_FindsUserByName()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new AppDbContext(options);

            context.Users.Add(new User
            {
                Name = "Anna Test",
                Username = "anna",
                Email = "anna@test.com",
                Phone = "123456",

                Address = new Address
                {
                    Street = "Main Street",
                    Suite = "A1",
                    City = "Helsinki",
                    Zipcode = "00100",
                    Geo = new Geo
                    {
                        Lat = "60.17",
                        Lng = "24.94"
                    }
                },

                Company = new Company
                {
                    Name = "Test Company",
                    CatchPhrase = "Testing",
                    Bs = "Software"
                }
            });

            await context.SaveChangesAsync();

            var logger = NullLogger<UserService>.Instance;
            var service = new UserService(context, logger);

            var result = await service.SearchUsersAsync("Anna");

            Assert.Single(result);
            Assert.Equal("Anna Test", result.First().Name);
        }
        /// <summary>
        /// Verifies that the user search functionality respects the specified page size.
        /// </summary>
        /// <returns>A task representing the asynchronous operation.</returns>
        [Fact]
        public async Task SearchUsersAsync_RespectsPageSize()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new AppDbContext(options);

            for (int i = 1; i <= 30; i++)
            {
                context.Users.Add(new User
                {
                    Name = $"User {i}",
                    Username = $"user{i}",
                    Email = $"user{i}@test.com",
                    Phone = $"123456{i}",

                    Address = new Address
                    {
                        Street = $"Street {i}",
                        Suite = $"Suite {i}",
                        City = $"City {i}",
                        Zipcode = $"000{i}",
                        Geo = new Geo
                        {
                            Lat = $"{i}.00",
                            Lng = $"{i}.00"
                        }
                    },

                    Company = new Company
                    {
                        Name = $"Company {i}",
                        CatchPhrase = $"CatchPhrase {i}",
                        Bs = $"Bs {i}"
                    }
                });
            }

            await context.SaveChangesAsync();

            var logger = NullLogger<UserService>.Instance;
            var service = new UserService(context, logger);

            var result = await service.SearchUsersAsync("User", 1, 10);

            Assert.Equal(10, result.Count);
        }
        /// <summary>
        /// Verifies that searching for a user by username returns an empty collection when no matching user is found.
        /// </summary>
        /// <returns>A task representing the asynchronous operation.</returns>
        [Fact]
        public async Task SearchUsersAsync_ReturnsEmpty_WhenUserNotFound()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new AppDbContext(options);

            context.Users.Add(new User
            {
                Name = "Anna Test",
                Username = "anna",
                Email = "anna@test.com",
                Phone = "123",


                Address = new Address
                {
                    Street = "Main Street",
                    Suite = "A1",
                    City = "Helsinki",
                    Zipcode = "00100",
                    Geo = new Geo
                    {
                        Lat = "60.17",
                        Lng = "24.94"
                    }
                },

                Company = new Company
                {
                    Name = "Test Company",
                    CatchPhrase = "Testing",
                    Bs = "Software"
                }
            });

            await context.SaveChangesAsync();

            var logger = NullLogger<UserService>.Instance;
            var service = new UserService(context, logger);

            var result = await service.SearchUsersAsync("Matti");

            Assert.Empty(result);
        }


    }
}