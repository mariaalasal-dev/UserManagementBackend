using System.ComponentModel.DataAnnotations;

namespace UserManagementBackend.Models
{
    public class User
    {
        public int Id { get; set; }           // Käyttäjän tunniste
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

    }
}
