using System.ComponentModel.DataAnnotations;

namespace UserManagementBackend.Models
{
    public class Address
    {
        public string? Street { get; set; }         // NULL sallittu
        public string? Suite { get; set; }          // NULL sallittu
        [Required]
        public string City { get; set; }            // Pakollinen
        public string? Zipcode { get; set; }        // NULL sallittu

        public Geo? Geo { get; set; }               // NULL sallittu
    }
}
