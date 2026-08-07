using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagementBackend.DTOs;
using UserManagementBackend.Models;
using UserManagementBackend.Services;

namespace UserManagementBackend.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Retrieves all users.
        /// </summary>
        /// <remarks>
        /// Fetches all users stored in the local database, including related address and company data.
        /// </remarks>
        /// <returns>A collection of users.</returns>
        /// <response code="200">Returns the list of users.</response>
        /// <response code="500">Internal server error.</response>       
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userService.GetUsersAsync();
            return Ok(users);
        }
        /// <summary>
        /// Searches users by a specified search term.
        /// </summary>
        /// <remarks>
        /// Searches users by name, username, email, city, postal code, or company name.
        ///
        /// Example:
        /// GET /api/users/search?query=anna
        /// </remarks>
        /// <param name="query">The search term used to filter users.</param>
        /// <returns>A list of matching users.</returns>
        /// <response code="200">Matching users were found and returned successfully.</response>
        /// <response code="400">The query parameter is missing or empty.</response>
        /// <response code="404">No users matching the search criteria were found.</response>   
        [HttpGet("search")]        
        public async Task<ActionResult<IEnumerable<User>>> SearchUsers([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest(new { message = "Query parameter is required." });

            var users = await _userService.SearchUsersAsync(query);

            if (!users.Any())
                return NotFound(new { message = $"No users found matching '{query}'." });

            return Ok(users);
        }
        /// <summary>
        /// Creates a new user.
        /// </summary>
        /// <remarks>
        /// Adds a new user to the local database.
        ///
        /// Example request:
        ///
        /// POST /api/users
        ///
        /// {
        ///   "name": "Anna Graham",
        ///   "username": "annagraham",
        ///   "email": "anna.graham@example.com",
        ///   "phone": "123-456-7890",
        ///   "website": "annagraham.com",
        ///   "etc...."
        /// }
        /// </remarks>
        /// <param name="newUser">The user object to create.</param>
        /// <returns>The newly created user.</returns>
        /// <response code="201">User created successfully.</response>
        /// <response code="400">The request body is missing or invalid.</response>
        [HttpPost]        
        public async Task<IActionResult> AddUser([FromBody] User newUser)
        {
            if (newUser == null)
                return BadRequest("User data is required.");

            var createdUser = await _userService.AddUserAsync(newUser);
            return CreatedAtAction(nameof(GetUsers), new { id = createdUser.Id }, createdUser);
        }
        /// <summary>
        /// Updates an existing user.
        /// </summary>
        /// <remarks>
        /// Updates the specified user's information in the local database.
        ///
        /// Only the fields provided in the request body will be updated.
        ///
        /// Example request:
        ///
        /// PUT /api/users/1
        ///
        /// {
        ///   "name": "John Smith",
        ///   "email": "john.smith@example.com",
        ///   "phone": "123-456-7890"
        /// }
        /// </remarks>
        /// <param name="id">The unique identifier of the user to update.</param>
        /// <param name="updateDto">The user data to update.</param>
        /// <returns>The updated user.</returns>
        /// <response code="200">User updated successfully.</response>
        /// <response code="400">The request body is missing or invalid.</response>
        /// <response code="404">The specified user was not found.</response>       
        [HttpPut("{id}")]       
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UserUpdateDto updateDto)
        {
            if (updateDto == null)
                return BadRequest("User data is required.");

            var result = await _userService.UpdateUserAsync(id, updateDto);

            if (result == null)
                return NotFound($"User with ID {id} not found.");

            return Ok(result);
        }
        /// <summary>
        /// Deletes a user from the local database.
        /// </summary>
        /// <remarks>
        /// Deletes a user from the database based on the user's ID.
        /// This operation only removes the user from the local database and does not affect any external data source.
        /// If the user does not exist in the local database, a 404 Not Found response is returned.
        /// If the deletion is successful, a 204 No Content response is returned.
        /// </remarks>
        /// <param name="id">The unique identifier of the user to delete.</param>
        /// <response code="204">User deleted successfully.</response>
        /// <response code="404">User was not found in the local database.</response>
        ///[Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var success = await _userService.DeleteUserAsync(id);
            if (!success)
                return NotFound($"User with ID {id} not found in local database.");

            return NoContent();
        }
        /// <summary>
        /// Imports users from JSONPlaceholder and stores them in the local database.
        /// </summary>
        /// <remarks>
        /// Retrieves user data from the external JSONPlaceholder API and saves the users
        /// into the local database.
        /// If the database already contains the imported users, or if JSONPlaceholder
        /// does not return any data, no new users will be added.
        /// </remarks>
        /// <response code="200">Users imported successfully or no new users were added.</response>
        [HttpPost("import")]
        public async Task<IActionResult> ImportUsers()
        {
            var count = await _userService.ImportUsersFromJsonPlaceholderAsync();

            if (count == 0)
                return Ok("The database already contains the users, or JSONPlaceholder did not return any data.");

            return Ok($"{count} User added to the database.");
        }
    }
}
