using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using UserManagementBackend.Data;
using UserManagementBackend.DTOs;
using UserManagementBackend.Models;

namespace UserManagementBackend.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;
        private readonly HttpClient _httpClient;

        public UserService(AppDbContext context)
        {
            _context = context;
            _httpClient = new HttpClient();
        }       
        /// <summary>
        /// Hakee paikalliset käyttäjät tietokannasta.
        /// </summary>
        public async Task<List<User>> GetUsersAsync()
        {
            return await _context.Users
                .Include(u => u.Address)
                .ThenInclude(a => a.Geo)
                .Include(u => u.Company)
                .ToListAsync();
        }
        /// <summary>
        /// Hakee käyttäjiä tietokannasta annetun hakusanan perusteella. 
        /// Se palauttaa kaikki käyttäjät, joiden jokin seuraavista kentistä sisältää hakusanan (case-insensitive):
        /// Name, Username, Address.City, Address.Zipcode, Company.Name
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public async Task<IEnumerable<User>> SearchUsersAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new List<User>();

            query = query.ToLower();

            return await _context.Users
                .Where(u =>
                    u.Name.ToLower().Contains(query) ||
                    u.Username.ToLower().Contains(query) ||
                    u.Address.City.ToLower().Contains(query) ||
                    u.Address.Zipcode.ToLower().Contains(query) ||
                    u.Company.Name.ToLower().Contains(query)
                )
                .OrderBy(u => u.Id) // Järjestetään tulokset ID:n mukaan
                .ToListAsync();
        }

        /// <summary>
        /// Lisää uuden käyttäjän paikalliseen tietokantaan
        /// </summary>
        public async Task<User> AddUserAsync(User newUser)
        {
            // Etsi suurin käytetty ID
            int maxExternalId = 10; // JSONPlaceholderissa 1–10
            int maxLocalId = await _context.Users.AnyAsync() ? await _context.Users.MaxAsync(u => u.Id) : 10;
            int nextId = Math.Max(maxExternalId, maxLocalId) + 1;

            newUser.Id = nextId;

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return newUser;
        }

        /// <summary>
        /// Päivittää olemassa olevan käyttäjän paikallisessa tietokannassa
        /// </summary>
        public async Task<User?> UpdateUserAsync(int id, UserUpdateDto updatedUser)
        {
            // Hae käyttäjä paikallisesta tietokannasta
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return null;

            // --- Päivitetään kentät ---
            user.Name = updatedUser.Name ?? user.Name;
            user.Username = updatedUser.Username ?? user.Username;
            user.Email = updatedUser.Email ?? user.Email;
            user.Phone = updatedUser.Phone ?? user.Phone;
            user.Website = updatedUser.Website ?? user.Website;

            // --- Päivitetään Address ja Geo vain jos updatedUser.Address != null ---
            if (updatedUser.Address != null)
            {
                // Jos käyttäjällä ei vielä ole Addressia, luodaan se
                if (user.Address == null)
                    user.Address = new Address();

                user.Address.Street = updatedUser.Address.Street ?? user.Address.Street;
                user.Address.Suite = updatedUser.Address.Suite ?? user.Address.Suite;
                user.Address.City = updatedUser.Address.City ?? user.Address.City;
                user.Address.Zipcode = updatedUser.Address.Zipcode ?? user.Address.Zipcode;

                // --- Päivitetään Geo vain jos updatedUser.Address.Geo != null ---
                if (updatedUser.Address.Geo != null)
                {
                    if (user.Address.Geo == null)
                        user.Address.Geo = new Geo();

                    user.Address.Geo.Lat = updatedUser.Address.Geo.Lat ?? user.Address.Geo.Lat;
                    user.Address.Geo.Lng = updatedUser.Address.Geo.Lng ?? user.Address.Geo.Lng;
                }
            }

            // --- Päivitetään Company vain jos updatedUser.Company != null ---
            if (updatedUser.Company != null)
            {
                if (user.Company == null)
                    user.Company = new Company();

                user.Company.Name = updatedUser.Company.Name ?? user.Company.Name;
                user.Company.CatchPhrase = updatedUser.Company.CatchPhrase ?? user.Company.CatchPhrase;
                user.Company.Bs = updatedUser.Company.Bs ?? user.Company.Bs;
            }

            // Tallennetaan muutokset tietokantaan
            await _context.SaveChangesAsync();
            return user;
        }

        /// <summary>
        /// Poistaa käyttäjän paikallisesta tietokannasta
        /// </summary>
        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user == null)
                return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }
        /// <summary>
        /// Tuo käyttäjätietoja ulkoisesta JSONPlaceholder-rajapinnasta paikalliseen tietokantaan, jos tietokannassa ei ole vielä käyttäjiä.
        /// </summary>        
        public async Task<int> ImportUsersFromJsonPlaceholderAsync()
        {
            // Tarkista onko tietokannassa jo käyttäjiä
            if (await _context.Users.AnyAsync())
                return 0; // Ei tuoda uudelleen, jos käyttäjiä on jo

            // Hae data JSONPlaceholderista
            var response = await _httpClient.GetStringAsync("https://jsonplaceholder.typicode.com/users");

            var externalUsers = JsonConvert.DeserializeObject<List<User>>(response);

            if (externalUsers == null || externalUsers.Count == 0)
                return 0;

            // Lisää käyttäjät tietokantaan
            await _context.Users.AddRangeAsync(externalUsers);
            int insertedCount = await _context.SaveChangesAsync();

            return insertedCount;
        }
    }
}
