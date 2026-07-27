using System.ComponentModel.DataAnnotations;
using UserManagementBackend.DTOs;

namespace UserManagementBackend.Models
{
    public class User
    {
        public int Id { get; set; }           // Käyttäjän tunniste, SQLite ID
        public int? ExternalId { get; set; } // JSONPlaceholder ID
        [Required]
        public string Name { get; set; }      // Käyttäjän nimi, pakollinen
        [Required]
        public string Username { get; set; }  // Käyttäjätunnus, pakollinen
        [Required]
        public string Email { get; set; }     // Sähköposti, pakollinen
        [Required]
        public Address Address { get; set; }  // Käyttäjän osoitetiedot. Sisältää mm. kadun, kaupungin, postinumeron ja geokoordinaatit.
        [Required]
        public string Phone { get; set; }     // Puhelinnumero, pakollinen
        public string? Website { get; set; }  // Verkkosivu, NULL sallittu
        [Required]
        public Company Company { get; set; }  // Käyttäjän yritystiedot. Sisältää yrityksen nimen, iskulauseen ja toimialan.
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dto"></param>
        public void Update(UserUpdateDto dto)
        {
            Name = dto.Name ?? Name;
            Username = dto.Username ?? Username;
            Email = dto.Email ?? Email;
            Phone = dto.Phone ?? Phone;
            Website = dto.Website ?? Website;

            if (dto.Address != null)
            {
                Address ??= new Address();

                Address.Street = dto.Address.Street ?? Address.Street;
                Address.Suite = dto.Address.Suite ?? Address.Suite;
                Address.City = dto.Address.City ?? Address.City;
                Address.Zipcode = dto.Address.Zipcode ?? Address.Zipcode;

                if (dto.Address.Geo != null)
                {
                    Address.Geo ??= new Geo();

                    Address.Geo.Lat = dto.Address.Geo.Lat ?? Address.Geo.Lat;
                    Address.Geo.Lng = dto.Address.Geo.Lng ?? Address.Geo.Lng;
                }
            }

            if (dto.Company != null)
            {
                Company ??= new Company();

                Company.Name = dto.Company.Name ?? Company.Name;
                Company.CatchPhrase = dto.Company.CatchPhrase ?? Company.CatchPhrase;
                Company.Bs = dto.Company.Bs ?? Company.Bs;
            }
        }

    }
}
