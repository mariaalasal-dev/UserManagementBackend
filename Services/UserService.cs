using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using UserManagementBackend.Data;
using UserManagementBackend.DTOs;
using UserManagementBackend.Integrations;
using UserManagementBackend.Models;

namespace UserManagementBackend.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly HttpClient _httpClient;
        private readonly ILogger<UserService> _logger;

        public UserService(AppDbContext context, ILogger<UserService> logger)
        {
            _context = context;
            _httpClient = new HttpClient();
            _logger = logger;
        }
        /// <summary>
        /// Retrieves all users from the local database.
        /// Eagerly loads related data (Address with Geo and Company) in a single query using EF Core's Include/ThenInclude.
        /// </summary>
        /// <returns>A list of all users with their related data.</returns>
        public async Task<List<User>> GetUsersAsync()
        {
            return await _context.Users
                .Include(u => u.Address)
                .ThenInclude(a => a.Geo)
                .Include(u => u.Company)
                .ToListAsync();
        }
        /// <summary>
        /// Searches for users matching the specified query and returns a paginated list.
        /// </summary>
        /// <param name="query">The search term used to filter users by name, username, email, address, or company.</param>
        /// <param name="page">The page number to retrieve. The first page is 1.</param>
        /// <param name="pageSize">The number of users to return per page. The maximum is 100.</param>
        /// <returns>A read-only list of users that match the search criteria.</returns>
        public async Task<IReadOnlyList<User>> SearchUsersAsync(
            string query,
            int page = 1,
            int pageSize = 20)
        {
            if (string.IsNullOrWhiteSpace(query))
                return Array.Empty<User>();

            query = query.Trim();

            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            return await _context.Users
                .AsNoTracking()
                .Include(u => u.Address)
                .Include(u => u.Company)
                .Where(u =>
                    EF.Functions.Like(u.Name, $"%{query}%") ||
                    EF.Functions.Like(u.Username, $"%{query}%") ||
                    EF.Functions.Like(u.Email, $"%{query}%") ||
                    (u.Address != null &&
                        (
                            EF.Functions.Like(u.Address.City, $"%{query}%") ||
                            EF.Functions.Like(u.Address.Zipcode, $"%{query}%")
                        )) ||
                    (u.Company != null &&
                        EF.Functions.Like(u.Company.Name, $"%{query}%"))
                )
                .OrderBy(u => u.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        /// <summary>
        /// Adds a new user to the local database.
        /// Assigns a unique Id (one greater than the highest existing local Id and the external-source max),
        /// persists the user and returns the saved entity with its assigned Id.
        /// </summary>
        /// <param name="newUser">The new user to add to the database.</param>
        /// <returns>The added user with its assigned Id.</returns>
        public async Task<User> AddUserAsync(User newUser)
        {
            ArgumentNullException.ThrowIfNull(newUser);

            _context.Users.Add(newUser);

            await _context.SaveChangesAsync();

            _logger.LogInformation(
                    "User created successfully. UserId: {UserId}, Username: {Username}",
                    newUser.Id,
                    newUser.Username);

            return newUser;
        }
        /// <summary>
        /// Updates an existing user in the local database.
        /// </summary>
        /// <param name="id">The Id of the user to update.</param>
        /// <param name="dto">The data transfer object containing the updated user information.</param>
        /// <returns>The updated user if found; otherwise, null.</returns>
        public async Task<User?> UpdateUserAsync(int id, UserUpdateDto dto)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
            ArgumentNullException.ThrowIfNull(dto);

            var user = await _context.Users
                .Include(u => u.Address)
                    .ThenInclude(a => a.Geo)
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user is null)
            {
                _logger.LogInformation(
                    "Update failed. User {UserId} was not found.",
                    id);

                return null;
            }

            try
            {
                user.Update(dto);

                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "User {UserId} updated successfully.",
                    id);

                return user;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "Database error while updating user {UserId}.",
                    id);

                throw;
            }
        }

        /// <summary>
        /// Deletes a user from the local database.
        /// </summary>
        /// <param name="id">The Id of the user to delete.</param>
        /// <returns>True if the user was deleted; otherwise, false.</returns>
        public async Task<bool> DeleteUserAsync(int id)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);

            try
            {
                var rowsAffected = await _context.Users
                    .Where(u => u.Id == id)
                    .ExecuteDeleteAsync();

                if (rowsAffected == 0)
                {
                    _logger.LogInformation(
                        "Delete failed. User {UserId} was not found.",
                        id);

                    return false;
                }

                _logger.LogInformation(
                    "User {UserId} deleted successfully.",
                    id);

                return true;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "Database error while deleting user {UserId}.",
                    id);

                throw;
            }
        }

        /// <summary>
        /// Imports users from the JSONPlaceholder API into the local database if no users exist.
        /// </summary>
        /// <returns>The number of users imported.</returns>
        public async Task<int> ImportUsersFromJsonPlaceholderAsync()
        {
            if (await _context.Users.AnyAsync())
            {
                _logger.LogInformation(
                    "User import skipped because the database already contains users.");

                return 0;
            }

            const string endpoint = "https://jsonplaceholder.typicode.com/users";

            var response = await _httpClient.GetStringAsync(endpoint);

            var externalUsers =
                JsonConvert.DeserializeObject<List<JsonPlaceholderUser>>(response);

            if (externalUsers is null || externalUsers.Count == 0)
            {
                _logger.LogWarning(
                    "No users were returned from JSONPlaceholder.");

                return 0;
            }

            var users = externalUsers.Select(u => new User
            {
                ExternalId = u.Id,
                Name = u.Name,
                Username = u.Username,
                Email = u.Email,
                Phone = u.Phone,
                Website = u.Website,

                Address = new Address
                {
                    Street = u.Address?.Street ?? string.Empty,
                    Suite = u.Address?.Suite ?? string.Empty,
                    City = u.Address?.City ?? string.Empty,
                    Zipcode = u.Address?.Zipcode ?? string.Empty,

                    Geo = new Geo
                    {
                        Lat = u.Address?.Geo?.Lat,
                        Lng = u.Address?.Geo?.Lng
                    }
                },

                Company = new Company
                {
                    Name = u.Company?.Name ?? string.Empty,
                    CatchPhrase = u.Company?.CatchPhrase ?? string.Empty,
                    Bs = u.Company?.Bs ?? string.Empty
                }
            }).ToList();

            await _context.Users.AddRangeAsync(users);

            var insertedCount = await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Successfully imported {ImportedCount} users from JSONPlaceholder.",
                insertedCount);

            return insertedCount;
        }
    }
}
