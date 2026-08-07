using UserManagementBackend.DTOs;
using UserManagementBackend.Models;

namespace UserManagementBackend.Services
{
    public interface IUserService
    {
        Task<List<User>> GetUsersAsync();
        Task<IReadOnlyList<User>> SearchUsersAsync(string query, int page = 1, int pageSize = 20);
        Task<User> AddUserAsync(User newUser);
        Task<User?> UpdateUserAsync(int id, UserUpdateDto dto);
        Task<bool> DeleteUserAsync(int id);
        Task<int> ImportUsersFromJsonPlaceholderAsync();
    }
}
