using UserManagementBackend.Models;

namespace UserManagementBackend.DTOs
{
    // DTO käyttäjän päivitystä varten. Se on turvallisin ja helpoin tapa tukea osittaista päivitystä.
    // Se sisältää vain ne kentät, joita saa päivittää, eikä siinä ole [Required]-attribuutteja.
    public class UserUpdateDto
    {
        public string? Name { get; set; }      // Käyttäjän nimi
        public string? Username { get; set; }  // Käyttäjätunnus
        public string? Email { get; set; }     // Sähköposti
        public AddressDto? Address { get; set; }  // Uusi kenttä
        public string? Phone { get; set; }     // Puhelinnumero
        public string? Website { get; set; }   // Verkkosivu
        public CompanyDto? Company { get; set; }  // Uusi kenttä
    }
}
