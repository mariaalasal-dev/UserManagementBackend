using Microsoft.AspNetCore.Mvc;
using UserManagementBackend.DTOs;
using UserManagementBackend.Models;
using UserManagementBackend.Services;

namespace UserManagementBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;

        public UsersController(UserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Hakee käyttäjät tietokannasta.
        /// GET /api/users
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userService.GetUsersAsync();
            return Ok(users);
        }
        /// <summary>
        /// Hakee käyttäjiä hakusanan perusteella
        /// /// GET /api/users/search?query={query}
        /// </summary>
        /// <param name="query"></param>        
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
        /// Lisää uuden käyttäjän paikalliseen tietokantaan
        /// POST /api/users
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddUser([FromBody] User newUser)
        {
            if (newUser == null)
                return BadRequest("User data is required.");

            var createdUser = await _userService.AddUserAsync(newUser);
            return CreatedAtAction(nameof(GetUsers), new { id = createdUser.Id }, createdUser);
        }

        /// <summary>
        /// Päivittää käyttäjän paikallisessa tietokannassa
        /// PUT /api/users/{id}
        /// </summary>       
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
        /// Poistaa käyttäjän paikallisesta tietokannasta
        /// DELETE /api/users/{id}
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var success = await _userService.DeleteUserAsync(id);
            if (!success)
                return NotFound($"User with ID {id} not found in local database.");

            return NoContent();
        }

        /// <summary>
        /// Lataa kaikki käyttäjät JSONPlaceholderista ja tallentaa ne paikalliseen tietokantaan.
        /// POST /api/users/import
        /// </summary>
        [HttpPost("import")]
        public async Task<IActionResult> ImportUsers()
        {
            var count = await _userService.ImportUsersFromJsonPlaceholderAsync();

            if (count == 0)
                return Ok("Tietokanta sisältää jo käyttäjät tai JSONPlaceholder ei palauttanut dataa.");

            return Ok($"{count} käyttäjää lisätty tietokantaan.");
        }
    }
}
