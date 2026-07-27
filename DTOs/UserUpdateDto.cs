namespace UserManagementBackend.DTOs
{    
    /// <summary>
    /// Data transfer object for updating a user.
    /// Contains only the fields that can be updated.
    /// </summary>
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
