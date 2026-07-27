namespace UserManagementBackend.DTOs
{
    /// <summary>
    /// Data transfer object for updating geographical coordinates.
    /// Contains only the fields that can be updated.
    /// </summary>
    public class GeoDto
    {
        public string? Lat { get; set; }
        public string? Lng { get; set; }
    }
}
