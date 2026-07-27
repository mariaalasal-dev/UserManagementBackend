namespace UserManagementBackend.DTOs
{
    /// <summary>
    /// Data transfer object for updating an address.
    /// Contains only the fields that can be updated.   
    /// </summary>
    public class AddressDto
    {
        public string? Street { get; set; }
        public string? Suite { get; set; }
        public string? City { get; set; }
        public string? Zipcode { get; set; }
        public GeoDto? Geo { get; set; }
    }
}
