using System.ComponentModel.DataAnnotations;

namespace UserManagementBackend.Models
{
    public class Company
    {
        [Required]
        public string Name { get; set; }                // Pakollinen
        public string? CatchPhrase { get; set; }        // NULL sallittu
        public string? Bs { get; set; }                 // NULL sallittu
    }
}
